# build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY . .

RUN dotnet restore
RUN dotnet publish -c Release -o /out

# runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /out .
COPY --from=build /app/Plugins /app/Plugins

ENTRYPOINT ["dotnet", "DarkKitchen.WebAPI.dll"]