# TareacaseApp

Aplicación de consola en C# para administrar tareas usando SQLite y Spectre.Console.

## Ejecutar

1. Abra `TareacaseApp.csproj` en Visual Studio.
2. Restaure los paquetes NuGet.
3. Ejecute el proyecto.

La aplicación crea automáticamente la tabla `tarea` al iniciar. Si encuentra la tabla antigua `libro`, migra sus títulos y fechas a tareas, asigna el estado inicial **No completada** y elimina la tabla antigua.

## Datos de una tarea

- Título
- Estado: `Completa` o `No completada`
- Fecha
