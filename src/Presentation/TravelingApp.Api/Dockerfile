FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "Directory.Packages.props", "./"]
COPY ["src/Presentation/TravelingApp.Api/TravelingApp.Api.csproj", "src/Presentation/TravelingApp.Api/"]
COPY ["src/Application/TravelingApp.Application/TravelingApp.Application.csproj", "src/Application/TravelingApp.Application/"]
COPY ["src/Domain/TravelingApp.Domain/TravelingApp.Domain.csproj", "src/Domain/TravelingApp.Domain/"]
COPY ["src/Infrastructure/TravelingApp.Infrastructure/TravelingApp.Infrastructure.csproj", "src/Infrastructure/TravelingApp.Infrastructure/"]
RUN dotnet restore "./src/Presentation/TravelingApp.Api/TravelingApp.Api.csproj"
COPY . .
WORKDIR "/src/src/Presentation/TravelingApp.Api"
RUN dotnet build "./TravelingApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TravelingApp.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TravelingApp.Api.dll"]
