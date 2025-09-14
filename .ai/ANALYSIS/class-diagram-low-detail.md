# Diagrama de Clases - Detalle Bajo

Este documento contiene las reglas y convenciones a seguir para generar un **Diagrama de Clases**, enfocándose en la comprensión de la arquitectura y el diseño general, omitiendo gran parte de los detalles de implementación y manteniendo los diagramas limpios y legibles.


`NIVEL DE DETALLE BAJO`

- Clases: `Omitir Value Objects`.
- Propiedades Públicas: `Omitir todas`.
- Propiedades Privadas: `Omitir todas`.
- Métodos Públicos: `Omitir todos`.
- Métodos Privados: `Omitir todos`.
- Parámetros de Métodos: `Omitir todos`.



## 1. Generación del Documento

### Contexto

Antes de generar el documento, inspecciona las clases y sus relaciones del `{{ proyecto, carpeta, archivo o módulo }}` indicada por el usuario.

### Framework

Usa PlantUML para generar el diagrama, siguiendo las especificaciones descritas en: http://plantuml.com/class-diagram

### Nomenclatura y Ubicación de Archivos

- Diagrama PlantUML: `class-diagram-low-detail.puml`
- Ubicación: Carpeta `/.docs` del proyecto



## 2. Clases

### Arquitectura y estereotipos

**Regla:** Las clases deben reflejar la arquitectura del sistema, medieante el uso de estereotipos (stereotypes) personalizados.

**Ejemplo de estereotipos de Arquitectura por Capas**

``` plantuml
skinparam class {
    BackgroundColor<<DTO>> #E6F3FF
    BackgroundColor<<interface>> #fff9e6ff
    BackgroundColor<<View>> #F0FFF0
    BackgroundColor<<Service>> #FFF0F5
    BackgroundColor<<Repository>> #F5F5DC
    ...
}
```



## 3. Relaciones entre Clases

### Relaciones de Herencia

**Regla:** En las relaciones de herencia se forzará de dirección de la relación para que la interface o la clase abstracta aparezca por encima de las clases que heredan, mediante el uso dentro de la flecha de las palabras clave de dirección: `u = up`, `d = down`, `l = left` y `r = right`.

**Ejemplo de relaciones de herencia:**
``` plantuml
SimpleComponentRenderer .u.|> IComponentRenderer : implementa
RichComponentRenderer .u.|> IComponentRenderer : implementa
```