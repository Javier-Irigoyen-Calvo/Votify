using Votify.Capas.Lógica_de_negocio.Domain;
using Votify.Capas.Presentación.DTO;

namespace Pruebas;

/// <summary>
/// Pruebas unitarias para todos los metodos MapearA*DTO del dominio.
/// Cubre: Categoria, Evento, Inscripcion, Premio, Proyecto y Usuario.
/// </summary>
public class MapeoDTOTests
{
    // -----------------------------------------------------------------
    // Helpers de construccion de entidades de dominio
    // -----------------------------------------------------------------

    private static Categoria CrearCategoria(
        int id = 1,
        string nombre = "Categoria Test",
        string descripcion = "Descripcion Test",
        int eventoId = 10)
    {
        return new Categoria
        {
            categoriaId = id,
            nombre = nombre,
            descripcion = descripcion,
            eventoId = eventoId,
            Proyectos = new List<Proyecto>()
        };
    }

    private static Votacion CrearVotacion(
        int id = 1,
        string nombre = "Votacion Test")
    {
        return new Votacion(nombre, CrearCategoria(), 0, 0, 0, 0, false, false, false, false, false, DateTime.Now, DateTime.Now.AddDays(1), 100)
        {
            votacionId = id,
            Premios = new List<Premio>()
        };
    }

    private static EventoPred CrearEventoPred(
        int id = 1,
        string nombre = "Evento Test",
        string descripcion = "Descripcion del evento",
        string contraAdmin = "adminPass",
        string contraJurado = "juradoPass")
    {
        var inicio = new DateTime(2025, 6, 1, 10, 0, 0);
        var fin = new DateTime(2025, 6, 1, 18, 0, 0);
        return new EventoPred(nombre, descripcion, inicio, fin, 20, contraAdmin, contraJurado)
        {
            eventoId = id
        };
    }

    private static Usuario CrearUsuario(
        int id = 1,
        string nombre = "Juan Garcia",
        string email = "juan@example.com",
        string contra = "secreta123")
    {
        return new Usuario(nombre, email, contra) { usuarioId = id };
    }

    private static Proyecto CrearProyecto(
        int id = 1,
        string titulo = "Proyecto Test",
        string descripcion = "Descripcion del proyecto",
        int eventoId = 10,
        string urlPortada = "https://ejemplo.com/img.png")
    {
        return new Proyecto
        {
            proyectoId = id,
            titulo = titulo,
            descripcion = descripcion,
            eventoId = eventoId,
            urlPortada = urlPortada,
            Categorias = new List<Categoria>()
        };
    }

    // -----------------------------------------------------------------
    // Categoria.MapearACategoriaDTO()
    // -----------------------------------------------------------------

    [Fact]
    public void Categoria_MapearACategoriaDTO_DevuelveCategoriaDTO()
    {
        var categoria = CrearCategoria();
        var dto = categoria.MapearACategoriaDTO();
        Assert.IsType<CategoriaDTO>(dto);
    }

    [Fact]
    public void Categoria_MapearACategoriaDTO_MapearId()
    {
        var categoria = CrearCategoria(id: 42);
        var dto = categoria.MapearACategoriaDTO();
        Assert.Equal(42, dto.categoriaId);
    }

    [Fact]
    public void Categoria_MapearACategoriaDTO_MapearNombre()
    {
        var categoria = CrearCategoria(nombre: "Innovacion");
        var dto = categoria.MapearACategoriaDTO();
        Assert.Equal("Innovacion", dto.nombre);
    }

    [Fact]
    public void Categoria_MapearACategoriaDTO_MapearDescripcion()
    {
        var categoria = CrearCategoria(descripcion: "Proyectos innovadores");
        var dto = categoria.MapearACategoriaDTO();
        Assert.Equal("Proyectos innovadores", dto.descripcion);
    }

