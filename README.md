# ClubesDeportivos

Aplicación web para llevar el registro de clubes deportivos y sus miembros.

## Tecnologías

ASP.NET Core MVC con C# y .NET 9, Entity Framework Core con Pomelo, MariaDB de XAMPP, HTML, CSS y Bootstrap.

## Funcionalidades

- Registrar, listar, consultar, editar y eliminar clubes y miembros.
- Seleccionar el club de cada miembro y validar los campos obligatorios y el correo electrónico.
- Confirmar las eliminaciones y bloquear la eliminación de clubes que tengan miembros asociados.

## Cómo ejecutar el proyecto

1. Instala el SDK de .NET 9 si todavía no lo tienes e inicia MySQL en el panel de XAMPP.
2. Importa [database/clubes_deportivos.sql](database/clubes_deportivos.sql) desde phpMyAdmin. El archivo crea la base de datos `clubes_deportivos` y sus dos tablas.
3. Crea `appsettings.Local.json` en la carpeta del proyecto. Sustituye los valores de usuario y contraseña por los de tu instalación y ajusta el puerto si es necesario. El archivo queda excluido de Git.

   ```json
   {
     "ConnectionStrings": {
       "ClubesDeportivos": "Server=127.0.0.1;Port=3306;Database=clubes_deportivos;User ID=TU_USUARIO;Password=TU_CONTRASEÑA"
     }
   }
   ```

4. Ejecuta `dotnet run` desde la carpeta del proyecto y abre [http://localhost:5294](http://localhost:5294).
