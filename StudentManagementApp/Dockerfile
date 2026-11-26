# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["StudentManagementApp.csproj","./"]

RUN dotnet restore "StudentManagementApp.csproj"

COPY . .

RUN dotnet publish "StudentManagementApp.csproj" -c Release -o /app/publish /P:UseAppHost=false

# Final or Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8081

ENV ASPNETCORE_URLS=http://+:8081

ENTRYPOINT ["dotnet", "StudentManagementApp.dll"]
