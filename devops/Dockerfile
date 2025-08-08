# Etapa 1 - Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY *.sln .
COPY src/BoilerPlate.Web/*.csproj ./src/BoilerPlate.Web/
RUN dotnet restore src/BoilerPlate.Web/BoilerPlate.Web.csproj

COPY . .
RUN dotnet publish src/BoilerPlate.Web/BoilerPlate.Web.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /out ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BoilerPlate.Web.dll"]
