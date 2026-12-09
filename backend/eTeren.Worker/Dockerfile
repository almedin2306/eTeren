FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble AS build
WORKDIR /src
COPY global.json ./
COPY backend/eTeren.Model/eTeren.Model.csproj eTeren.Model/
COPY backend/eTeren.Database/eTeren.Database.csproj eTeren.Database/
COPY backend/eTeren.Worker/eTeren.Worker.csproj eTeren.Worker/
RUN dotnet restore eTeren.Worker/eTeren.Worker.csproj
COPY backend/ .
RUN dotnet publish eTeren.Worker/eTeren.Worker.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0.16-noble AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "eTeren.Worker.dll"]
