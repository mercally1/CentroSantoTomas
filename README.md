<details open>
  <summary><b>Estructura Inicial del Proyecto</b></summary>
 
 # Sistema Escolar de Santo Tomas

## Compilar el backend

Con el SDK de .NET 10 instalado, abre una terminal en la carpeta que contiene
`CentroSantoTomas.slnx` y ejecuta:

```bash
dotnet build CentroSantoTomas.slnx
```

Este comando compila los cuatro proyectos de la solución: Application, Domain,
Infrastructure y WebApi.

## Ejecutar la API

Desde la carpeta que contiene `CentroSantoTomas.slnx`, ejecuta:

```bash
dotnet run --project CentroSantoTomas.WebApi
```

Mantén la terminal abierta. Copia la dirección que aparece junto a
`Now listening on`, pégala en el navegador y añade `/weatherforecast` al final.

La respuesta esperada es una lista de cinco pronósticos de ejemplo en formato JSON.

Para detener la API, presiona `Ctrl + C` en la terminal.

## Estructura del proyecto

En la carpeta principal se encuentra `CentroSantoTomas.slnx`, la solución
que agrupa los cuatro proyectos del backend.

| Carpeta                           | Responsabilidad prevista                    |
| ----------------------------------| ------------------------------------------- |
| `CentroSantoTomas.Domain`         | Definir las entidades y reglas del colegio. |
| `CentroSantoTomas.Application`    | Coordinar tareas del sistema, como consultar el estado de cuenta de un alumno. |
| `CentroSantoTomas.Infrastructure` | Implementar el acceso a la base de datos. |
| `CentroSantoTomas.WebApi`         | Recibir solicitudes HTTP y devolver respuestas al cliente. |

## Sistema de carpetas 

```text
CentroSantoTomas/
├── CentroSantoTomas.Application/
│   └── Dtos.cs
│   └── Interfaces.cs
│       └── Repositories.cs
│       └── Services.cs
│   └── Services.cs
├── CentroSantoTomas.Domain/
│   └── Entities.cs
├── CentroSantoTomas.Infrastructure/
│   └── Data.cs
│   └── Migrations.cs
│   └── Repositories.cs
├── CentroSantoTomas.WebApi/
│   └── Program.cs
└── README.md
```

</details>

<details>
<summart><b>DEPENDECIA DE LOS PROYECTOS</b></summary>

```mermaid
flowchart LR
    WebApi -->|depende de| Infrastructure
    WebApi -->|depende de| Application
    Infrastructure -->|depende de| Application
    Application -->|depende de| Domain
```

</details>

<details>
<summary><b>Instalación de los paquetes nugets</b></summary>

## Proyecto de Application

Para el proyecto Application se instalaran los paquetes 

```bash
 Microsoft.Extensions.DependencyInjection
```

 ```bash
 AutoMapper
 ```

## Proyecto de Infrastructure

Para el proyecto Infrastructure se instalaran los paquetes 

```bash
 Microsoft.EntityFrameworkCore
```

 ```bash
 Microsoft.EntityFrameworkCore.Design
 ```

```bash
 Microsoft.EntityFrameworkCore.Tools
 ```

```bash
 Microsoft.EntityFrameworkCore.SqlServer  
 ```
 Este ultimo va a depender de la base de datos que desea utilizar,

 ## Proyecto de WebApi

Para el proyecto WebApi se instalaran los paquetes 

```bash
 Swashbuckle.AspNetCore.Swagger
```

 ```bash
 Swashbuckle.AspNetCore.SwaggerGen
 ```

```bash
 Swashbuckle.AspNetCore.SwaggerUI 
 ```

</details>

<details>
<summary><b>Construcción del DbContext</b></summary>

![Paquetes de Entity Framework Core para SQL Server](./images/image.png)

```bash
 namespace CentroSantoTomas.Infrastructure.Data
{
	public class SantoTomasDbContext : DbContext
	{
		public SantoTomasDbContext(DbContextOptions<SantoTomasDbContext> options)
			: base(options)
		{

		}
	}
}
 ```

 </details>

 <details>
<summary><b>Registrar Swagger y la inyeccion de Dependencias</b></summary>

```bash 
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddApplicationDependencies();

builder.Services.AddInfrastructureDependencies();

//Registrando Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
 ```

 </details>

