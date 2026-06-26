# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore dependencies as a separate layer for cache efficiency
COPY PSEAPrototype/PSEAPrototype.csproj PSEAPrototype/
RUN dotnet restore PSEAPrototype/PSEAPrototype.csproj

# Copy source and publish
COPY PSEAPrototype/ PSEAPrototype/
WORKDIR /src/PSEAPrototype
RUN dotnet publish PSEAPrototype.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Run as non-root user
RUN groupadd --system appgroup && useradd --system --gid appgroup --no-create-home appuser
USER appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

ENTRYPOINT ["dotnet", "PSEAPrototype.dll"]
