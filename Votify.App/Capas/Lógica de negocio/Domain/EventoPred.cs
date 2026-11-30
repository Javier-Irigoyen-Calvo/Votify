namespace Votify.Capas.Lógica_de_negocio.Domain
{
    public partial class EventoPred : Evento
    {

        public EventoPred()
        {
            this.Categorias = new List<Categoria>();
            this.nombre = string.Empty;
            this.descripcion = string.Empty;
            this.fechaHoraInicio = DateTime.Now;
            this.fechaHoraFin = DateTime.Now.AddHours(1);
            this.maxParticipantes = 20;
            this.PlantillaBaremoAsignada = 0; 
        }

        public EventoPred(string nombre, string descripcion, DateTime fechaHoraI, DateTime fechaHoraF, int maxParticipantes, string contraAdmin, string contraJurado)
        {
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.fechaHoraInicio = fechaHoraI;
            this.fechaHoraFin = fechaHoraF;
            this.Categorias= new List<Categoria>();
            this.contraAdmin = contraAdmin;
            this.contraJurado = contraJurado;
            this.maxParticipantes = maxParticipantes;
            this.PlantillaBaremoAsignada = 0;
        }

        public void AddCategoria(Categoria categoria)
        {
            this.Categorias.Add(categoria);
        }

        public void RemoveCategoria(Categoria categoria)
        {
            this.Categorias.Remove(categoria);
        }

        override
        public string ModalidadEvento()
        {
            return "Predeterminado";
        }
    }
}
