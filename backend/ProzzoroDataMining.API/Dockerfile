FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ProzzoroDataMining.API/ProzzoroDataMining.API.csproj", "ProzzoroDataMining.API/"]
COPY ["ProzzoroDataMining.Data/ProzzoroDataMining.Data.csproj", "ProzzoroDataMining.Data/"]
COPY ["ProzzoroDataMining.Domain/ProzzoroDataMining.Domain.csproj", "ProzzoroDataMining.Domain/"]
RUN dotnet restore "ProzzoroDataMining.API/ProzzoroDataMining.API.csproj"
COPY . .
WORKDIR "/src/ProzzoroDataMining.API"
RUN dotnet build "./ProzzoroDataMining.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProzzoroDataMining.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProzzoroDataMining.API.dll"]
