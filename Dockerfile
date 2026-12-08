
# Этап 1: сборка 
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["AdsBoard.csproj", "./"]
RUN dotnet restore "AdsBoard.csproj"

COPY . .
RUN dotnet publish "AdsBoard.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Этап 2: запуск 
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "AdsBoard.dll"]
