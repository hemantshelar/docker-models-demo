# Build and publish the HTTP API (DockerModelsDemo.Api).
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/DockerModelsDemo.Core/DockerModelsDemo.Core.csproj DockerModelsDemo.Core/
COPY src/DockerModelsDemo.Api/DockerModelsDemo.Api.csproj DockerModelsDemo.Api/

RUN dotnet restore DockerModelsDemo.Api/DockerModelsDemo.Api.csproj

COPY src/DockerModelsDemo.Core/ DockerModelsDemo.Core/
COPY src/DockerModelsDemo.Api/ DockerModelsDemo.Api/

WORKDIR /src/DockerModelsDemo.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DockerModelsDemo.Api.dll"]
