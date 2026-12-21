# Process-LifeCycle-Sheduler

An ASP.NET Core MVC web app that shows the process lifecycle and a CPU scheduler. Processes move between Ready, Running and Done, and the scheduler places them on a timeline with a Gantt chart, waiting time and turnaround time.

> Status: an Operating Systems course project. There is no database; the process list lives in memory and resets when the app restarts.

## Tech

- .NET 10 (`net10.0`), C#
- ASP.NET Core MVC with Razor views
- Bootstrap 5 and jQuery (the template's copy in `wwwroot/lib`)

## Run

Needs the .NET 10 SDK.

```bash
dotnet run
```

Then open `http://localhost:5269` (the http profile) or `https://localhost:7005` (the https profile). In Visual Studio, open `OS_Project.slnx` and press F5. The default route goes straight to the Processes page.

## Pages

| Page | What it shows |
| --- | --- |
| Processes (`/Process`) | Counts of Ready / Running / Done, the process table, and the form to add a process |
| Scheduler (`/Process/Schedule`) | Gantt chart, per-process times, average waiting and turnaround time |

## Files

| Path | Role |
| --- | --- |
| `Program.cs` | App setup: MVC, static assets, default route to `Process/Index` |
| `Controllers/ProcessController.cs` | The in-memory process list and every action: add, run, done, kill, reset, schedule |
| `Controllers/HomeController.cs` | Template home, privacy and error pages |
| `Models/ProcessItem.cs` | One process: id, name, state, memory, arrival, burst |
| `Models/FcfsRow.cs` | One row of the schedule: start, finish, waiting, turnaround |
| `Views/Process/Index.cshtml` | Processes page: stats cards, add form, table with the action buttons |
| `Views/Process/Schedule.cshtml` | Scheduler page: Gantt chart, times table, summary cards |
| `Views/Shared/_Layout.cshtml` | Shared layout and navigation |
| `wwwroot/` | Bootstrap, jQuery, `css/site.css`, `js/site.js` |
| `OS_Project.csproj`, `OS_Project.slnx` | Project and solution files |

## How it works

**Process lifecycle.** The list starts with four processes (notepad, chrome, explorer, calc). Adding a process puts it in Ready with the arrival, burst and memory you enter. Run moves a Ready process to Running, Done moves a Running process to Done, Kill removes it, and Reset brings back the four defaults.

**Scheduling.** The scheduler orders the processes by arrival time, then burst time, then id, and walks the timeline from 0. Each process starts when the CPU is free and its arrival has passed, so a gap in the timeline shows up as Idle on the chart. Waiting time is turnaround minus burst, and turnaround is finish minus arrival. The page shows the average of both. Its heading calls it an SJF timeline; the order in the code is arrival first, so it is first-come first-served with burst time breaking ties.

## Concepts demonstrated

- Process states and transitions: Ready to Running to Done, plus termination with Kill
- The fields of a process control block: PID, name, state, memory, arrival time, burst time
- CPU scheduling: first-come first-served, with shortest burst as the tie-breaker
- Waiting time and turnaround time, and their averages
- A Gantt chart that includes idle CPU time
