namespace EVMBackend.DTOs
{
    public class ProjectResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<ActivityResponseDTO> Activities { get; set; } = new();
        public EVMMetricsDTO ConsolidatedMetrics { get; set; } = new();
    }
}
