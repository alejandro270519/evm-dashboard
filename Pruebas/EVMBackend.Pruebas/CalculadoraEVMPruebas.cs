using EVMBackend.Modelos;
using EVMBackend.Servicios;

namespace EVMBackend.Pruebas
{
    public class CalculadoraEVMPruebas
    {
        private readonly CalculadoraEVM _calculadora = new();

        private static Actividad CrearActividad(decimal presupuesto, decimal planeado, decimal real, decimal costoReal)
        {
            return new Actividad
            {
                Nombre = "Actividad",
                PresupuestoTotal = presupuesto,
                ProgresoPlaneado = planeado,
                ProgresoActual = real,
                CostoReal = costoReal
            };
        }

        [Fact]
        public void CalcularMetricasActividad_ProyectoAtrasadoYSobrePresupuesto_CalculaTodosLosIndicadores()
        {
            var actividad = CrearActividad(presupuesto: 10000, planeado: 50, real: 40, costoReal: 5000);

            var metricas = _calculadora.CalcularMetricasActividad(actividad);

            Assert.Equal(10000m, metricas.PresupuestoTotal);
            Assert.Equal(5000m, metricas.ValorPlaneado);
            Assert.Equal(4000m, metricas.ValorGanado);
            Assert.Equal(5000m, metricas.CostoReal);
            Assert.Equal(-1000m, metricas.VarianzaCosto);
            Assert.Equal(-1000m, metricas.VarianzaCronograma);
            Assert.Equal(0.8m, metricas.IndiceCosto);
            Assert.Equal(0.8m, metricas.IndiceCronograma);
            Assert.Equal(12500m, metricas.CostoEstimadoFinal);
            Assert.Equal(-2500m, metricas.VarianzaFinal);
            Assert.Equal("Sobre presupuesto", metricas.InterpretacionCosto);
            Assert.Equal("Atrasado", metricas.InterpretacionCronograma);
        }

        [Fact]
        public void CalcularMetricasActividad_ProyectoAdelantadoYBajoPresupuesto_CalculaTodosLosIndicadores()
        {
            var actividad = CrearActividad(presupuesto: 20000, planeado: 50, real: 60, costoReal: 9000);

            var metricas = _calculadora.CalcularMetricasActividad(actividad);

            Assert.Equal(10000m, metricas.ValorPlaneado);
            Assert.Equal(12000m, metricas.ValorGanado);
            Assert.Equal(3000m, metricas.VarianzaCosto);
            Assert.Equal(2000m, metricas.VarianzaCronograma);
            Assert.Equal(1.3333m, metricas.IndiceCosto);
            Assert.Equal(1.2m, metricas.IndiceCronograma);
            Assert.Equal(15000m, metricas.CostoEstimadoFinal);
            Assert.Equal(5000m, metricas.VarianzaFinal);
            Assert.Equal("Bajo presupuesto", metricas.InterpretacionCosto);
            Assert.Equal("Adelantado", metricas.InterpretacionCronograma);
        }

        [Fact]
        public void CalcularMetricasActividad_IndicesIgualesAUno_InterpretaEnPresupuestoYEnCronograma()
        {
            var actividad = CrearActividad(presupuesto: 1000, planeado: 50, real: 50, costoReal: 500);

            var metricas = _calculadora.CalcularMetricasActividad(actividad);

            Assert.Equal(1m, metricas.IndiceCosto);
            Assert.Equal(1m, metricas.IndiceCronograma);
            Assert.Equal(1000m, metricas.CostoEstimadoFinal);
            Assert.Equal(0m, metricas.VarianzaFinal);
            Assert.Equal("En presupuesto", metricas.InterpretacionCosto);
            Assert.Equal("En cronograma", metricas.InterpretacionCronograma);
        }

        [Fact]
        public void CalcularMetricasActividad_ConCostoRealCero_NoCalculaIndiceCostoNiProyecciones()
        {
            var actividad = CrearActividad(presupuesto: 10000, planeado: 50, real: 40, costoReal: 0);

            var metricas = _calculadora.CalcularMetricasActividad(actividad);

            Assert.Null(metricas.IndiceCosto);
            Assert.Null(metricas.CostoEstimadoFinal);
            Assert.Null(metricas.VarianzaFinal);
            Assert.Equal("Sin datos", metricas.InterpretacionCosto);
            Assert.Equal(4000m, metricas.VarianzaCosto);
        }

        [Fact]
        public void CalcularMetricasActividad_ConAvanceRealCeroYGasto_IndiceCostoEsCeroYNoHayProyeccion()
        {
            var actividad = CrearActividad(presupuesto: 10000, planeado: 50, real: 0, costoReal: 2000);

            var metricas = _calculadora.CalcularMetricasActividad(actividad);

            Assert.Equal(0m, metricas.ValorGanado);
            Assert.Equal(0m, metricas.IndiceCosto);
            Assert.Equal(0m, metricas.IndiceCronograma);
            Assert.Null(metricas.CostoEstimadoFinal);
            Assert.Null(metricas.VarianzaFinal);
            Assert.Equal("Sobre presupuesto", metricas.InterpretacionCosto);
            Assert.Equal("Atrasado", metricas.InterpretacionCronograma);
        }

