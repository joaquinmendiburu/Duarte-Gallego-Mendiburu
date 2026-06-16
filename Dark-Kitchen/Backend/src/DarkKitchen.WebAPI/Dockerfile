# build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY . .

# Evita arrastrar bin/obj generados en Windows
RUN find . -type d \( -name bin -o -name obj \) -prune -exec rm -rf '{}' +

RUN dotnet restore src/DarkKitchen.WebAPI/DarkKitchen.WebAPI.csproj

# Necesario porque el publish está incluyendo/build-eando los sample plugins
RUN dotnet restore samples/DarkKitchen.SampleImporter/DarkKitchen.SampleImporter.csproj
RUN dotnet restore samples/DarkKitchen.NoImporterPlugin/DarkKitchen.NoImporterPlugin.csproj

RUN dotnet publish src/DarkKitchen.WebAPI/DarkKitchen.WebAPI.csproj \
    -c Release \
    --no-restore \
    -o /out


# runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /out .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DarkKitchen.WebAPI.dll"]