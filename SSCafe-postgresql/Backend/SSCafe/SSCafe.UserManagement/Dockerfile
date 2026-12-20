
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy all backend projects
COPY . .

# Debug: display project files inside Docker
RUN pwd && ls -la /src && find /src -type f -name "*.csproj" -print

# Restore UserManagement
RUN dotnet restore "SSCafe.UserManagement/SSCafe.UserManagement.csproj"

# Publish UserManagement
RUN dotnet publish "SSCafe.UserManagement/SSCafe.UserManagement.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "SSCafe.UserManagement.dll"]
