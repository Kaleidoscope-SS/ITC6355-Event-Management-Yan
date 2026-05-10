# syntax=docker/dockerfile:1

# ---------- build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY EventManagement.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

# ---------- runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

ENV ASPNETCORE_ENVIRONMENT=Production
# Honor X-Forwarded-Proto from Render's TLS proxy so UseHttpsRedirection()
# sees requests as HTTPS and does not redirect-loop.
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

# Render injects $PORT at runtime; bind Kestrel to it.
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} exec dotnet EventManagement.dll"]
