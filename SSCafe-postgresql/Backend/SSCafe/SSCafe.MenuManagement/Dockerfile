
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy all backend projects
COPY . .

# Restore UserManagement
RUN dotnet restore "SSCafe.MenuManagement/SSCafe.MenuManagement.csproj"

# Publish UserManagement
RUN dotnet publish "SSCafe.MenuManagement.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "SSCafe.MenuManagement.dll"]
