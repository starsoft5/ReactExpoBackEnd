FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Backend.API/Backend.API.csproj Backend.API/
COPY Backend.Application/Backend.Application.csproj Backend.Application/
COPY Backend.Domain/Backend.Domain.csproj Backend.Domain/
COPY Backend.Infrastructure/Backend.Infrastructure.csproj Backend.Infrastructure/
RUN dotnet restore Backend.API/Backend.API.csproj

COPY . .
RUN dotnet publish Backend.API/Backend.API.csproj -c Release -o /app /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet Backend.API.dll"]
