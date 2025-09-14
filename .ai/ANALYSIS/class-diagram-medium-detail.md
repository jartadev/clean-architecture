# Diagrama de Clases - Detalle Medio

Este documento contiene las reglas y convenciones a seguir para generar un **Diagrama de Clases**, enfocándose en la comprensión de la arquitectura y el diseño general, omitiendo gran parte de los detalles de implementación y manteniendo los diagramas limpios y legibles.


`NIVEL DE DETALLE MEDIO`

- Propiedades Públicas: `Incluir sólo las de tipo objeto o lista`.
- Propiedades Privadas: `Omitir todas`.
- Métodos Públicos: `Incluir todos`.
- Métodos Privados: `Omitir todos`.
- Parámetros de Métodos: `Incluir solo los de tipo objeto o IDs`.



## 1. Generación del Documento

### Contexto

Antes de generar el documento, inspecciona las clases y sus relaciones del `{{ proyecto, carpeta, archivo o módulo }}` indicada por el usuario.

### Framework

Usa PlantUML para generar el diagrama, siguiendo las especificaciones descritas en: http://plantuml.com/class-diagram

### Nomenclatura y Ubicación de Archivos

- Diagrama PlantUML: `class-diagram-medium-detail.puml`
- Ubicación: Carpeta `/.docs` del proyecto



## 2. Clases

### Arquitectura y estereotipos

**Regla:** Las clases deben reflejar la arquitectura del sistema, medieante el uso de estereotipos (stereotypes) personalizados.

**Ejemplo de estereotipos de Arquitectura por Capas**

``` plantuml
skinparam class {
    BackgroundColor<<Layer Name 1>> #E6F3FF
    BackgroundColor<<Layer Name 2>> #fff9e6ff
    BackgroundColor<<Layer Name 3>> #F0FFF0
    BackgroundColor<<Layer Name 4>> #FFF0F5
    BackgroundColor<<Layer Name 5>> #F5F5DC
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



## 4. Propiedades de Clase

### Propiedades Públicas

- **Regla:** Incluir en el diagrama sólo las propiedades públicas de tipo objeto o lista
- **Regla:** Omitir en el diagrama las propiedades públicas de tipo primitivo

### Propiedades Privadas

- **Regla:** Omitir en el diagrama todas las propiedades privadas



## 5. Métodos de Clase

### Métodos Públicos

- **Regla:** Incluir en el diagrama todos los métodos públicos

### Métodos Privados

- **Regla:** Omitir en el diagrama todos los métodos privados



## 5. Parámetros de Método

### Parámetros de Tipo Objeto

- **Regla:** Cuando un parámetro sea de tipo objeto, mostrar solo el tipo sin el nombre del parámetro
- **Incorrecto:** `+ PrintComponentGraph(node: ComponentNode): void`
- **Correcto:** `+ PrintComponentGraph(ComponentNode): void`
- **Incorrecto:** `+ ComponentService(context: SiteComponentDbContext)`
- **Correcto:** `+ ComponentService(SiteComponentDbContext)`

### Parámetros de IDs

- **Regla:** Cuando parámetros que sean IDs de entidades, mostrar solo el nombre del parámetro sin el tipo
- **Incorrecto:** `+ GetComponentGraphByPlantId(plantId: int): ComponentGraph`
- **Correcto:** `+ GetComponentGraphByPlantId(plantId): ComponentGraph`

### Resto de Parámetros

- **Regla:** Omitir cualquier otro parámetro que no corresponda a un ID o un Objeto.
- **Ejemplos:** `+ name: string` / `+ amount: int` / `+ isLast: bool`