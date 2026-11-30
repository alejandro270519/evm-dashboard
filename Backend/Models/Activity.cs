namespace EVMBackend.Models
{
    public class Activity
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal BAC { get; set; }
        public decimal PlannedProgress { get; set; }
        public decimal ActualProgress { get; set; }
        public decimal ActualCost { get; set; }
    }
}
