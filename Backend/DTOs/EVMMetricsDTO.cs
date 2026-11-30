namespace EVMBackend.DTOs
{
    public class EVMMetricsDTO
    {
        public decimal PV { get; set; }
        public decimal EV { get; set; }
        public decimal CV { get; set; }
        public decimal SV { get; set; }
        public decimal CPI { get; set; }
        public decimal SPI { get; set; }
        public decimal EAC { get; set; }
        public decimal VAC { get; set; }
        public string CPIInterpretation { get; set; } = string.Empty;
        public string SPIInterpretation { get; set; } = string.Empty;
    }
}