        [Fact]
        public void CalcularMetricasActividad_SinAvancePlanificado_NoCalculaIndiceCronograma()
        {
            var actividad = CrearActividad(presupuesto: 10000, planeado: 0, real: 10, costoReal: 800);

            var metricas = _calculadora.CalcularMetricasActividad(actividad);

            Assert.Equal(0m, metricas.ValorPlaneado);
            Assert.Null(metricas.IndiceCronograma);
            Assert.Equal("Sin datos", metricas.InterpretacionCronograma);
            Assert.Equal(1000m, metricas.VarianzaCronograma);
        }

        [Fact]
        public void CalcularMetricasConsolidadas_ConVariasActividades_SumaValoresYCalculaIndicesSobreLosTotales()
        {
            var actividades = new List<Actividad>
            {
                CrearActividad(10000, 50, 40, 5000),
                CrearActividad(20000, 50, 60, 9000)
            };

            var metricas = _calculadora.CalcularMetricasConsolidadas(actividades);

            Assert.Equal(30000m, metricas.PresupuestoTotal);
            Assert.Equal(15000m, metricas.ValorPlaneado);
            Assert.Equal(16000m, metricas.ValorGanado);
            Assert.Equal(14000m, metricas.CostoReal);
            Assert.Equal(2000m, metricas.VarianzaCosto);
            Assert.Equal(1000m, metricas.VarianzaCronograma);
            Assert.Equal(1.1429m, metricas.IndiceCosto);
            Assert.Equal(1.0667m, metricas.IndiceCronograma);
            Assert.Equal(26250m, metricas.CostoEstimadoFinal);
            Assert.Equal(3750m, metricas.VarianzaFinal);
            Assert.Equal("Bajo presupuesto", metricas.InterpretacionCosto);
            Assert.Equal("Adelantado", metricas.InterpretacionCronograma);
        }

        [Fact]
        public void CalcularMetricasConsolidadas_SinActividades_DevuelveCerosYMensajeSinActividades()
        {
            var metricas = _calculadora.CalcularMetricasConsolidadas(new List<Actividad>());

            Assert.Equal(0m, metricas.PresupuestoTotal);
            Assert.Equal(0m, metricas.ValorPlaneado);
            Assert.Equal(0m, metricas.ValorGanado);
            Assert.Null(metricas.IndiceCosto);
            Assert.Null(metricas.IndiceCronograma);
            Assert.Equal("Sin actividades", metricas.InterpretacionCosto);
            Assert.Equal("Sin actividades", metricas.InterpretacionCronograma);
        }

        [Fact]
        public void CalcularMetricasConsolidadas_ConUnaSolaActividad_CoincideConLasMetricasDeLaActividad()
        {
            var actividad = CrearActividad(10000, 50, 40, 5000);

            var consolidadas = _calculadora.CalcularMetricasConsolidadas(new List<Actividad> { actividad });
            var individuales = _calculadora.CalcularMetricasActividad(actividad);

            Assert.Equal(individuales.IndiceCosto, consolidadas.IndiceCosto);
            Assert.Equal(individuales.IndiceCronograma, consolidadas.IndiceCronograma);
            Assert.Equal(individuales.CostoEstimadoFinal, consolidadas.CostoEstimadoFinal);
            Assert.Equal(individuales.VarianzaFinal, consolidadas.VarianzaFinal);
        }

        [Theory]
        [InlineData(0, 5000, 0)]
        [InlineData(100, 5000, 5000)]
        [InlineData(25, 8000, 2000)]
        [InlineData(33.5, 1000, 335)]
        public void CalcularValorDesdePorcentaje_AplicaElPorcentajeSobreElPresupuesto(decimal porcentaje, decimal presupuesto, decimal esperado)
        {
            Assert.Equal(esperado, _calculadora.CalcularValorDesdePorcentaje(porcentaje, presupuesto));
        }

        [Theory]
        [InlineData(0.8, "Sobre presupuesto")]
        [InlineData(1.0, "En presupuesto")]
        [InlineData(1.2, "Bajo presupuesto")]
        [InlineData(null, "Sin datos")]
        public void InterpretarCosto_SegunElIndice_DevuelveLaInterpretacionEsperada(double? indice, string esperado)
        {
            Assert.Equal(esperado, _calculadora.InterpretarCosto((decimal?)indice));
        }

        [Theory]
        [InlineData(0.8, "Atrasado")]
        [InlineData(1.0, "En cronograma")]
        [InlineData(1.2, "Adelantado")]
        [InlineData(null, "Sin datos")]
        public void InterpretarCronograma_SegunElIndice_DevuelveLaInterpretacionEsperada(double? indice, string esperado)
        {
            Assert.Equal(esperado, _calculadora.InterpretarCronograma((decimal?)indice));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0.0)]
        public void CalcularCostoEstimadoFinal_ConIndiceNoPositivo_NoEsCalculable(double? indice)
        {
            Assert.Null(_calculadora.CalcularCostoEstimadoFinal(1000m, (decimal?)indice));
        }
    }
}
