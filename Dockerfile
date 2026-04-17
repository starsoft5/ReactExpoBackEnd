FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
  WORKDIR /src
  COPY ["Backend.API.csproj", "./"]
  RUN dotnet restore "Backend.API.csproj"
  COPY . .
  RUN dotnet publish "Backend.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

  FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
  WORKDIR /app
  COPY --from=build /app/publish .
  ENV ASPNETCORE_URLS=http://+:8080
  ENV ASPNETCORE_ENVIRONMENT=Production
  EXPOSE 8080
  ENTRYPOINT ["dotnet", "Backend.API.dll"]