    [Fact]
    public void Categoria_MapearACategoriaDTO_MapearEventoId()
    {
        var categoria = CrearCategoria(eventoId: 99);
        var dto = categoria.MapearACategoriaDTO();
        Assert.Equal(99, dto.eventoId);
    }

    // -----------------------------------------------------------------
    // Evento.MapearAEventoDTO()
    // -----------------------------------------------------------------

    [Fact]
    public void EventoPred_MapearAEventoDTO_DevuelveEventoPredDTO()
    {
        var evento = CrearEventoPred();
        var dto = evento.MapearAEventoDTO();
        Assert.IsType<EventoPredDTO>(dto);
    }

    [Fact]
    public void EventoPred_MapearAEventoDTO_MapearId()
    {
        var evento = CrearEventoPred(id: 55);
        var dto = evento.MapearAEventoDTO();
        Assert.Equal(55, dto.eventoId);
    }

    [Fact]
    public void EventoPred_MapearAEventoDTO_MapearNombre()
    {
        var evento = CrearEventoPred(nombre: "HackFest 2025");
        var dto = evento.MapearAEventoDTO();
        Assert.Equal("HackFest 2025", dto.nombre);
    }

    [Fact]
    public void EventoPred_MapearAEventoDTO_MapearFechas()
    {
        var evento = CrearEventoPred();
        var dto = evento.MapearAEventoDTO();
        Assert.Equal(evento.fechaHoraInicio, dto.fechaHoraInicio);
        Assert.Equal(evento.fechaHoraFin, dto.fechaHoraFin);
    }

    [Fact]
    public void EventoPred_MapearAEventoDTO_MapearContrasenas()
    {
        var evento = CrearEventoPred(contraAdmin: "adm", contraJurado: "jur");
        var dto = evento.MapearAEventoDTO();
        Assert.Equal("adm", dto.contraAdmin);
        Assert.Equal("jur", dto.contraJurado);
    }

    [Fact]
    public void EventoPred_MapearAEventoDTO_CategoriasMapeadas()
    {
        var evento = CrearEventoPred();
        var cat = CrearCategoria(eventoId: evento.eventoId);
        evento.AddCategoria(cat);
        var dto = evento.MapearAEventoDTO();
        // El DTO mapea la lista de Categoria del dominio (no los DTOs), verificamos que se preserva
        Assert.NotNull(dto.Categorias);
        Assert.Single(dto.Categorias);
    }

    // -----------------------------------------------------------------
    // Inscripcion.MapearAInscripcionDTO()
    // -----------------------------------------------------------------

    [Fact]
    public void Inscripcion_MapearAInscripcionDTO_DevuelveInscripcionDTO()
    {
        var usuario = CrearUsuario();
        var evento = CrearEventoPred();
        var inscripcion = new Inscripcion(Rol.Participante, usuario, evento) { inscripcionId = 7 };

        var dto = inscripcion.MapearAInscripcionDTO();

        Assert.IsType<InscripcionDTO>(dto);
    }

    [Fact]
    public void Inscripcion_MapearAInscripcionDTO_MapearId()
    {
        var usuario = CrearUsuario();
        var evento = CrearEventoPred();
        var inscripcion = new Inscripcion(Rol.Jurado, usuario, evento) { inscripcionId = 15 };

        var dto = inscripcion.MapearAInscripcionDTO();

        Assert.Equal(15, dto.inscripcionId);
    }

    [Fact]
    public void Inscripcion_MapearAInscripcionDTO_MapearRol_Participante()
    {
        var usuario = CrearUsuario();
        var evento = CrearEventoPred();
        var inscripcion = new Inscripcion(Rol.Participante, usuario, evento);

        var dto = inscripcion.MapearAInscripcionDTO();

        Assert.Equal(RolDTO.Participante, dto.rol);
    }

    [Fact]
    public void Inscripcion_MapearAInscripcionDTO_MapearRol_Jurado()
    {
        var usuario = CrearUsuario();
        var evento = CrearEventoPred();
        var inscripcion = new Inscripcion(Rol.Jurado, usuario, evento);

        var dto = inscripcion.MapearAInscripcionDTO();

        Assert.Equal(RolDTO.Jurado, dto.rol);
    }

