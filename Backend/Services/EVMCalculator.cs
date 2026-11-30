using EVMBackend.DTOs;
using EVMBackend.Models;

namespace EVMBackend.Services
{
    public class EVMCalculator
    {
        public EVMMetricsDTO CalculateActivityMetrics(Activity activity)
        {
            var pv = CalculatePV(activity.PlannedProgress, activity.BAC);
            var ev = CalculateEV(activity.ActualProgress, activity.BAC);
            var ac = activity.ActualCost;

            var cv = CalculateCV(ev, ac);
            var sv = CalculateSV(ev, pv);
            var cpi = CalculateCPI(ev, ac);
            var spi = CalculateSPI(ev, pv);
            var eac = CalculateEAC(activity.BAC, cpi);
            var vac = CalculateVAC(activity.BAC, eac);

            return new EVMMetricsDTO
            {
                PV = pv,
                EV = ev,
                CV = cv,
                SV = sv,
                CPI = cpi,
                SPI = spi,
                EAC = eac,
                VAC = vac,
                CPIInterpretation = InterpretCPI(cpi),
                SPIInterpretation = InterpretSPI(spi)
            };
        }

        public decimal CalculatePV(decimal plannedProgress, decimal bac)
        {
            return (plannedProgress / 100) * bac;
        }

        public decimal CalculateEV(decimal actualProgress, decimal bac)
        {
            return (actualProgress / 100) * bac;
        }

        public decimal CalculateCV(decimal ev, decimal ac)
        {
            return ev - ac;
        }

        public decimal CalculateSV(decimal ev, decimal pv)
        {
            return ev - pv;
        }

        public decimal CalculateCPI(decimal ev, decimal ac)
        {
            if (ac == 0) return 0;
            return ev / ac;
        }

        public decimal CalculateSPI(decimal ev, decimal pv)
        {
            if (pv == 0) return 0;
            return ev / pv;
        }

        public decimal CalculateEAC(decimal bac, decimal cpi)
        {
            if (cpi == 0) return 0;
            return bac / cpi;
        }

        public decimal CalculateVAC(decimal bac, decimal eac)
        {
            return bac - eac;
        }

        public string InterpretCPI(decimal cpi)
        {
            if (cpi == 0) return "Sin datos";
            if (cpi > 1) return "Bajo presupuesto";
            if (cpi < 1) return "Sobre presupuesto";
            return "Dentro del presupuesto";
        }

        public string InterpretSPI(decimal spi)
        {
            if (spi == 0) return "Sin datos";
            if (spi > 1) return "Adelantado";
            if (spi < 1) return "Atrasado";
            return "A tiempo";
        }
    }
}
