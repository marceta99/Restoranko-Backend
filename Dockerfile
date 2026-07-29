# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Restoranko.slnx Directory.Build.props .
COPY Restoranko/Restoranko.csproj Restoranko/
RUN dotnet restore Restoranko/Restoranko.csproj

COPY Restoranko/ Restoranko/
RUN dotnet publish Restoranko/Restoranko.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Railway injects PORT at runtime; default to 8080 for local `docker run`.
ENV PORT=8080
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "dotnet Restoranko.dll --urls http://+:${PORT}"]