    [Fact]
    public void Inscripcion_MapearAInscripcionDTO_MapearUsuarioId()
    {
        var usuario = CrearUsuario(id: 3);
        var evento = CrearEventoPred(id: 8);
        var inscripcion = new Inscripcion(Rol.Espectador, usuario, evento);

        var dto = inscripcion.MapearAInscripcionDTO();

        Assert.Equal(3, dto.usuarioId);
    }

    [Fact]
    public void Inscripcion_MapearAInscripcionDTO_MapearEventoId()
    {
        var usuario = CrearUsuario(id: 1);
        var evento = CrearEventoPred(id: 8);
        var inscripcion = new Inscripcion(Rol.Espectador, usuario, evento);

        var dto = inscripcion.MapearAInscripcionDTO();

        Assert.Equal(8, dto.eventoId);
    }

    [Fact]
    public void Inscripcion_MapearAInscripcionDTO_UsuarioMapeadoCorrectamente()
    {
        var usuario = CrearUsuario(nombre: "Ana Lopez");
        var evento = CrearEventoPred();
        var inscripcion = new Inscripcion(Rol.Participante, usuario, evento);

        var dto = inscripcion.MapearAInscripcionDTO();

        Assert.NotNull(dto.usuario);
        Assert.Equal("Ana Lopez", dto.usuario.nombre);
    }

    [Fact]
    public void Inscripcion_MapearAInscripcionDTO_EventoMapeadoCorrectamente()
    {
        var usuario = CrearUsuario();
        var evento = CrearEventoPred(nombre: "Copa Robotics");
        var inscripcion = new Inscripcion(Rol.Participante, usuario, evento);

        var dto = inscripcion.MapearAInscripcionDTO();

        Assert.NotNull(dto.evento);
        Assert.Equal("Copa Robotics", dto.evento.nombre);
    }

    // -----------------------------------------------------------------
    // Premio.MapearAPremioDTO()
    // -----------------------------------------------------------------
    //
    // NOTA: Premio.MapearAPremioDTO() llama internamente a ganador.MapearAUsuarioDTO(),
    // que a su vez intenta mapear los Premios del ganador. Para evitar la recursion
    // infinita en los tests, el usuario ganador NO debe tener premios en su lista.
    // (Este ciclo es un bug latente en el codigo de produccion).

    [Fact]
    public void Premio_MapearAPremioDTO_DevuelvePremioDTO()
    {
        var ganador = CrearUsuario(); // sin premios -> no hay recursion
        var votacion = CrearVotacion();
        var premio = new Premio(1, "Mejor Proyecto", "Al proyecto mas innovador", votacion, ganador);

        var dto = premio.MapearAPremioDTO();

        Assert.IsType<PremioDTO>(dto);
    }

    [Fact]
    public void Premio_MapearAPremioDTO_MapearId()
    {
        var ganador = CrearUsuario();
        var votacion = CrearVotacion();
        var premio = new Premio(99, "Premio Oro", "Desc", votacion, ganador);

        var dto = premio.MapearAPremioDTO();

        Assert.Equal(99, dto.premioId);
    }

    [Fact]
    public void Premio_MapearAPremioDTO_MapearNombre()
    {
        var ganador = CrearUsuario();
        var votacion = CrearVotacion();
        var premio = new Premio(1, "Premio Platino", "Desc", votacion, ganador);

        var dto = premio.MapearAPremioDTO();

        Assert.Equal("Premio Platino", dto.nombre);
    }

    [Fact]
    public void Premio_MapearAPremioDTO_MapearDescripcion()
    {
        var ganador = CrearUsuario();
        var votacion = CrearVotacion();
        var premio = new Premio(1, "Nombre", "Descripcion especial", votacion, ganador);

        var dto = premio.MapearAPremioDTO();

        Assert.Equal("Descripcion especial", dto.descripcion);
    }

