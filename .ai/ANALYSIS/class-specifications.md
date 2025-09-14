# Documento de Especificaciones de Clases

Este documento contiene las reglas y convenciones a seguir para generar un **Documento de Especificaciones de Clases**.



## 1. Generación del Documento

### Contexto

Antes de generar el documento, inspecciona las clases y sus relaciones del `{{ proyecto, carpeta, archivo o módulo }}` indicada por el usuario.

### Framework

Usa PlantUML para la generación de los diagramas, siguiendo las especificaciones descritas en: http://plantuml.com/class-diagram

### Nomenclatura y Ubicación de Archivos

- Diagrama PlantUML: `class-specifications.md`
- Ubicación: Carpeta `/.docs` del proyecto



## 2. Contenido

Organizado por capas o módulos, el documento debe incluir por cada clase o componente la siguiente información de forma muy sintética:

1. **Descripción general**
   
2. **Para cada clase/componente:**
   - **Responsabilidad:** Qué hace y para qué sirve
   - **Input:** Qué recibe (parámetros, datos de entrada)
   - **Output:** Qué devuelve o produce

3. **Relaciones:** Descripción de las relaciones entre componentes
   
4. **Flujo de Ejecución:** Secuencia de operaciones principales

5. **Patrones de Diseño:** Si aplican al diseño