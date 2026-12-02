FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/EvChargingPlanner.Api/EvChargingPlanner.Api.csproj", "src/EvChargingPlanner.Api/"]
RUN dotnet restore "./src/EvChargingPlanner.Api/EvChargingPlanner.Api.csproj"
COPY . .
WORKDIR "/src/src/EvChargingPlanner.Api"
RUN dotnet build "./EvChargingPlanner.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EvChargingPlanner.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EvChargingPlanner.Api.dll"]
