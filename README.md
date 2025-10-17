# WeatherApi

API RESTful con operaciones CRUD para pronósticos del tiempo, construida con .NET 8, Swagger y SQLite.

## Requisitos

- .NET 8 SDK
- SQLite

## Instalación

dotnet restore
dotnet ef database update

text

## Ejecución

dotnet run --launch-profile http

text

Accede a la documentación Swagger en: http://localhost:5180/swagger

## Endpoints

- GET /weatherforecast - Obtener todos los pronósticos
- GET /weatherforecast/{id} - Obtener pronóstico por ID
- POST /weatherforecast - Crear nuevo pronóstico
- PUT /weatherforecast/{id} - Actualizar pronóstico
- DELETE /weatherforecast/{id} - Eliminar pronóstico

## Tecnologías

- ASP.NET Core 8
- Entity Framework Core
- SQLite
- Swagger/OpenAPI
