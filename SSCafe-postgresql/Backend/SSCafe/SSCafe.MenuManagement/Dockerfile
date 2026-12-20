
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

# Restore MenuManagement
RUN dotnet restore "SSCafe-postgresql/Backend/SSCafe/SSCafe.MenuManagement/SSCafe.MenuManagement.csproj"

# Publish MenuManagement
RUN dotnet publish "SSCafe-postgresql/Backend/SSCafe/SSCafe.MenuManagement/SSCafe.MenuManagement.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "SSCafe.MenuManagement.dll"]
