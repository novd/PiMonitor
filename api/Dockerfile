FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

ARG RID=linux-arm64 
# ARG RID=linux-x64  
COPY ./PiMonitor.Api.csproj ./
RUN dotnet restore ./PiMonitor.Api.csproj -r $RID

COPY . .
RUN dotnet publish ./PiMonitor.Api.csproj \
    -c Release -o /out -r $RID --no-self-contained /p:PublishTrimmed=false

FROM --platform=$TARGETPLATFORM mcr.microsoft.com/dotnet/aspnet:9.0-bookworm-slim AS runtime
WORKDIR /app
ENV TZ=Europe/Warsaw
RUN apt-get update && apt-get install -y --no-install-recommends tzdata ca-certificates wget && rm -rf /var/lib/apt/lists/*
COPY --from=build /out/ .
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=3s --start-period=20s CMD wget -qO- http://localhost:8080/api/health || exit 1
ENTRYPOINT ["./PiMonitor.Api"]
