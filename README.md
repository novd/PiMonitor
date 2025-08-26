<div align="center">
  <img src="web/static/logo.png" alt="PiMonitor Logo" width="100" height="100">
  <h1>PiMonitor</h1>
</div>

Real-time system monitoring dashboard for Raspberry Pi. Displays CPU usage, memory consumption, disk space, and temperature metrics.

## Tech Stack

- **Frontend**: Svelte 5 + SvelteKit + TailwindCSS + uPlot
- **Backend**: .NET 9 + ARM64 optimized
- **Infrastructure**: Docker + nginx reverse proxy

## Run

```bash
cd infra
docker-compose up -d
```