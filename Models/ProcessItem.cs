namespace OS_Project.Models
{
    public class ProcessItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string State { get; set; } = "Ready";
        public int MemoryMB { get; set; }
        public int ArrivalTime { get; set; }
        public int BurstTime { get; set; }

    }
}
