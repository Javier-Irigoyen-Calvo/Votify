namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class DimensionValor
    {
        public DimensionValor() 
        {
            this.nombre = "";
            this.peso = 0.0;
            this.valor = 0;
            this.comentarioDimensionValor = "";
            this.Votos = new List<Voto>();
        }

        public DimensionValor(string nombre, double peso, int valor, string comentarioDimensionValor)
        {
            this.nombre = nombre;
            this.peso = peso;
            this.valor = valor;
            this.comentarioDimensionValor = comentarioDimensionValor;
            this.Votos = new List<Voto>();
        }

        public double ValorPonderado()
        {
            return valor * peso;
        }
    }
}
