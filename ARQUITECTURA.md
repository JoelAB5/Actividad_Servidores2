# Guía de Arquitectura Limpia con Vertical Slices y CQRS (Proyecto Único API)

Esta guía documenta la estructura y las directrices de diseño para el proyecto **API**, el cual está implementado bajo un enfoque de **Arquitectura Limpia (Clean Architecture)** utilizando un **único proyecto de API** y estructurado mediante **Rebanadas Verticales (Vertical Slices)** y **CQRS (Command Query Responsibility Segregation)** con **MediatR**.

---

## 1. Conceptos Clave

### ¿Por qué un solo proyecto API?
En lugar de dividir la solución en múltiples proyectos físicos (`.csproj`) que añaden sobrecarga de compilación y complejidad de configuración, utilizamos una **arquitectura lógica en capas** dentro del mismo proyecto. Las capas se separan mediante carpetas y reglas claras de dependencias internas, lo que simplifica el desarrollo y despliegue (especialmente útil en entornos de microservicios o aplicaciones medianas).

### Arquitectura Limpia (Clean Architecture)
El principio fundamental es la **Regla de Dependencia**: el código de las capas internas no debe conocer nada sobre las capas externas.
- **Dominio (Domain):** El núcleo de la aplicación. Contiene reglas de negocio puras, entidades y objetos de valor. No tiene dependencias de bases de datos, APIs o frameworks.
- **Aplicación (Application):** Contiene los casos de uso y la lógica de aplicación. Coordina el flujo de datos desde y hacia el dominio.
- **Infraestructura (Infrastructure):** Detalles de implementación externa: acceso a base de datos (EF Core), integraciones con APIs externas, servicios de correo, etc.
- **Presentación / API (Controllers/Endpoints):** El punto de entrada de la aplicación. Recibe peticiones HTTP, delega la ejecución a la capa de Aplicación a través de CQRS/MediatR y retorna respuestas HTTP.

### Rebanadas Verticales (Vertical Slices)
En lugar de organizar la capa de **Aplicación** de forma horizontal (todos los validadores juntos, todos los DTOs juntos, todos los controladores juntos), nos organizamos por **Features (Funcionalidades)**.
Cada feature (por ejemplo, `CreateUsuario`, `GetUsuario`) es una "rebanada" vertical que contiene todo lo necesario para cumplir con ese caso de uso específico:
- El Command o Query.
- El Handler (manejador).
- El Validador (FluentValidation).
- Las respuestas (DTOs) exclusivas de ese caso de uso.

Esto maximiza la **cohesión** y minimiza el **acoplamiento**; si necesitas cambiar la lógica de creación de un usuario, solo modificas la carpeta de esa Feature, sin riesgo de romper otras partes del sistema.

---

## 2. Estructura de Carpetas

La estructura dentro del proyecto `Api` se organiza de la siguiente manera:

```
Api/
├── Domain/                         # Capa de Dominio (Sin dependencias externas)
│   ├── Common/                     # Clases base (Entity, DomainEvent)
│   ├── Entities/                   # Entidades de dominio (ej. Usuario.cs)
│   ├── ValueObjects/               # Objetos de valor con Vogen (ej. Email.cs)
│   └── Exceptions/                 # Excepciones específicas de dominio
│
├── Application/                    # Capa de Aplicación (Lógica de Casos de Uso)
│   ├── Common/                     # Interfaces, Comportamientos (Pipelines), Excepciones
│   │   ├── Behaviours/             # MediatR Pipeline Behaviours (Validación, Logging)
│   │   └── Interfaces/             # Contratos/Interfaces (ej. IApplicationDbContext.cs)
│   └── Features/                   # Rebanadas Verticales agrupadas por Agregado/Entidad
│       └── Usuarios/               # Grupo de características para Usuarios
│           ├── CreateUsuario/      # Caso de uso: Crear Usuario
│           │   └── CreateUsuario.cs
│           ├── GetUsuario/         # Caso de uso: Obtener Usuario por ID
│           │   └── GetUsuario.cs
│           └── GetUsuarios/        # Caso de uso: Listar Usuarios
│               └── GetUsuarios.cs
│
├── Infrastructure/                 # Capa de Infraestructura (Implementaciones Externas)
│   └── Data/                       # Acceso a Datos (EF Core)
│       ├── ApplicationDbContext.cs # Contexto de BD
│       ├── ApplicationDbContextSeed.cs # Semilla de base de datos con Bogus
│       ├── Configurations/         # Mapeos de EF Core (IEntityTypeConfiguration)
│       └── Migrations/             # Migraciones generadas por EF Core
│
├── Controllers/                    # Capa de Presentación (Controladores de la API)
│   ├── ApiControllerBase.cs        # Controlador base con MediatR inyectado
│   └── UsuariosController.cs       # Endpoints expuestos para Usuarios
│
└── Program.cs                      # Configuración de servicios y pipeline de middleware
```

---

## 3. Reglas de Dependencia y Flujo de Datos

El flujo de una solicitud HTTP típica sigue el siguiente camino:

```mermaid
graph TD
    Client[Cliente HTTP] -->|1. Petición HTTP| Ctrl[Controller / Endpoint]
    Ctrl -->|2. Envía Command/Query| Med[MediatR Mediator]
    Med -->|3. Ejecuta Pipeline Validation| Val[FluentValidation]
    Val -->|4. Ejecuta| Handler[Feature Handler]
    Handler -->|5. Consulta/Modifica| DB[DbContext / SQLite]
    Handler -->|6. Manipula Reglas de Negocio| Dom[Domain Entities / Value Objects]
    Handler -->|7. Retorna Response DTO| Ctrl
    Ctrl -->|8. Respuesta JSON| Client
```

