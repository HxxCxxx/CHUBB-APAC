# Use official .NET 10 SDK image for build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy csproj and restore as distinct layers
COPY CHUBBbackend/CHUBBbackend.csproj ./CHUBBbackend/
RUN dotnet restore CHUBBbackend/CHUBBbackend.csproj

# copy everything else and build
COPY CHUBBbackend/ ./CHUBBbackend/
WORKDIR /src/CHUBBbackend
RUN dotnet publish -c Release -o /app/publish --no-restore

# runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# ASP.NET Core images listen on 8080 by default (.NET 8+); expose that port
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Copy published app
COPY --from=build /app/publish .

# Environment variable to enable swagger in container (on by default so you can
# browse /swagger right after `docker compose up`; set to false for prod)
ENV ENABLE_SWAGGER=true

# Start the app
ENTRYPOINT ["dotnet", "CHUBBbackend.dll"]
