using Microsoft.AspNetCore.Mvc;
using OS_Project.Models;


namespace OSProcessDashboard.Controllers
{
    public class ProcessController : Controller
    {
        private static List<ProcessItem> _processes = DefaultData();
        private static int _nextId = 1005;

        private static List<ProcessItem> DefaultData() => new()
        {
            new ProcessItem { Id = 1001, Name = "notepad.exe",  State = "Running", MemoryMB = 45,  ArrivalTime = 0, BurstTime = 4 },
            new ProcessItem { Id = 1002, Name = "chrome.exe",   State = "Ready",   MemoryMB = 320, ArrivalTime = 1, BurstTime = 6 },
            new ProcessItem { Id = 1003, Name = "explorer.exe", State = "Ready",   MemoryMB = 95,  ArrivalTime = 2, BurstTime = 3 },
            new ProcessItem { Id = 1004, Name = "calc.exe",     State = "Done",    MemoryMB = 25,  ArrivalTime = 4, BurstTime = 2 }
        };

        public IActionResult Index()
        {
            ViewBag.ReadyCount = _processes.Count(p => p.State == "Ready");
            ViewBag.RunningCount = _processes.Count(p => p.State == "Running");
            ViewBag.DoneCount = _processes.Count(p => p.State == "Done");
            return View(_processes);
        }

        [HttpPost]
        public IActionResult Add(string name, int arrivalTime, int burstTime, int memoryMB)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _processes.Add(new ProcessItem
                {
                    Id = _nextId++,
                    Name = name.Trim(),
                    State = "Ready",
                    ArrivalTime = Math.Max(0, arrivalTime),
                    BurstTime = Math.Max(1, burstTime),
                    MemoryMB = Math.Max(1, memoryMB)
                });
                TempData["Msg"] = $"Process '{name}' added.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Run(int id)
        {
            var p = _processes.FirstOrDefault(x => x.Id == id);
            if (p != null)
            {
                p.State = "Running";
                TempData["Msg"] = $"Process '{p.Name}' is now Running.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Done(int id)
        {
            var p = _processes.FirstOrDefault(x => x.Id == id);
            if (p != null)
            {
                p.State = "Done";
                TempData["Msg"] = $"Process '{p.Name}' marked as Done.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Kill(int id)
        {
            var p = _processes.FirstOrDefault(x => x.Id == id);
            if (p != null)
            {
                _processes.Remove(p);
                TempData["Msg"] = $"Process '{p.Name}' killed.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Reset()
        {
            _processes = DefaultData();
            _nextId = 1005;
            TempData["Msg"] = "Default data restored.";
            return RedirectToAction("Index");
        }

        public IActionResult Schedule()
        {
            // شيلنا فلتر استبعاد الـ Done عشان تفضل في الـ Gantt Chart وميعملش Idle مكانها
            var ordered = _processes
                .OrderBy(p => p.ArrivalTime)
                .ThenBy(p => p.BurstTime)
                .ThenBy(p => p.Id)
                .ToList();

            var rows = new List<FcfsRow>();
            int currentTime = 0;

            foreach (var p in ordered)
            {
                if (currentTime < p.ArrivalTime)
                    currentTime = p.ArrivalTime;

                int start = currentTime;
                int finish = start + p.BurstTime;
                int tat = finish - p.ArrivalTime;
                int wt = tat - p.BurstTime;

                rows.Add(new FcfsRow
                {
                    Id = p.Id,
                    Name = p.Name,
                    State = p.State,
                    ArrivalTime = p.ArrivalTime,
                    BurstTime = p.BurstTime,
                    StartTime = start,
                    FinishTime = finish,
                    WaitingTime = wt,
                    TurnaroundTime = tat
                });

                currentTime = finish;
            }

            ViewBag.TotalTime = currentTime == 0 ? 1 : currentTime;
            ViewBag.AvgWT = rows.Count > 0 ? rows.Average(r => r.WaitingTime) : 0.0;
            ViewBag.AvgTAT = rows.Count > 0 ? rows.Average(r => r.TurnaroundTime) : 0.0;

            return View(rows);
        }
    }
}