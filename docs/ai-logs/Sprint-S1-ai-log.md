# AI Usage Log - Sprint S1

## 1) Herramientas usadas

- **Herramienta/modelo:** Gemini, Antigravity
- **Para que se uso:**
	- Diseño de interfaces
	- Resolución de errores

## 2) Prompts clave (copiar/pegar) + enlace

Incluye 3-5 prompts que hayan influido en el resultado final (no hace falta todos los prompts, pero si los mas importantes; pueden ser mas de 5).

- **Prompt 1:** "¿Podrías ayudarme a generar los estilos para hacer unas tarjetas con los proyectos similares a las del mockup de la página de votación? "
- **Prompt 2:** "Teniendo en cuenta los métodos que hay en el servicio, necesito que generes una interfaz que tenga dos campos de input para poder modificar un proyecto, pero sólo los parámetros Título y Descripción "
- **Prompt 3:** "Necesito que me generes una tabla que almacene en la página principal todos los eventos creados y que tenga un icono para poder acceder a su respectiva PaginaEvento "

## 3) Salidas relevantes (resumen corto)

- **Salida 1:** Gemini mostró el código necesario para, mediante componentes de Radzen, generar las tarjetas con la información de los atributos de los proyectos. Este código fue complementado con algunos bloques de estilos, los cuales también fueron proporcionados por Gemini.
- **Salida 2:** Antigravity generó la interfaz requerida, pese a que la forma en la que decidió inicializar el DTO y actualizar el objeto original no fueran las deseadas 
- **Salida 3:** Antigravity generó la tabla sin dar problema alguno, la URL a la que enviar al usuario al pulsar el botón fue introducida a mano. 

## 4) Que aceptamos y que rechazamos (minimo 3 ejemplos)

- **Aceptado:** Uso de librerías de componentes (Radzen/Razor) porque debido a la inexperiencia del equipo con la sintaxis de Razor, las plantillas iniciales facilitaron el desarrollo de la interfaces.
- **Rechazado/corregido:** En los errores de compilación o ejecución, las soluciones de la IA a menudo carecían del contexto completo de la estructura interna del proyecto, así como de su arquitectura. Sin embargo, su capacidad para encontrar la raíz de los problemas fue fundamental para que el equipo desarrollara una solución propia que se integrara correctamente en la lógica del proyecto. 

## 5) Como lo verificamos

Marca al menos una:

- [ ] Tests unitarios (indicar cuales)
- [ ] Experimento / medicion (que, como, resultado)
- [ ] Consulta a la documentacion oficial / fuente tecnica (que fuente?)
- [X] Revision por pares (que se reviso y conclusion): Revisión de los componentes de las interfaces y la lógica propuesta por la IA, así como de las soluciones a los errores comprobando su correcta ejecución. Se comprobó que el código generado por la IA se integrara correctamente en la estructura del proyecto y que cumpliera con los requisitos funcionales.

## 6) Resultado final / decision humana

Mediante prueba y error ejecutando el proyecto y viendo la apariencia de la página web mediante el navegador, cada integrante del equipo ha ido ajustando la interfaz a su gusto basándose en una versión muy primitiva de los mockups proporcionados.
Quedó reflejado en diferentes commits a lo largo del desarrollo, destacando el commit d56ce5d "Pagina principal mejorada" que definió la apariencia del proyecto.

La resolución de errores propuesta por la IA se ha utilizado como guía para detectar la raíz de los problemas, pero las soluciones finales han sido desarrolladas por el equipo para asegurar su correcta integración en la lógica del proyecto.
