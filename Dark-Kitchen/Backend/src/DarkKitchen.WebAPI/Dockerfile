# build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY . .

# Defensa extra por si algún bin/obj se coló igual en el contexto
RUN find . -type d \( -name bin -o -name obj \) -prune -exec rm -rf '{}' +

RUN dotnet restore src/DarkKitchen.WebAPI/DarkKitchen.WebAPI.csproj

# Estos samples se están tocando durante el publish, así que los restauramos dentro de Linux
RUN dotnet restore samples/DarkKitchen.SampleImporter/DarkKitchen.SampleImporter.csproj
RUN dotnet restore samples/DarkKitchen.NoImporterPlugin/DarkKitchen.NoImporterPlugin.csproj

RUN dotnet publish src/DarkKitchen.WebAPI/DarkKitchen.WebAPI.csproj \
    -c Release \
    --no-restore \
    -o /out


# ef migrations bundle
FROM build AS migrations

RUN dotnet tool install --global dotnet-ef --version 8.*
ENV PATH="$PATH:/root/.dotnet/tools"

RUN dotnet restore src/DarkKitchen.WebAPI/DarkKitchen.WebAPI.csproj \
    --runtime linux-x64

RUN dotnet restore src/DarkKitchen.Infrastructure/DarkKitchen.Infrastructure.csproj \
    --runtime linux-x64

RUN dotnet ef migrations bundle \
    --project src/DarkKitchen.Infrastructure/DarkKitchen.Infrastructure.csproj \
    --startup-project src/DarkKitchen.WebAPI/DarkKitchen.WebAPI.csproj \
    --runtime linux-x64 \
    --self-contained \
    -o /out/efbundle


# runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /out .
COPY --from=migrations /out/efbundle ./efbundle

COPY src/DarkKitchen.WebAPI/entrypoint.sh ./entrypoint.sh

RUN chmod +x ./entrypoint.sh ./efbundle

ENTRYPOINT ["./entrypoint.sh"]