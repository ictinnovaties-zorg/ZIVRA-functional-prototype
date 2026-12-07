# ============================
# Stage 1: Build
# ============================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only the main project file (relative to Dockerfile location)
COPY ZivraPlatformAPI.csproj .

# Restore dependencies
RUN dotnet restore "ZivraPlatformAPI.csproj"

# Copy the entire project (from the repo root)
COPY . .

# Publish the app
RUN dotnet publish "ZivraPlatformAPI.csproj" -c Release -o /app


# ============================
# Stage 2: Runtime
# ============================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://0.0.0.0:8080

ENTRYPOINT ["dotnet", "ZivraPlatformAPI.dll"]
