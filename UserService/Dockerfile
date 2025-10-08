# ===== BUILD STAGE =====
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ./Core ./Core
COPY ./UserService ./UserService

WORKDIR /src/UserService
RUN dotnet restore UserService.csproj

RUN dotnet publish -c Release -o /app

# ===== RUNTIME STAGE =====
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "UserService.dll"]
