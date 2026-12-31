FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore Bootstrapper/API/API.csproj

RUN dotnet publish Bootstrapper/API/API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish /app

ENV ASPNETCORE_HTTP_PORTS=5171

EXPOSE 5171

ENTRYPOINT ["dotnet", "API.dll"]