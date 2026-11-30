# ADR-003: Implementación del patrón estrategia para los modos de votación

**Fecha:** 02-05-2026  
**Sprint:** S2
**Estado:** Aprobado

## 1) Contexto

Uso de estructuras if-else para manejar los diferentes modos de votación (votos simple, voto por puntuación, voto baremado). Esto hace que el código sea difícil de mantener y extender, especialmente si se agregan nuevos modos de votación en el futuro.

## 2) Opciones consideradas

- **Opcion A:** Implementación del patrón estrategia, creando una interfaz común para los modos de votación (IEstrategiaVoto), y clases concretas para cada modo de votación (EstrategiaVotoSimple, EstrategiaVotoPuntuacion, EstrategiaVotoBaremado).
- **Opcion B:** Implementación del patrón estrategia junto con el patrón fábrica para crear instancias de las estrategias de votación, lo que permitiría una mayor flexibilidad en la creación de objetos. Creando una clase EstrategiaVotoCreator que se encargue de instanciar las estrategias de votación según el tipo seleccionado, siendo el contexto la clase Voto, que a partir de la referencia a IEstrategiaVoto, hará uso de los métodos necesarios para realizar el proceso de votación.
- **Opcion C:** Mantener el uso de estructuras if-else, agregando comentarios y documentación para mejorar la comprensión.

## 3) Criterios de decision

- **Mantenibilidad:** facilidad para entender y modificar el código.
- **Extensibilidad:** facilidad para agregar nuevos modos de votación sin modificar el código existente.
- **Independencia:** reducción del acoplamiento entre los modos de votación y el código que los utiliza.

## 4) Decision tomada

Se ha optado por la **Opción B**, implementando el patrón estrategia junto con el patrón fábrica para los modos de votación. Esto permitirá una mayor mantenibilidad y extensibilidad del código, facilitando la adición de nuevos modos de votación en el futuro sin afectar el código existente y la creación de las estrategias de votación.

## 5) Consecuencias

- **Positivas:** Mejora en la mantenibilidad y extensibilidad del código. Si se necesita añadir otros modos de votación, no se tendrá que modificar el código existente, sino simplemente agregar una nueva clase que implemente IEstrategiaVoto.
- **Negativas / trade-offs:** Aumento de la complejidad inicial y necesidad de comprender el patrón estrategia.
- **Riesgos y mitigaciones:** Posible mal uso del patrón estrategia, mitigado mediante revisiones de código con material de referencia.

## 6) Evidencia

Commit relevante: 7ddbac8 - Aplicación patrón Estrategia con los votos

Si hubo IA: referencia al AI Usage Log del sprint (solo si aplica). // falta esto
