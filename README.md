# Agenda telefónica (C# · Consola)

Práctica #01 – Estructura de Datos (UEA) · Unidad I: Tipos de datos.
Autora: Kerly Katherine Sócola Suárez (trabajo individual).
Sistema seleccionado: **A. Agenda telefónica**.

Aplicación de consola que permite registrar, visualizar y consultar contactos y mostrar un reporte de resumen.
Está hecha en C# (.NET 8) y organizada con Programación Orientada a Objetos.

## Qué guarda cada contacto

| Dato | Tipo en C# |
|---|---|
| Nombres | `string` |
| Teléfono (10 dígitos, empieza con 0) | `string` |
| Correo | `string` |
| Categoría (F = Familia, T = Trabajo, O = Otro) | `char` |
| Edad | `int` |
| Contacto favorito | `bool` |
| Edad promedio / % de favoritos (reporte) | `double` |

## Estructuras de datos usadas

- **Registro:** `struct Contacto` agrupa los datos de una persona.
- **Vector:** `Contacto[]` dentro de `Agenda` guarda los contactos (se amplía duplicando su tamaño cuando se llena).
- **Matriz:** `int[3, 2]` cuenta los contactos por categoría (filas) y condición de favorito (columnas) para el reporte.

## Clases

| Archivo | Contenido |
|---|---|
| `Contacto.cs` | Registro (`struct`) con campos privados y propiedades de solo lectura |
| `Agenda.cs` | Clase que administra el vector, las búsquedas y la matriz del reporte |
| `MenuAgenda.cs` | Clase con el menú y la lectura de datos validada |
| `Validador.cs` | Clase estática con las reglas de validación y conversiones de tipo |
| `Program.cs` | Punto de entrada |

## Cómo ejecutarlo

### Con Visual Studio Code
1. Instale [Visual Studio Code](https://code.visualstudio.com/), el [SDK de .NET 8](https://dotnet.microsoft.com/download) y la extensión **C#**.
2. abra la carpeta `AgendaTelefonica` en Visual Studio Code.
3. Abra una terminal (**Terminal > New Terminal**) y escriba `dotnet run`.

### Con la línea de comandos
```bash
git clone <URL-DEL-REPOSITORIO>
cd AgendaTelefonica
dotnet run
```
Requiere el [SDK de .NET 8](https://dotnet.microsoft.com/download) o superior.

## Menú

```
1. Registrar contacto
2. Visualizar contactos
3. Consultar por un criterio (nombre, categoría o favoritos)
4. Reporte de resumen
5. Salir
```

## Validaciones

- Nombres: solo letras y espacios (2 a 60 caracteres).
- Teléfono: 10 dígitos, empieza con 0, no se puede repetir.
- Correo: un solo `@` y dominio con punto.
- Categoría: F, T u O.
- Edad: número entero entre 0 y 120.
- Favorito: S o N.

Los errores se controlan con `try/catch` (`ArgumentException`, `FormatException`, `OverflowException`, `InvalidOperationException`).

## Uso de inteligencia artificial

Este proyecto se desarrolló con la ayuda de **Claude (Anthropic)** para diseñar el programa.
El detalle (para qué se usó, instrucciones principales y cómo se verificó) está en el Anexo D del informe.
