# PideYa - HU-04

Análisis y Diseño de Sistemas 1 — Tarea 3.
Autor: Asher Frederick Mash Pineda.

Proyecto ASP.NET Core MVC creado mediante `dotnet new mvc -n PideYa -f net10.0`. Los productos están almacenados en memoria mediante un servicio singleton; se reinician al detener la aplicación.

## Ejecutar
Requiere el SDK .NET 10. Desde la carpeta que contiene PideYa.csproj:

```sh
dotnet restore
dotnet run --no-launch-profile --urls http://localhost:5080
```

- http://localhost:5080/MenuAdmin/Index: lista todos los productos y permite activar/desactivar cualquiera.
- http://localhost:5080/Menu/Index: muestra únicamente productos activos.

La aplicación usa datos ficticios, no incluye inicio de sesión ni control de roles (fuera del alcance de la práctica) y se ejecuta localmente.

## Trazabilidad

| HU | Acción | Vista |
|---|---|---|
| HU-04 | GET MenuAdmin/Index | Views/MenuAdmin/Index.cshtml |
| HU-04 | POST MenuAdmin/CambiarEstado(id) | Redirección a MenuAdmin/Index |
| HU-04 | GET Menu/Index | Views/Menu/Index.cshtml |

El formulario POST incluye un token antifalsificación. Si el ID no existe, responde 404.

## Verificación realizada

- Compilación con SDK .NET 10.0.100: 0 errores y 0 advertencias.
- Listado de todos los productos iniciales: 4.
- Desactivación del café americano: POST retorna 302 y el menú pasa de 3 a 2 productos.
- Reactivación del café americano: vuelve al menú con 3 productos activos.
- ID inexistente: HTTP 404. POST sin token antifalsificación: HTTP 400.

## Publicación en GitHub

Crea un repositorio privado vacío y, desde la carpeta del proyecto, ejecuta:

```sh
git init
git add .
git commit -m "Implementar HU-04 en ASP.NET Core MVC"
git branch -M main
git remote add origin URL_DEL_REPOSITORIO
git push -u origin main
```

## Referencias técnicas

- Microsoft Learn: [Introducción a ASP.NET Core MVC](https://learn.microsoft.com/es-es/aspnet/core/tutorials/first-mvc-app/start-mvc?view=aspnetcore-10.0).
- Microsoft Learn: [Protección antifalsificación](https://learn.microsoft.com/es-es/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0).
