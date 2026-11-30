using EVMBackend.DTOs;
using EVMBackend.Models;

namespace EVMBackend.Services
{
    public class ProjectEVMService
    {
        private readonly EVMCalculator _calculator;

        public ProjectEVMService(EVMCalculator calculator)
        {
            _calculator = calculator;
        }

        public EVMMetricsDTO ConsolidateActivityMetrics(List<Activity> activities)
        {
            if (activities == null || activities.Count == 0)
            {
                return new EVMMetricsDTO { CPIInterpretation = "Sin actividades", SPIInterpretation = "Sin actividades" };
            }

            var totalPV = SumAllPV(activities);
            var totalEV = SumAllEV(activities);
            var totalAC = SumAllAC(activities);
            var totalBAC = activities.Sum(a => a.BAC);

            var cv = totalEV - totalAC;
            var sv = totalEV - totalPV;
            var cpi = _calculator.CalculateCPI(totalEV, totalAC);
            var spi = _calculator.CalculateSPI(totalEV, totalPV);
            var eac = _calculator.CalculateEAC(totalBAC, cpi);
            var vac = _calculator.CalculateVAC(totalBAC, eac);

            return new EVMMetricsDTO
            {
                PV = totalPV,
                EV = totalEV,
                CV = cv,
                SV = sv,
                CPI = cpi,
                SPI = spi,
                EAC = eac,
                VAC = vac,
                CPIInterpretation = _calculator.InterpretCPI(cpi),
                SPIInterpretation = _calculator.InterpretSPI(spi)
            };
        }

        public decimal SumAllPV(List<Activity> activities)
        {
            return activities.Sum(a => _calculator.CalculatePV(a.PlannedProgress, a.BAC));
        }

        public decimal SumAllEV(List<Activity> activities)
        {
            return activities.Sum(a => _calculator.CalculateEV(a.ActualProgress, a.BAC));
        }

        public decimal SumAllAC(List<Activity> activities)
        {
            return activities.Sum(a => a.ActualCost);
        }
    }
}
