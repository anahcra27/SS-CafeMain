
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy repository files
COPY . .

# Restore UserManagement
RUN dotnet restore "SSCafe-postgresql/Backend/SSCafe/SSCafe.UserManagement/SSCafe.UserManagement.csproj"

# Publish UserManagement
RUN dotnet publish "SSCafe-postgresql/Backend/SSCafe/SSCafe.UserManagement/SSCafe.UserManagement.csproj" \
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
