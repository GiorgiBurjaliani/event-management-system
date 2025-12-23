# 1 Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore
COPY EventManagement.csproj ./
RUN dotnet restore

# Copy everything else

COPY . .
RUN dotnet publish -c Release -o /app/publish

# 2 Runtime Stage

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

EXPOSE 5000

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "EventManagement.dll"]