FROM mcr.microsoft.com/dotnet/core/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/core/sdk:3.1 AS build
WORKDIR /src
COPY ["RouletteAPI.API/RouletteAPI.API.csproj", "RouletteAPI.API/"]
COPY ["RouletteAPI.Application/RouletteAPI.Application.csproj", "RouletteAPI.Application/"]
COPY ["RouletteAPI.Domain/RouletteAPI.Domain.csproj", "RouletteAPI.Domain/"]
COPY ["RouletteAPI.Infrastructure/RouletteAPI.Infrastructure.csproj", "RouletteAPI.Infrastructure/"]
RUN dotnet restore "RouletteAPI.API/RouletteAPI.API.csproj"
COPY . .
WORKDIR "/src/RouletteAPI.API"
RUN dotnet build "RouletteAPI.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "RouletteAPI.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RouletteAPI.API.dll"]