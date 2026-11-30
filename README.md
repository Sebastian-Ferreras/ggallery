# GGallery

Tu colección de videojuegos, GG.

Aplicación web para llevar el control de tu colección: cada juego tiene portada, plataforma, género, estado, horas jugadas, calificación y progreso de logros. Está hecha con ASP.NET Core Razor Pages (.NET 10) y SQLite.

> Estado: en desarrollo. Por ahora existe la base técnica (solución por capas, base de datos y datos de demostración); las pantallas llegan en las siguientes ramas.

## Requisitos

- SDK de .NET 10

No hace falta instalar ningún servidor de base de datos.

## Ejecutar

```bash
git clone https://github.com/Sebastian-Ferreras/ggallery.git
cd ggallery
dotnet run --project src/GGallery.Web
```

La app queda en <http://localhost:5080> y crea su base de datos sola (`ggallery.db`), con las migraciones y los datos de demostración.

## Usuario demo

- Usuario: `demo`
- Contraseña: `Demo1234`

Viene con 15 juegos ficticios, sin portadas.

## Comandos útiles

```bash
dotnet build
```

La compilación debe terminar sin advertencias.

Para empezar desde cero, detén la app y borra `ggallery.db` (y `wwwroot/uploads/` si existe); se recrea al iniciar.

Para no crear el usuario demo (por ejemplo en producción), pon `Seed:Enabled` en `false` en `appsettings.json`.

Para agregar una migración:

```bash
dotnet ef migrations add <Nombre> --project src/GGallery.Data --startup-project src/GGallery.Web
```

## Estructura

```text
src/
├── GGallery.Web    Razor Pages, layout, estilos y Program.cs
├── GGallery.Core   Entidades, enums, reglas, interfaces y servicios
├── GGallery.Data   AppDbContext, configuraciones, migraciones y seed
└── GGallery.Test   Reservado para las pruebas
```
