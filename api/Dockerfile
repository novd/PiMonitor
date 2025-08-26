FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ./PiMonitor.Api.csproj ./
RUN dotnet restore ./PiMonitor.Api.csproj

COPY . .

RUN dotnet publish ./PiMonitor.Api.csproj \
    -c Release -o /out \
    -r linux-arm64 --self-contained true \
    /p:PublishSingleFile=true


FROM mcr.microsoft.com/dotnet/runtime-deps:9.0-bookworm-slim

ENV TZ=Europe/Warsaw
RUN apt-get update && apt-get install -y --no-install-recommends tzdata ca-certificates wget && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /out/ .

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=3s --start-period=20s \
  CMD wget -qO- http://localhost:8080/api/health || exit 1

ENTRYPOINT ["./PiMonitor.Api"]
