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


> **NOTE**  
> Enlaces de acceso
> API -> http://localhost:5000/recurso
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