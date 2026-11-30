namespace EVMBackend.Constantes
{
    public static class ConstantesEVM
    {
        public const decimal EscalaPorcentaje = 100m;
        public const decimal IndiceReferencia = 1m;
        public const int DecimalesMonto = 2;
        public const int DecimalesIndice = 4;
    }

    public static class ConstantesValidacion
    {
        public const int LongitudMaximaNombre = 255;
        public const double PorcentajeMinimo = 0;
        public const double PorcentajeMaximo = 100;
        public const double MontoMinimoPositivo = 0.01;
        public const double MontoMaximo = 9_999_999_999_999_999;
    }

    public static class TextosInterpretacion
    {
        public const string SinDatos = "Sin datos";
        public const string SinActividades = "Sin actividades";
        public const string BajoPresupuesto = "Bajo presupuesto";
        public const string SobrePresupuesto = "Sobre presupuesto";
        public const string EnPresupuesto = "En presupuesto";
        public const string Adelantado = "Adelantado";
        public const string Atrasado = "Atrasado";
        public const string EnCronograma = "En cronograma";
    }
}
