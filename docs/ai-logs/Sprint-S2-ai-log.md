# AI Usage Log - Sprint S2

## 1) Herramientas usadas

- **Herramienta/modelo:** Antigravity, Claude
- **Para que se uso:**
	- Creación de la página de usuario
	- Creación de tests unitarios para el patrón Fábrica

## 2) Prompts clave (copiar/pegar) + enlace

- **Prompt 1:** "(Código del método ObtenerEventosInscritosAsync) Habiendo hecho esto en el servicio, necesito una pagina llamada PaginaUsuario.razor que muestre la información de un usuario y la permita modificar (nombre, email y contraseña) además de un apartado donde aparezcan todos los proyectos que ha hecho ese usuario separados por los eventos en los que se ha inscrito y ha puesto esos proyectos, para mejor legibilidad, necesito en esa pagina una barra lateral donde aparezca un apartado llamado “Mi perfil” con la información del usuario mencionada anteriormente, y otro apartado llamado “Mis proyectos” donde aparezca lo ultimo que he dicho."
- **Prompt 2:** "(Adjuntados 17 archivos de código) A partir de estas clases, créame tests unitarios para comprobar el funcionamiento del patrón fábrica"

Enlace del chat: https://claude.ai/share/1a0b2177-6d7d-4e74-9ad3-56f7f08f94c1 
## 3) Salidas relevantes (resumen corto)
**Prompt 1** (Resumido con IA)

Nuevas funcionalidades: Se crearon métodos para actualizar datos de usuario (nombre, email, contraseña) y obtener sus eventos inscritos.

Página de Perfil (PaginaUsuario.razor): Se implementó una nueva vista con diseño moderno que incluye una barra lateral con dos secciones:

Mi perfil: Formulario para editar la información personal.

Mis proyectos: Listado de proyectos organizados por evento.

Navegación: Se añadió un botón de acceso directo a "Mi Perfil" en la barra superior de la página principal.

**Prompt 2** (Resumido con IA)

He generado 38 tests unitarios en xUnit para blindar tu implementación del patrón Factory. El grueso de las pruebas valida que los creadores de Eventos, Categorías y Proyectos asignen correctamente cada propiedad (nombres, fechas, IDs) y que inicialicen sus listas internas sin errores.

También he verificado las estrategias de votación, asegurando que cada Factory entregue el tipo exacto (Simple, Baremado o Puntuación) y que siempre devuelva instancias nuevas. Por último, incluí pruebas de arquitectura para confirmar que la jerarquía de clases y el polimorfismo del patrón funcionan perfectamente a nivel estructural.

## 4) Que aceptamos y que rechazamos (minimo 3 ejemplos)

- **Aceptado:** La lógica de negocio en la capa de servicios, porque tras una revisión técnica se confirmó que los métodos generados por la IA son correctos, funcionales y no requieren modificaciones adicionales.
- **Rechazado/corregido:** La directiva @page y la estructura de la URL, porque la IA omitió el parámetro del ID de usuario en el enlace, lo que obligó a corregir la ruta y declarar manualmente el [Parameter] en el bloque @code.
- **Rechazado/corregido:** El diseño visual de la lista de proyectos y del botón de perfil, porque la IA no mantuvo la consistencia estética con la página principal (display de proyectos) y generó un componente de perfil que no encajaba con la UI, requiriendo su sustitución por un menú desplegable con icono circular.

- **Aceptado:** Se ha copiado el código de los tests unitarios generado por la IA sin modificaciones (excepto el namespace).
- **Rechazado/corregido:** Se ha modificado el namespace propuesto por la IA y se ha eliminado la parte que comprueba la creación de estrategias porque ya se comprueba en PruebasCreadoresEstrategias.cs.

## 5) Como lo verificamos

Marca al menos una:

- [x] Tests unitarios (indicar cuales)
Se ha verificado que todos los tests unitarios generados por la IA se ejecutan correctamente y pasan sin errores, confirmando la validez de la implementación del patrón Factory.
- [ ] Experimento / medicion (que, como, resultado)
- [ ] Consulta a la documentacion oficial / fuente tecnica (que fuente?)
- [x] Revision por pares (que se reviso y conclusion)
Se realizó una revisión del código generado para el servicio, concluyendo que la lógica era válida a pesar de los fallos en la interfaz

## 6) Resultado final / decision humana

**Creación de la página de usuario**
Se conservó únicamente la lógica del servicio generada por la IA y se rediseñó toda la capa de presentación.

Los cambios finales reflejados en el repositorio incluyen:
- Corrección del enrutamiento para incluir el ID de usuario.
- Rediseño de la visualización de proyectos para que siguiera la estética de la página principal.
- Implementación manual de un componente de navegación ("Volver"), que no se especificó en el prompt.
- Sustitución del botón de perfil por un componente en forma de iono de persona con un menú desplegable con opciones de "Mi perfil" y "Cerrar sesión".

¿Cómo quedó reflejado en el repo?
- Se creo la clase PaginaUsuario.razor
- Se añadieron métodos al servicio para la gestión de usuarios.

Commit: 223ffae - Pagina Usuario funcional

**Creación de tests unitarios para el patrón Factory**
- Se creó la clase 'PruebasFabrica.cs' con 38 tests unitarios utilizando xUnit, cubriendo la creación de eventos, categorías, proyectos y estrategias de votación. Su contenido es idéntico al código generado por la IA, con la única modificación del namespace y se eliminó la parte que comprueba la creación de estrategias porque ya se comprueba en PruebasCreadoresEstrategias.cs.
- Commit: bd25ddd - Pruebas patrón fábrica.