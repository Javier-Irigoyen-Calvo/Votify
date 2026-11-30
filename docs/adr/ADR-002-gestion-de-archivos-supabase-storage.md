# ADR-002: Gestión de archivos con Supabase Storage

**Fecha:** 29-04-2026
**Sprint:** S2
**Estado:** Aprobado

## 1) Contexto

Necesidad de implementar la gestión de archivos, concretamente para el almacenamiento de imágenes de portada de un proyecto y futuras funcionalidades.

## 2) Opciones consideradas

Lista 2-4 alternativas de diseno realistas (incluye "no hacer nada" si aplica).

- **Opcion A:** Almacenamiento en Supabase Storage, aprovechando su integración con la base de datos y su facilidad de uso.
- **Opcion B:** Almacenamiento en la base de datos como bytes, lo que simplificaría la gestión pero podría afectar al rendimiento y escalabilidad. No recomendable.
- **Opcion C:** Almacenamiento en un servicio externo como AWS S3, lo que podría ofrecer mayor escalabilidad pero añadiría complejidad y coste adicional.

## 3) Criterios de decision

- **Integración:** facilidad de integración con la infraestructura existente.
- **Rendimiento:** impacto en el rendimiento de la aplicación.
- **Escalabilidad:** capacidad de manejar grandes volúmenes de archivos a medida que la aplicación crece.

## 4) Decision tomada

Se opta por la **Opción A: Almacenamiento en Supabase Storage**, debido a su integración nativa con la base de datos que ya usamos, su facilidad de uso y su suficiente rendimiento para las necesidades actuales del proyecto. En la base de datos se almacena tanto la URL del archivo como su ID en Supabase Storage y su nombre original para facilitar su gestión. Estos datos se guardarán como atributos del proyecto, lo que permitirá una fácil asociación entre el proyecto y su imagen de portada.

## 5) Consecuencias

- **Positivas:** facilidad de integración, buen rendimiento, y escalabilidad adecuada para las necesidades actuales y futuras del proyecto.
- **Negativas / trade-offs:** dependencia de un servicio externo (Supabase Storage) y posible coste asociado a medida que el volumen de archivos crece.
- **Riesgos y mitigaciones:** riesgo de pérdida de archivos o problemas de disponibilidad del servicio, posible mitigación mediante la implementación de copias de seguridad regulares (no pensado aún).

## 6) Evidencia

Commits relevantes:
- f927a9f - Lógica de votación con baremos
- 11ab2b1 - Funcionalidad votación con baremos

Creación de bucket en Supabase Storage: imagenes-portada-proyectos