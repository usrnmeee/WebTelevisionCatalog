
# Этап сборки
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY ["WebCatalog.csproj", "./"]

RUN dotnet restore "WebCatalog.csproj"

COPY . .

RUN dotnet publish "WebCatalog.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Этап запуска
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "WebCatalog.dll"]