### Reglas estrictas:
1. **Dominio** no puede hacer `using` de `Application`, `Infrastructure` o `Controllers`.
2. **Aplicación** solo puede hacer `using` de `Domain`. Para interactuar con la base de datos o servicios externos, define interfaces en `Application/Common/Interfaces/` y deja que **Infraestructura** las implemente.
3. **Infraestructura** puede depender de `Application` (para implementar sus interfaces) y de `Domain` (para mapear las entidades).
4. **Program.cs** tiene acceso a todas las capas para realizar la Inyección de Dependencias (DI) al arrancar la aplicación.

---

## 4. Guía de Implementación por Capas

### Capa de Dominio (Domain)
Define tus clases de negocio puras.
- **Entidades:** Tienen identidad (un ID) y encapsulan su propio estado y comportamiento (evitar entidades anémicas). No contienen objetos de valor manuales ni heredan de ellos.
- **Objetos de Valor:** En lugar de heredar de una clase base común y escribir código repetitivo, son representados usando la librería **Vogen** (Source Generator). Esto garantiza tipos fuertemente tipados, inmutabilidad nativa, prevención de estados vacíos o inválidos (vía constructores restringidos) y mejor rendimiento mediante tipos de valor (`struct` parciales).

### Capa de Aplicación (Application)
Agrupa las Features en subcarpetas dentro de `Application/Features/`.
Para mantener la simplicidad y reducir el número de archivos en el explorador de soluciones, se recomienda agrupar los componentes de una feature de lectura/escritura pequeña en un solo archivo C# (por ejemplo, `CreateUsuario.cs` que encapsula la clase `CreateUsuarioCommand`, `CreateUsuarioCommandHandler`, `CreateUsuarioCommandValidator` y `CreateUsuarioResponse`).

### Capa de Infraestructura (Infrastructure)
Aquí se implementa `ApplicationDbContext` heredando de `DbContext`. Utiliza las configuraciones fluidas (`IEntityTypeConfiguration<T>`) para mapear las entidades de Dominio a la Base de Datos. Para persistir los objetos de valor de Vogen, se configuran las conversiones de manera limpia mediante los **Value Converters** generados automáticamente por Vogen (ej. `.HasConversion<Email.EfCoreValueConverter>()`), evitando la necesidad de mapear objetos anidados complejos (`OwnsOne`).

### Capa de Presentación (API)
Los controladores deben ser delgados (thin controllers). Su único trabajo es aceptar la petición, enviar el Command o Query a través de MediatR y retornar el resultado correspondiente (por ejemplo: `Ok`, `Created`, `NoContent`, `BadRequest`).

---

## 5. Cómo Crear una Nueva Feature (Paso a Paso)

Si necesitas agregar una nueva funcionalidad (por ejemplo: "Actualizar Usuario"):

1. **Crear la carpeta:** En `Application/Features/Usuarios/`, crea una subcarpeta llamada `UpdateUsuario`.
2. **Crear la Feature:** Agrega un archivo `UpdateUsuario.cs`.
3. **Definir el Command/Query:** Define el record `UpdateUsuarioCommand` con las propiedades requeridas para actualizar el usuario.
4. **Definir el Validador:** Crea una clase `UpdateUsuarioValidator` heredando de `AbstractValidator<UpdateUsuarioCommand>`.
5. **Definir el Handler:** Crea la clase `UpdateUsuarioCommandHandler` que implemente `IRequestHandler<UpdateUsuarioCommand, Result>`. Aquí inyectarás el `IApplicationDbContext` para interactuar con la base de datos, buscar la entidad de dominio, ejecutar los métodos de negocio de la entidad y guardar los cambios.
6. **Exponer el Endpoint:** En `Controllers/UsuariosController.cs`, agrega un método HTTP PUT que reciba el ID y el Command, envíe el Command a MediatR y devuelva la respuesta apropiada.

---

## 6. Soluciones Implementadas

### Entidades y Objetos de Valor
- **Usuario ([Usuario.cs](file:///C:/Users/JOEL%20BARRERA/Desktop/Tarea2%20Servidores/Api/Domain/Entities/Usuario.cs)):** Entidad que representa a los usuarios del sistema. Campos: `Id`, `Nombre`, `Apellido` y `Email`. Utiliza el objeto de valor de Vogen `Email`.
- **Email ([Email.cs](file:///C:/Users/JOEL%20BARRERA/Desktop/Tarea2%20Servidores/Api/Domain/ValueObjects/Email.cs)):** Objeto de valor generado por Vogen que encapsula la validación sintáctica y normalización de correos electrónicos.

### Semillero de Base de Datos (Seeds)
- **Generación automática ([ApplicationDbContextSeed.cs](file:///C:/Users/JOEL%20BARRERA/Desktop/Tarea2%20Servidores/Api/Infrastructure/Data/ApplicationDbContextSeed.cs)):** Implementa la inicialización de registros utilizando la librería **Bogus** con localización en español ("es"). Genera automáticamente 10 usuarios ficticios de forma segura contra colisiones de índices únicos (correos electrónicos) si la base de datos se encuentra vacía al arrancar la aplicación.