<details>
<summary><b>Comprobacion del configuracion</b></summary>

 ![comprobacion](./images/image-1.png)
</details>

<details>
<summary><b>Entity y Dtos</b></summary>

## Class: Alumnos

```bash
 Alumnos.cs
 ```
 ## Dto: AlumnosDto
 ```bash
 AlumnosDto
 ```
 ## Dto: AlumnosCreateDto

 ```bash
 AlumnosCreateDto
 ```
 ## Dto: AlumnosUpdateDto
 ```bash
 AlumnosUpdteDto
 ```
</details>

<details><summary><b>Creacion de la Migraciones</b></summary>

![First Migration](./images/firstMigrations.png)

![migration](./images/dbc.png)
</details>

<details><summary><b>Construcción de los repositorios(Interfaz y Clase)</b></summary>

## IAlumnoRepository y AlumnoRepository

![Interface para AlumnoRepository](./images/IAlumnoRepository.png)

![Inplementacion de la interface](./images/AlumnoRepository.png)

</details>

<details><summary><b>Construcción de los servicios(Interfaz y Clase)</b></summary>

## IAlumnoService y AlumnoService

![Interface para AlumnoService](./images/IAlumnoService.png)

![Inplementacion de la interface](./images/AlumnoService.png)

</details>

<details><summary><b>Construcción de UnitOfWork</b></summary>

## IUnitOfWork y AlumnoUnitOfWork

![Interface para UnitOfWork](./images/IUnitOfWork.png)

![Inplementacion de la interface](./images/UnitOfWork.png)

</details>

<details><summary><b>Construcción del Profile</b></summary>

## AlumnoProfile

![Interface para AlumnoRepository](./images/mappinManual.png)

</details>

<details><summary><b>Inyeccion de Depencia </b></summary>

## Inyectando Repository

![Inyectando los Repositorios](./images/InDepReposi.png)

## Inyectando Services

![Inyectando los services](./images/IndeSer.png)

</details>

<details><summary><b>Construccion del Controller </b></summary>

## AlumnoControlador

![Controlador](./images/controlador.png)

</details>

<details><summary><b>Respuestas con postman </b></summary>

## Crear Alummnos

![Create Student](./images/PostAlumno.png)

## Consultar todos los alumnos

![Get all Students](./images/GetAlumno.png)

## Consultar uno de los alumnos

![Get by id](./images/GetbyId.png)

## Modificar uno de los alumnos 

![modify student](./images/Put.png)

## Eliminar uno de los alumnos

![delete student](./images/dae.png)

## Vista en la base de datos 

![Data base](./images/ViewDb.png)

</details>

<details><summary><b>Tabla de los Alumnos</b></summary>

## Tabla de Alummnos

# Sistema de control escolar

Aplicación web para que el personal administrativo de un centro escolar pueda consultar el listado de alumnos y abrir la ficha de cada estudiante. La ficha muestra el nombre, el apellido y el grado del alumno.

## Funcionalidades

- Consultar el listado de alumnos en una tabla.
- Abrir la ficha individual de un alumno desde el listado.
- Visualizar los datos de cada estudiante obtenidos desde una API REST.

## Arquitectura

El backend aplica **Clean Architecture** para separar las reglas de negocio del acceso a datos y de la API. La interfaz, construida con **Angular, TypeScript y Bootstrap**, realiza solicitudes HTTP a una **API REST en ASP.NET Core**.

La API consulta **SQL Server** mediante **Entity Framework Core**. Antes de responder, utiliza mapeo manual para convertir los datos del alumno en un **DTO** que contiene los campos que la interfaz necesita mostrar.

## Tecnologías

| Área | Tecnologías |
|---|---|
| Frontend | Angular, TypeScript y Bootstrap |
| Backend | C#, ASP.NET Core y API REST |
| Acceso a datos | Entity Framework Core |
| Base de datos | SQL Server |
| Diseño del backend | Clean Architecture y mapeo manual a DTOs |

![Table de los alumnos](./images/table-angular.png)

</details>

<details><summary><b>Formulario para ingresar nuevos Alumnos</b></summary>

## Formulario para crear nuevos  Alummnos

![Formulario crear nuevos alumnos](./images/formIngreso.png)

</details>