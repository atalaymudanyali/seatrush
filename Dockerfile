# Stage 1: the workshop, with the whole SDK, builds the API.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Project files first: packages are downloaded again only when one of these changes.
COPY global.json Directory.Build.props ./
COPY src/Seatrush.Domain/*.csproj src/Seatrush.Domain/
COPY src/Seatrush.Application/*.csproj src/Seatrush.Application/
COPY src/Seatrush.Infrastructure/*.csproj src/Seatrush.Infrastructure/
COPY src/Seatrush.Api/*.csproj src/Seatrush.Api/
RUN dotnet restore src/Seatrush.Api

COPY src/ src/
RUN dotnet publish src/Seatrush.Api --no-restore -c Release -o /app

# Stage 2: what ships, with only the runtime and the finished API.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Not root, so a break-in gets as little as possible.
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Seatrush.Api.dll"]
