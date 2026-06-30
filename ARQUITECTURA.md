# Guia de Arquitectura Limpia con Vertical Slices y CQRS

Esta guia documenta la estructura y las directrices de diseno del proyecto **Api**. La aplicacion usa **Arquitectura Limpia**, un **unico proyecto de API**, **Vertical Slices**, **CQRS** y **MediatR**.

---

## 1. Conceptos clave

### Proyecto unico de API

La solucion mantiene la arquitectura en un solo proyecto fisico (`Api.csproj`) para reducir complejidad de compilacion, referencias y despliegue. La separacion se mantiene de forma logica mediante carpetas, nombres claros y reglas internas de dependencia.

### Arquitectura Limpia

La regla principal es que las capas internas no dependen de detalles externos.

- **Domain:** contiene entidades, objetos de valor y reglas de negocio puras.
- **Application:** contiene casos de uso, validaciones, handlers y features.
- **Infrastructure:** contiene implementaciones externas como EF Core, configuraciones de persistencia, seeds y manejo de excepciones.
- **Presentation/API:** se expresa mediante controladores dentro de cada feature.

### Vertical Slices y CQRS

Las funcionalidades se organizan por caso de uso, no por tipo tecnico. Cada feature agrupa lo necesario para resolver una accion concreta:

- Controller o endpoint HTTP.
- Command o Query.
- Handler.
- Validator cuando aplica.
- DTO de respuesta, usando un unico DTO por forma de datos para evitar duplicidad.
- Respuestas paginadas con `PaginatedList<T>` cuando una consulta devuelve colecciones.

Esto mantiene alta cohesion y reduce el acoplamiento entre funcionalidades.

---

## 2. Estructura de carpetas

```text
Api/
|-- Application/
|   |-- Common/
|   |   `-- Behaviours/
|   `-- Features/
|       `-- Usuario/
|           |-- ActualizarUsuario.cs
|           |-- EliminarUsuario.cs
|           |-- ObtenerUsuario.cs
|           |-- ObtenerUsuarios.cs
|           `-- RegistrarUsuario.cs
|-- Domain/
|   |-- Common/
|   |-- Entities/
|   `-- ValueObjects/
|-- Infrastructure/
|   |-- Data/
|   |   |-- Configurations/
|   |   |-- ApplicationDbContext.cs
|   |   |-- ApplicationDbContextSchema.cs
|   |   `-- ApplicationDbContextSeed.cs
|   `-- Exceptions/
|-- Controllers/
|-- Program.cs
`-- WeatherForecast.cs
Api.Tests/
|-- Contracts/
|-- Factories/
|-- Infrastructure/
|-- ActualizarUsuarioTests.cs
|-- EliminarUsuarioTests.cs
|-- IntegrationTestBase.cs
|-- ObtenerUsuarioTests.cs
|-- ObtenerUsuariosTests.cs
|-- RegistrarUsuarioTests.cs
`-- UsuarioFeaturesTests.cs
Api.Tests.AppHost/
`-- AppHost.cs
```

---

## 3. Flujo de datos

```mermaid
graph TD
    Client[Cliente HTTP] --> Ctrl[Controller de la Feature]
    Ctrl --> Med[MediatR]
    Med --> Log[Logging Behaviour]
    Log --> Timer[Timer Behaviour]
    Timer --> Val[FluentValidation Pipeline]
    Val --> Handler[Handler]
    Handler --> DB[ApplicationDbContext / SQLite]
    Handler --> Dom[Domain Entities / Value Objects]
    Handler --> Ctrl
    Ctrl --> Client
```

---

## 4. Reglas de implementacion

### Codigo sin comentarios

No se usan comentarios dentro del codigo fuente. La intencion debe quedar clara mediante:

- Nombres descriptivos de clases, metodos, variables y records.
- Separacion limpia por carpetas y features.
- Handlers pequenos y enfocados.
- Documentacion en `ARQUITECTURA.md` cuando una decision afecte la estructura o el diseno.

Si una parte del codigo parece necesitar un comentario para entenderse, se debe preferir renombrar, extraer un metodo o simplificar la estructura.

### Domain

Las entidades encapsulan estado y comportamiento de negocio. Los objetos de valor se implementan con **Vogen** para obtener tipos fuertes, validacion centralizada y conversiones compatibles con EF Core.

### Application

