using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Lógica_de_negocio.Strategy;
using Xunit;

namespace Pruebas
{
    public class PruebasEstrategiasVoto
    {
        private static Voto CrearVotoConRol(int puntuacion, Rol rol)
        {
            return new Voto
            {
                puntuacion = puntuacion,
                inscripcion = new Inscripcion { rol = rol }
            };
        }

        [Fact]
        public void EstrategiaVotoSimple_Validar_PuntuacionCorrecta_NoLanzaExcepcion()
        {
            var estrategia = new EstrategiaVotoSimple();
            var voto = new Voto { puntuacion = 1 };

            var excepcion = Record.Exception(() => estrategia.Validar(voto));

            Assert.Null(excepcion);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        [InlineData(-1)]
        public void EstrategiaVotoSimple_Validar_PuntuacionDistintaDeUno_LanzaExcepcion(int puntuacion)
        {
            var estrategia = new EstrategiaVotoSimple();
            var voto = new Voto { puntuacion = puntuacion };

            Assert.Throws<ArgumentException>(() => estrategia.Validar(voto));
        }

        [Fact]
        public void EstrategiaVotoSimple_CalcularPuntuacion_Jurado_AplicaMultiplicador()
        {
            var estrategia = new EstrategiaVotoSimple();
            var voto = CrearVotoConRol(1, Rol.Jurado);

            double resultado = estrategia.CalcularPuntuacion(voto);

            Assert.Equal(1.5, resultado);
        }

        [Fact]
        public void EstrategiaVotoSimple_CalcularPuntuacion_Participante_NoAplicaMultiplicador()
        {
            var estrategia = new EstrategiaVotoSimple();
            var voto = CrearVotoConRol(1, Rol.Participante);

            double resultado = estrategia.CalcularPuntuacion(voto);

            Assert.Equal(1.0, resultado);
        }

        [Fact]
        public void EstrategiaVotoSimple_ProcesarVoto_PuntuacionValidaActualizaPuntuacionFinal()
        {
            var estrategia = new EstrategiaVotoSimple();
            var voto = CrearVotoConRol(1, Rol.Jurado);

            voto.ProcesarVoto(estrategia);

            Assert.Equal(1.5, voto.puntuacionFinal);
        }

        [Fact]
        public void EstrategiaVotoPuntuacion_Validar_PuntuacionCero_NoLanzaExcepcion()
        {
            var estrategia = new EstrategiaVotoPuntuacion();
            var voto = new Voto { puntuacion = 0 };

            var excepcion = Record.Exception(() => estrategia.Validar(voto));

            Assert.Null(excepcion);
        }

        [Fact]
        public void EstrategiaVotoPuntuacion_Validar_PuntuacionPositiva_NoLanzaExcepcion()
        {
            var estrategia = new EstrategiaVotoPuntuacion();
            var voto = new Voto { puntuacion = 5 };

            var excepcion = Record.Exception(() => estrategia.Validar(voto));

            Assert.Null(excepcion);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(-10)]
        public void EstrategiaVotoPuntuacion_Validar_PuntuacionNegativa_LanzaExcepcion(int puntuacion)
        {
            var estrategia = new EstrategiaVotoPuntuacion();
            var voto = new Voto { puntuacion = puntuacion };

            Assert.Throws<ArgumentOutOfRangeException>(() => estrategia.Validar(voto));
        }

        [Theory]
        [InlineData(0, Rol.Participante, 0.0)]
        [InlineData(4, Rol.Participante, 4.0)]
        [InlineData(4, Rol.Jurado, 6.0)]
        [InlineData(4, Rol.Espectador, 4.0)]
        public void EstrategiaVotoPuntuacion_CalcularPuntuacion_AplicaReglasSegunRol(
            int puntuacion,
            Rol rol,
            double esperado)
        {
            var estrategia = new EstrategiaVotoPuntuacion();
            var voto = CrearVotoConRol(puntuacion, rol);

            double resultado = estrategia.CalcularPuntuacion(voto);

            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void EstrategiaVotoPuntuacion_ProcesarVoto_PuntuacionValidaActualizaPuntuacionFinal()
        {
            var estrategia = new EstrategiaVotoPuntuacion();
            var voto = CrearVotoConRol(4, Rol.Jurado);

            voto.ProcesarVoto(estrategia);

            Assert.Equal(6.0, voto.puntuacionFinal);
        }

        [Fact]
        public void EstrategiaVotoPuntuacion_ProcesarVoto_PuntuacionInvalidaNoActualizaPuntuacionFinal()
        {
            var estrategia = new EstrategiaVotoPuntuacion();
            var voto = CrearVotoConRol(-1, Rol.Jurado);

            Assert.Throws<ArgumentOutOfRangeException>(() => voto.ProcesarVoto(estrategia));
            Assert.Equal(0.0, voto.puntuacionFinal);
        }

        [Fact]
        public void EstrategiaVotoBaremado_Validar_SinDimensiones_LanzaExcepcion()
        {
            var estrategia = new EstrategiaVotoBaremado();
            var voto = new Voto { DimensionesValor = new List<DimensionValor>() };

            Assert.Throws<ArgumentException>(() => estrategia.Validar(voto));
        }

        [Fact]
        public void EstrategiaVotoBaremado_Validar_DimensionesNull_LanzaExcepcion()
        {
            var estrategia = new EstrategiaVotoBaremado();
            var voto = new Voto { DimensionesValor = null };

            Assert.Throws<ArgumentException>(() => estrategia.Validar(voto));
        }

        [Fact]
        public void EstrategiaVotoBaremado_Validar_ConDimensiones_NoLanzaExcepcion()
        {
            var estrategia = new EstrategiaVotoBaremado();
            var voto = new Voto
            {
                DimensionesValor = new List<DimensionValor>
                {
                    new DimensionValor("Innovación", 0.6, 10, "")
                }
            };

            var excepcion = Record.Exception(() => estrategia.Validar(voto));

            Assert.Null(excepcion);
        }

        [Fact]
        public void EstrategiaVotoBaremado_CalcularPuntuacion_SumaCorrectamente()
        {
            var estrategia = new EstrategiaVotoBaremado();
            var dimensiones = new List<DimensionValor>
            {
                new DimensionValor("Innovación", 0.6, 10, ""),
                new DimensionValor("Diseño", 0.4, 5, "")
            };
            var voto = new Voto { DimensionesValor = dimensiones };

            double resultado = estrategia.CalcularPuntuacion(voto);

            Assert.Equal(8.0, resultado);
        }

        [Fact]
        public void EstrategiaVotoBaremado_CalcularPuntuacion_PesoCeroNoAportaPuntos()
        {
            var estrategia = new EstrategiaVotoBaremado();
            var voto = new Voto
            {
                DimensionesValor = new List<DimensionValor>
                {
                    new DimensionValor("Innovación", 0.0, 10, ""),
                    new DimensionValor("Diseño", 0.5, 8, "")
                }
            };

            double resultado = estrategia.CalcularPuntuacion(voto);

            Assert.Equal(4.0, resultado);
        }

        [Fact]
        public void EstrategiaVotoBaremado_ProcesarVoto_DimensionesValidasActualizaPuntuacionFinal()
        {
            var estrategia = new EstrategiaVotoBaremado();
            var voto = new Voto
            {
                DimensionesValor = new List<DimensionValor>
                {
                    new DimensionValor("Innovación", 0.5, 6, ""),
                    new DimensionValor("Diseño", 0.5, 8, "")
                }
            };

            voto.ProcesarVoto(estrategia);

            Assert.Equal(7.0, voto.puntuacionFinal);
        }
    }
}
