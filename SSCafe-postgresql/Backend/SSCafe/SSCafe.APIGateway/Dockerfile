
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy gateway project
COPY ["Backend/SSCafe/SSCafe.APIGateway/SSCafe.APIGateway.csproj", "Backend/SSCafe/SSCafe.APIGateway/"]

# Restore dependencies
RUN dotnet restore "Backend/SSCafe/SSCafe.APIGateway/SSCafe.APIGateway.csproj"

# Copy source code
COPY . .

# Publish application
WORKDIR /src/Backend/SSCafe/SSCafe.APIGateway

RUN dotnet publish "SSCafe.APIGateway.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "SSCafe.APIGateway.dll"]
