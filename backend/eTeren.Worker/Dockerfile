FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble AS build
WORKDIR /src
COPY global.json ./
COPY backend/eTeren.Model/eTeren.Model.csproj eTeren.Model/
COPY backend/eTeren.Database/eTeren.Database.csproj eTeren.Database/
COPY backend/eTeren.Services/eTeren.Services.csproj eTeren.Services/
COPY backend/eTeren.Worker/eTeren.Worker.csproj eTeren.Worker/
# Only the Linux native libraries (TensorFlow) are needed in the container.
RUN dotnet restore eTeren.Worker/eTeren.Worker.csproj -r linux-x64
COPY backend/ .
RUN dotnet publish eTeren.Worker/eTeren.Worker.csproj -c Release -r linux-x64 --self-contained false -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0.16-noble AS final
ARG FILE_STORAGE_PATH
WORKDIR /app
COPY --from=build /app/publish .
COPY models/ models/
# The shared named volume is mounted here; a new volume takes this folder's owner, so the app user can write.
RUN mkdir -p "$FILE_STORAGE_PATH" && chown "$APP_UID" "$FILE_STORAGE_PATH"
USER $APP_UID
ENTRYPOINT ["dotnet", "eTeren.Worker.dll"]