    [Fact]
    public void Premio_MapearAPremioDTO_GanadorMapeadoCorrectamente()
    {
        var ganador = CrearUsuario(nombre: "Carlos Ruiz"); // sin premios -> seguro
        var votacion = CrearVotacion();
        var premio = new Premio(1, "N", "D", votacion, ganador);

        var dto = premio.MapearAPremioDTO();

        Assert.NotNull(dto.ganador);
        Assert.Equal("Carlos Ruiz", dto.ganador.nombre);
    }

    [Fact]
    public void Premio_MapearAPremioDTO_VotacionMapeadaCorrectamente()
    {
        var ganador = CrearUsuario();
        var votacion = CrearVotacion(nombre: "Finales");
        var premio = new Premio(1, "N", "D", votacion, ganador);

        var dto = premio.MapearAPremioDTO();

        Assert.NotNull(dto.votacion);
        Assert.Equal("Finales", dto.votacion.nombre);
    }

    // -----------------------------------------------------------------
    // Proyecto.MapearAProyectoDTO()
    // -----------------------------------------------------------------

    [Fact]
    public void ProyectoPred_MapearAProyectoDTO_DevuelveProyectoPredDTO()
    {
        var proyecto = CrearProyecto();
        var dto = proyecto.MapearAProyectoDTO();
        Assert.IsType<ProyectoDTO>(dto);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_MapearId()
    {
        var proyecto = CrearProyecto(id: 77);
        var dto = proyecto.MapearAProyectoDTO();
        Assert.Equal(77, dto.proyectoId);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_MapearTitulo()
    {
        var proyecto = CrearProyecto(titulo: "App de reciclaje");
        var dto = proyecto.MapearAProyectoDTO();
        Assert.Equal("App de reciclaje", dto.Titulo);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_MapearDescripcion()
    {
        var proyecto = CrearProyecto(descripcion: "Una app para ayudar a reciclar");
        var dto = proyecto.MapearAProyectoDTO();
        Assert.Equal("Una app para ayudar a reciclar", dto.Descripcion);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_MapearEventoId()
    {
        var proyecto = CrearProyecto(eventoId: 33);
        var dto = proyecto.MapearAProyectoDTO();
        Assert.Equal(33, dto.EventoId);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_MapearUrlPortada()
    {
        var proyecto = CrearProyecto(urlPortada: "https://cdn.com/portada.jpg");
        var dto = proyecto.MapearAProyectoDTO();
        Assert.Equal("https://cdn.com/portada.jpg", dto.urlPortada);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_CategoriasVacias_ListaVaciaEnDTO()
    {
        var proyecto = CrearProyecto();
        var dto = proyecto.MapearAProyectoDTO();
        Assert.NotNull(dto.Categorias);
        Assert.Empty(dto.Categorias);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_ConCategoria_CategoriaMapeada()
    {
        var proyecto = CrearProyecto();
        var cat = CrearCategoria(nombre: "Robotica");
        proyecto.Categorias = new List<Categoria> { cat };

        var dto = proyecto.MapearAProyectoDTO();

        Assert.Single(dto.Categorias);
        Assert.Equal("Robotica", dto.Categorias[0].nombre);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_SinUsuario_UsuarioDTOEsNull()
    {
        var proyecto = CrearProyecto();
        proyecto.usuario = null;

        var dto = proyecto.MapearAProyectoDTO();

        Assert.Null(dto.Usuario);
    }

    [Fact]
    public void Proyecto_MapearAProyectoDTO_ConUsuario_UsuarioMapeado()
    {
        var proyecto = CrearProyecto();
        proyecto.usuario = CrearUsuario(nombre: "Maria Sanz");

        var dto = proyecto.MapearAProyectoDTO();

        Assert.NotNull(dto.Usuario);
        Assert.Equal("Maria Sanz", dto.Usuario.nombre);
    }

    // -----------------------------------------------------------------
    // Usuario.MapearAUsuarioDTO()
    // -----------------------------------------------------------------

    [Fact]
    public void Usuario_MapearAUsuarioDTO_DevuelveUsuarioDTO()
    {
        var usuario = CrearUsuario();
        var dto = usuario.MapearAUsuarioDTO();
        Assert.IsType<UsuarioDTO>(dto);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTO_MapearId()
    {
        var usuario = CrearUsuario(id: 5);
        var dto = usuario.MapearAUsuarioDTO();
        Assert.Equal(5, dto.usuarioId);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTO_MapearNombre()
    {
        var usuario = CrearUsuario(nombre: "Laura Perez");
        var dto = usuario.MapearAUsuarioDTO();
        Assert.Equal("Laura Perez", dto.nombre);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTO_MapearEmail()
    {
        var usuario = CrearUsuario(email: "laura@test.com");
        var dto = usuario.MapearAUsuarioDTO();
        Assert.Equal("laura@test.com", dto.email);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTO_MapearContrasenya()
    {
        var usuario = CrearUsuario(contra: "miContra!");
        var dto = usuario.MapearAUsuarioDTO();
        Assert.Equal("miContra!", dto.contrasenya);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTOConIncluirProyectosTrue_IncludeProyectos()
    {
        var usuario = CrearUsuario();
        var proyecto = CrearProyecto(titulo: "App Fitness");
        proyecto.usuario = usuario;
        usuario.Proyectos = new List<Proyecto> { proyecto };

        var dto = usuario.MapearAUsuarioDTO(incluirProyectos: true);

        Assert.NotNull(dto.Proyectos);
        Assert.Single(dto.Proyectos);
        Assert.Equal("App Fitness", dto.Proyectos.First().Titulo);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTOConIncluirProyectosFalse_ListaVacia()
    {
        var usuario = CrearUsuario();
        var proyecto = CrearProyecto(titulo: "App Fitness");
        proyecto.usuario = usuario;
        usuario.Proyectos = new List<Proyecto> { proyecto };

        var dto = usuario.MapearAUsuarioDTO(incluirProyectos: false);

        Assert.NotNull(dto.Proyectos);
        Assert.Empty(dto.Proyectos);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTO_SinParametro_IncludeProyectosPorDefecto()
    {
        var usuario = CrearUsuario();
        var proyecto = CrearProyecto(titulo: "Proyecto Defecto");
        proyecto.usuario = usuario;
        usuario.Proyectos = new List<Proyecto> { proyecto };

        // Sin parametro -> llama a MapearAUsuarioDTO(true)
        var dto = usuario.MapearAUsuarioDTO();

        Assert.NotNull(dto.Proyectos);
        Assert.Single(dto.Proyectos);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTO_PremiosMapeados()
    {
        // El ganador del premio debe ser un usuario DIFERENTE sin premios asignados,
        // para evitar la recursion infinita (Premio->Usuario->Premio->...).
        var ganadorSinPremios = CrearUsuario(id: 2, nombre: "Ganador Externo");
        var usuarioQueConsultamos = CrearUsuario(id: 1, nombre: "Organizador");
        var votacion = CrearVotacion();
        var premio = new Premio(1, "Mejor UX", "Premio diseno", votacion, ganadorSinPremios);
        usuarioQueConsultamos.Premios = new List<Premio> { premio };

        var dto = usuarioQueConsultamos.MapearAUsuarioDTO();

        Assert.NotNull(dto.Premios);
        Assert.Single(dto.Premios);
        Assert.Equal("Mejor UX", dto.Premios.First().nombre);
    }

    [Fact]
    public void Usuario_MapearAUsuarioDTO_SinPremios_ListaVacia()
    {
        var usuario = CrearUsuario();
        // Premios vacios por defecto en el constructor
        var dto = usuario.MapearAUsuarioDTO();
        Assert.NotNull(dto.Premios);
        Assert.Empty(dto.Premios);
    }
}
