# Dockerfile parametrizado: construye y publica un servicio según el ARG PROJECT.
# Ej: docker build --build-arg PROJECT=Omedicall.Identity -t omedicall-identity .
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG PROJECT
WORKDIR /src
COPY . .
RUN dotnet restore "src/$PROJECT/$PROJECT.csproj"
RUN dotnet publish "src/$PROJECT/$PROJECT.csproj" -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
ARG PROJECT
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
ENV PROJECT_DLL=$PROJECT.dll
EXPOSE 8080
# Forma shell para expandir la variable con el nombre del DLL.
ENTRYPOINT dotnet ${PROJECT_DLL}
