# ADR-001: Estandarización de la estructura de carpetas y proyectos

**Fecha:** 22/03/2026  
**Sprint:** S1  
**Estado:** Aprobado

## 1) Contexto

El repositorio se originó con un único proyecto situado en la raíz, compartiendo espacio con el archivo de solución (.sln). Al añadir un segundo proyecto, la estructura se volvió inconsistente. Esta falta de jerarquía dificultaba la navegación y el mantenimiento a medida que la solución crecía.

## 2) Opciones consideradas

- **Opcion A:** Estructura jerárquica, moviendo cada proyecto a su propia carpeta dentro de la solución.
- **Opcion B:** Estructura plana, con ambos proyectos en la raíz.
- **Opcion C:** No hacer nada, mantener la estructura original.

## 3) Criterios de decision

- **Mantenibilidad:** facilidad para navegar y gestionar el código a medida que la solución crece.
- **Escalabilidad:** capacidad para añadir nuevos proyectos sin complicar la estructura.
- **Consistencia:**: mantener una organización coherente que facilite la colaboración entre desarrolladores.

## 4) Decision tomada

Se optó por la **Opción A**, implementando una estructura jerárquica. Cada proyecto se movió a su propia carpeta dentro de la solución, lo que mejora la organización y facilita la navegación a medida que se añaden más proyectos en el futuro.

## 5) Consecuencias

- **Positivas:** mejora la organización, facilita la navegación y el mantenimiento a largo plazo, y permite una escalabilidad más sencilla al añadir nuevos proyectos.
- **Negativas / trade-offs:** requiere un esfuerzo inicial para reorganizar la estructura y actualizar las referencias en el proyecto.
- **Riesgos y mitigaciones:** el proceso de reorganización podría introducir errores si no se actualizan correctamente las referencias. Para mitigar esto, se realizó una revisión exhaustiva del código y se ejecutaron pruebas para asegurar que todo funcionaba correctamente después de la reestructuración. Además, se utilizó un rama diferente para realizar los cambios, permitiendo una revisión detallada antes de fusionar con la rama principal.

## 6) Evidencia

- **Commits:** "Reorganización de repositorio" y "Cambios de rutas en archivos .csproj"
- **Ejecución de pruebas:** Se compiló la solución correctamente, pasaron las pruebas unitarias y se ejecutó la aplicación sin errores.
