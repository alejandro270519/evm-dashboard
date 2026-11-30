namespace EVMBackend.DTOs
{
    public class ActivityResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal BAC { get; set; }
        public decimal PlannedProgress { get; set; }
        public decimal ActualProgress { get; set; }
        public decimal ActualCost { get; set; }
        public EVMMetricsDTO Metrics { get; set; } = new();
    }
}