Las features viven en `Application/Features`. Cada caso de uso debe mantenerse autocontenido en un archivo C# cuando sea razonable. Los controladores deben ser delgados y delegar la logica a MediatR. Los handlers usan `ApplicationDbContext` directamente para consultar o modificar datos.

Los comportamientos transversales viven en `Application/Common/Behaviours` y se ejecutan mediante el pipeline de MediatR. El orden actual es logging, medicion de tiempo, validacion y handler.

### Infrastructure

`ApplicationDbContext` hereda de `DbContext` y usa configuraciones de EF Core en `Infrastructure/Data/Configurations`. Los objetos de valor de Vogen se persisten mediante converters generados, por ejemplo `Email.EfCoreValueConverter`.

---

## 5. Features implementadas

### Usuarios

- `ObtenerUsuarios.cs`: lista usuarios con paginacion, valida pagina y tamano de pagina, y retorna `PaginatedList<UsuarioDto>`.
- `ObtenerUsuario.cs`: obtiene un usuario por identificador, valida el id y retorna `UsuarioDto` o `404`.
- `RegistrarUsuario.cs`: registra un usuario, valida nombre, apellido y correo, evita correos duplicados, y retorna `UsuarioDto`.
- `ActualizarUsuario.cs`: actualiza nombre, apellido y correo de un usuario existente, valida entrada, evita correos duplicados y retorna `UsuarioDto`.
- `EliminarUsuario.cs`: elimina usuarios mediante soft delete, valida el id y retorna `204` o `404`.

### Behaviours

- `LoggingBehaviour.cs`: registra inicio, finalizacion correcta y errores de cada request de MediatR.
- `TimerBehaviour.cs`: mide y registra el tiempo de ejecucion de cada request de MediatR.
- `ValidationBehaviour.cs`: ejecuta FluentValidation antes de llegar al handler.

### Dominio

- `Usuario`: entidad con `Id`, `Nombre`, `Apellido`, `Email`, `IsDeleted` y `DeletedAt`. Expone comportamiento para actualizar datos y aplicar soft delete.
- `Email`: objeto de valor Vogen que normaliza y valida correos electronicos.

### Datos

- `ApplicationDbContext`: contexto EF Core con `DbSet<Usuario>`.
- `ApplicationDbContextSchema`: asegura la existencia de la base y agrega columnas nuevas requeridas por el modelo cuando una base persistente ya existia antes del cambio.
- `UsuarioConfiguration`: mapeo de la entidad `Usuario`, conversion de `Email`, indice unico para correo y filtro global para ocultar registros con soft delete.
- `ApplicationDbContextSeed`: genera usuarios iniciales con Bogus cuando la base de datos esta vacia.

### Pruebas funcionales

- `Api.Tests`: proyecto NUnit con MVC Testing y Shouldly. Las pruebas llaman a la API por HTTP, atraviesan controller, MediatR, validadores, handlers y EF Core.
- `IntegrationTestBase`: contiene la configuracion base compartida de los tests, cliente HTTP y recreacion de base de datos.
- `Infrastructure`: contiene `ApiWebApplicationFactory`, que configura MVC Testing y reemplaza la base de datos.
- `Factories`: contiene factories con Bogus para crear datos fake aislados por prueba.
- `Contracts`: contiene requests y responses usados por las pruebas funcionales.
- Los tests se separan por tipo de feature: comandos en `RegistrarUsuarioTests`, `ActualizarUsuarioTests` y `EliminarUsuarioTests`; queries en `ObtenerUsuariosTests` y `ObtenerUsuarioTests`; flujo integrado en `UsuarioFeaturesTests`.
- Los tests incluyen edge cases de validacion, duplicados, limites de paginacion, paginas sin registros, usuarios inexistentes y comportamiento de soft delete.
- `Api.Tests.AppHost`: AppHost separado para levantar una base SQL Server efimera de pruebas cuando se necesite validar contra infraestructura Aspire.

---

## 6. Como agregar una nueva feature

1. Crear un archivo dentro de `Application/Features/<Agregado>/`.
2. Definir el controller de la operacion.
3. Definir el command o query.
4. Definir el response DTO.
5. Agregar validator si la entrada requiere validacion.
6. Implementar el handler con `ApplicationDbContext`.
7. Actualizar este documento si cambia la arquitectura, una regla de diseno o el listado de features.

