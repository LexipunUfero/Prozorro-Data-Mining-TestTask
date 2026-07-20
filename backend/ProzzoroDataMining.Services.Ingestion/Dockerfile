FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ProzzoroDataMining.Services.Ingestion/ProzzoroDataMining.Services.Ingestion.csproj", "ProzzoroDataMining.Services.Ingestion/"]
RUN dotnet restore "ProzzoroDataMining.Services.Ingestion/ProzzoroDataMining.Services.Ingestion.csproj"
COPY . .
WORKDIR "/src/ProzzoroDataMining.Services.Ingestion"
RUN dotnet build "./ProzzoroDataMining.Services.Ingestion.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProzzoroDataMining.Services.Ingestion.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProzzoroDataMining.Services.Ingestion.dll"]
