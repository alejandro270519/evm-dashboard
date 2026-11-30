using Xunit;
using EVMBackend.Servicios;
using EVMBackend.Modelos;

namespace EVMBackend.Pruebas
{
    public class PruebasCalculadoraEVM
    {
        private readonly CalculadoraEVM _calculadora;

        public PruebasCalculadoraEVM()
        {
            _calculadora = new CalculadoraEVM();
        }

        [Fact]
        public void CalcularVP_ConValoresValidos_RetornaValorCorreto()
        {
            // Arrange
            decimal progresoPlaneado = 50;
            decimal presupuestoTotal = 1000;
            decimal esperado = 500;

            // Act
            var resultado = _calculadora.CalcularVP(progresoPlaneado, presupuestoTotal);

            // Assert
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void CalcularVG_ConValoresValidos_RetornaValorCorreto()
        {
            // Arrange
            decimal progresoActual = 60;
            decimal presupuestoTotal = 1000;
            decimal esperado = 600;

            // Act
            var resultado = _calculadora.CalcularVG(progresoActual, presupuestoTotal);

            // Assert
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void CalcularVC_ProyectoConAhorro_RetornaPositivo()
        {
            // Arrange
            decimal valorGanado = 600;
            decimal costoReal = 500;
            decimal esperado = 100;

            // Act
            var resultado = _calculadora.CalcularVC(valorGanado, costoReal);

            // Assert
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void CalcularVC_ProyectoConSobrecosto_RetornaNegativo()
        {
            // Arrange
            decimal valorGanado = 400;
            decimal costoReal = 600;
            decimal esperado = -200;

            // Act
            var resultado = _calculadora.CalcularVC(valorGanado, costoReal);

            // Assert
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void CalcularIC_CostoRealCero_RetornaCero()
        {
            // Arrange
            decimal valorGanado = 500;
            decimal costoReal = 0;

            // Act
            var resultado = _calculadora.CalcularIC(valorGanado, costoReal);

            // Assert
            Assert.Equal(0, resultado);
        }

        [Fact]
        public void CalcularIC_MayorAUno_IndicaAhorroPresupuestario()
        {
            // Arrange
            decimal valorGanado = 600;
            decimal costoReal = 500;

            // Act
            var resultado = _calculadora.CalcularIC(valorGanado, costoReal);

            // Assert
            Assert.True(resultado > 1);
        }

        [Fact]
        public void CalcularIC_MenorAUno_IndicaSobrecosto()
        {
            // Arrange
            decimal valorGanado = 400;
            decimal costoReal = 600;

            // Act
            var resultado = _calculadora.CalcularIC(valorGanado, costoReal);

            // Assert
            Assert.True(resultado < 1);
        }

        [Fact]
        public void CalcularICr_ValorPlanificadoCero_RetornaCero()
        {
            // Arrange
            decimal valorGanado = 500;
            decimal valorPlaneado = 0;

            // Act
            var resultado = _calculadora.CalcularICr(valorGanado, valorPlaneado);

            // Assert
            Assert.Equal(0, resultado);
        }

        [Fact]
        public void InterpretarIC_MayorAUno_RetornaBajoPresupuesto()
        {
            // Arrange
            decimal indiceCosto = 1.2m;

            // Act
            var resultado = _calculadora.InterpretarIC(indiceCosto);

            // Assert
            Assert.Equal("Bajo presupuesto", resultado);
        }

        [Fact]
        public void InterpretarIC_MenorAUno_RetornaSobrePresupuesto()
        {
            // Arrange
            decimal indiceCosto = 0.8m;

            // Act
            var resultado = _calculadora.InterpretarIC(indiceCosto);

            // Assert
            Assert.Equal("Sobre presupuesto", resultado);
        }

        [Fact]
        public void InterpretarICr_MayorAUno_ReturnaAdelantado()
        {
            // Arrange
            decimal indiceCronograma = 1.1m;

            // Act
            var resultado = _calculadora.InterpretarICr(indiceCronograma);

            // Assert
            Assert.Equal("Adelantado", resultado);
        }

        [Fact]
        public void InterpretarICr_MenorAUno_ReturnaAtrasado()
        {
            // Arrange
            decimal indiceCronograma = 0.9m;

            // Act
            var resultado = _calculadora.InterpretarICr(indiceCronograma);

            // Assert
            Assert.Equal("Atrasado", resultado);
        }

        [Fact]
        public void CalcularMetricasActividad_ConDatosCompletos_CalculaTodosLosIndicadores()
        {
            // Arrange
            var actividad = new Actividad
            {
                Nombre = "Prueba",
                PresupuestoTotal = 1000,
                ProgresoPlaneado = 50,
                ProgresoActual = 60,
                CostoReal = 500
            };

            // Act
            var metricas = _calculadora.CalcularMetricasActividad(actividad);

            // Assert
            Assert.NotNull(metricas);
            Assert.Equal(500, metricas.ValorPlaneado);
            Assert.Equal(600, metricas.ValorGanado);
            Assert.Equal(100, metricas.VarianzaCosto);
            Assert.True(metricas.IndiceCosto > 0);
            Assert.True(metricas.IndiceCronograma > 0);
        }
    }
}
