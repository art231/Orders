# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY Orders.sln ./
COPY Orders.API/*.csproj ./Orders.API/
COPY Orders.Application/*.csproj ./Orders.Application/
COPY Orders.Domain/*.csproj ./Orders.Domain/
COPY Orders.Infrastructure/*.csproj ./Orders.Infrastructure/
COPY Orders.MessageBroker/*.csproj ./Orders.MessageBroker/
COPY Orders.Tests/*.csproj ./Orders.Tests/

# Restore dependencies
RUN dotnet restore

# Copy everything else
COPY . .

# Build and publish
WORKDIR /src/Orders.API
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

# Install OpenTelemetry dependencies
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Orders.API.dll"]
