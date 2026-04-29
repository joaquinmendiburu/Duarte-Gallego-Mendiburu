# DarkKitchen – Cheat Sheet

> **TIP**  
> Comandos para ejecutar en Bash

## Setup inicial (una sola vez)

```bash
dotnet restore
dotnet build
```


## Levantar todo (API + DB) con docker

``` bash
docker compose up --build
```

## Levantar todo en fondo

``` bash
docker compose up -d --build
```

## Bajar todo

``` bash
docker compose down
```

## Bajar todo + borrar DB

``` bash
docker compose down -v
```

## Ver logs

``` bash
docker logs darkkitchen-webapi
docker logs darkkitchen-sqlserver
```


## Comandos Migraciones - Estar parado en Backend

### Crear migracion (cambiar {nombremigracion} por el nombre)
``` bash
dotnet ef migrations add {nombremigracion} --project src/DarkKitchen.Infrastructure --startup-project src/DarkKitchen.WebAPI
```

### Actualizar DB
``` bash
dotnet ef database update --project src/DarkKitchen.Infrastructure --startup-project src/DarkKitchen.WebAPI
```


> **NOTE**  
> Enlaces de acceso
> API -> http://localhost:5000/api/v1/recurso
> Swagger -> http://localhost:5000/swagger  


> **IMPORTANT**  
> Conexion a base datos
> Host: localhost
> Port: 1433
> User: sa
> Password: TuPasswordFuerte123!
> Database: DarkKitchenDb (opcional)

> **CAUTION**  
> Agregar connection string en appsettings.Development.json dentro de WebAPI