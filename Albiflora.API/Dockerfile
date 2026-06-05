FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Копируем файл проекта из подпапки Albiflora.API
COPY ["Albiflora.API/Albiflora.API.csproj", "Albiflora.API/"]
RUN dotnet restore "./Albiflora.API/Albiflora.API.csproj"

# Копируем все остальные файлы и собираем проект
COPY . .
WORKDIR "/src/Albiflora.API"
RUN dotnet build "./Albiflora.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Albiflora.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Albiflora.API.dll"]