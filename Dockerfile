# Build y publicación del monolito Omedicall.Api (.NET 10).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "src/Api/Omedicall.Api.csproj"
RUN dotnet publish "src/Api/Omedicall.Api.csproj" -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .
# El runtime escucha en 8080; en plataformas con $PORT, sobrescribir ASPNETCORE_URLS por variable de entorno.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Omedicall.Api.dll"]
