FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble AS build
WORKDIR /src
COPY global.json ./
COPY backend/eTeren.Model/eTeren.Model.csproj eTeren.Model/
COPY backend/eTeren.Database/eTeren.Database.csproj eTeren.Database/
COPY backend/eTeren.Services/eTeren.Services.csproj eTeren.Services/
COPY backend/eTeren.API/eTeren.API.csproj eTeren.API/
RUN dotnet restore eTeren.API/eTeren.API.csproj
COPY backend/ .
RUN dotnet publish eTeren.API/eTeren.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16-noble AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "eTeren.API.dll"]
