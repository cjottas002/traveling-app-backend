# TravelingApp Backend

API REST para la gestion de viajes, desarrollada con .NET 10 y arquitectura Clean Architecture + CQRS.

## Tecnologias

- .NET 10 LTS (C#)
- CQRS con MediatR
- Entity Framework Core + PostgreSQL
- ASP.NET Core Identity (autenticacion JWT)
- FluentValidation
- AutoMapper
- Redis (cache distribuido)
- OpenAPI de ASP.NET Core, Scalar y ReDoc
- Docker + Docker Compose (Alpine)
- Integracion continua con GitHub Actions

## Estructura del proyecto

```
src/
  Domain/TravelingApp.Domain/                    Entidades de dominio
  Application/TravelingApp.Application/          Handlers CQRS, DTOs, validadores, interfaces, behaviors
  Infrastructure/TravelingApp.Infrastructure/    DbContext, migraciones, repositorios, servicios (Redis, JWT), datos iniciales
  Presentation/TravelingApp.Api/                 Entry point: controllers, middleware, DI, OpenAPI
test/
  TravelingApp.UnitTest/                         Tests unitarios con NUnit
Directory.Build.props            Configuracion comun de los proyectos
Directory.Packages.props         Versiones de los paquetes
.deploy/
  docker-compose.yml             Servicios base (app, PostgreSQL, Redis)
  docker-compose.override.yml    Configuracion (puertos, env, volumes, resources)
  .env                           Variables de entorno
.github/workflows/
  ci-cd.yml                      Compilacion, tests e imagen Docker
```

## Requisitos

- Docker
- GNU Make (en Windows, con Git Bash)
- .NET 10 SDK, solo para ejecutar la API fuera de Docker o pasar los tests

## Puesta en marcha

```bash
make install
```

Construye la API y la levanta con PostgreSQL y Redis en `http://localhost:5090`, con datos de ejemplo.

| Comando | Descripcion |
|---------|-------------|
| `make install` | Construye la imagen y levanta todo |
| `make up` | Levanta todo sin reconstruir |
| `make down` | Lo detiene y conserva los datos |
| `make db` | Levanta solo PostgreSQL y Redis |
| `make test-unit` | Ejecuta los tests unitarios |

## Configuracion

Los secretos (connection string, JWT key) se configuran via variables de entorno o `appsettings.Development.json`.
- PostgreSQL: `postgres` / `postgres` en puerto 5434
- Redis: `localhost:6380`

## Ejecucion local

Levanta solo las bases de datos y arranca la API desde la terminal o el IDE:

```bash
make db
dotnet run --project src/Presentation/TravelingApp.Api
```

`make db` detiene la API de Docker, porque usa el mismo puerto.

La API estara disponible en `http://localhost:5090`.

- `Development`: referencia interactiva con Scalar en `/scalar/v1`.
- `Production`: referencia publica de solo lectura con ReDoc en `/docs`.
- En ambos entornos, el documento OpenAPI esta en `/openapi/v1.json`.

## Docker

| Servicio | Imagen | Puerto |
|----------|--------|--------|
| api | Alpine (.NET 10) | 5090 |
| postgres | postgres:18.3-alpine | 5434 |
| redis | redis:8.6.2-alpine | 6380 |

## Tests

```bash
make test-unit
```

## Endpoints principales

| Metodo | Ruta | Auth | Descripcion |
|--------|------|------|-------------|
| POST | /api/Account/Login | No | Login, devuelve JWT |
| POST | /api/Account/Register | No | Registro de usuario |
| GET | /api/User/List | Admin | Lista usuarios paginada |
| GET | /api/Destination/List | Bearer | Lista destinos paginada |
| GET | /api/Destination/GetById/{id} | Bearer | Detalle de destino |
| POST | /api/Destination/Create | Admin | Crear destino |
| PUT | /api/Destination/Update | Admin | Editar destino |
| DELETE | /api/Destination/Delete/{id} | Admin | Borrar destino |

## Datos iniciales

- Destinos: Playa de Cancún, Alpes Suizos, Tokio, Amazonas
