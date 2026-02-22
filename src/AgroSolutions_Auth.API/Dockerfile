FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/AgroSolutions_Auth.API/AgroSolutions_Auth.API.csproj", "src/AgroSolutions_Auth.API/"]
COPY ["src/AgroSolutions_Auth.Application/AgroSolutions_Auth.Application.csproj", "src/AgroSolutions_Auth.Application/"]
COPY ["src/AgroSolutions_Auth.Domain/AgroSolutions_Auth.Domain.csproj", "src/AgroSolutions_Auth.Domain/"]
COPY ["src/AgroSolutions_Auth.Infrastructure/AgroSolutions_Auth.Infrastructure.csproj", "src/AgroSolutions_Auth.Infrastructure/"]
RUN dotnet restore "src/AgroSolutions_Auth.API/AgroSolutions_Auth.API.csproj"
COPY src/ .
WORKDIR "/src/AgroSolutions_Auth.API"
RUN dotnet build "./AgroSolutions_Auth.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AgroSolutions_Auth.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AgroSolutions_Auth.API.dll"]
