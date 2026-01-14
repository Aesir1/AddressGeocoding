FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AddressGeocoding/AddressGeocoding.csproj", "AddressGeocoding/"]
RUN dotnet restore "AddressGeocoding/AddressGeocoding.csproj"
COPY . .
WORKDIR "/src/AddressGeocoding"
RUN dotnet build "./AddressGeocoding.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AddressGeocoding.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AddressGeocoding.dll"]
