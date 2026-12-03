FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MiniCfp.Api/MiniCfp.Api.csproj MiniCfp.Api/
RUN dotnet restore MiniCfp.Api/MiniCfp.Api.csproj
COPY MiniCfp.Api/ MiniCfp.Api/
RUN dotnet publish MiniCfp.Api/MiniCfp.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MiniCfp.Api.dll"]
