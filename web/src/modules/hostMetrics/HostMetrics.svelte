<script lang="ts">
	import Card from '$components/Card.svelte';
	import StatCard from '$components/StatCard.svelte';
	import UPlot from '$components/UPlot.svelte';
	import type uPlot from 'uplot';
	import { startLiveStream, fetchStaticMetrics } from '$lib/httpClients/metricsClient';
	import type { LiveSample, StaticMetrics } from '$lib/types';
	import { onMount, onDestroy } from 'svelte';

	let cpu = 0,
		ram = 0,
		temperature = 0;
	let diskUsed = 0,
		diskTotal = 0;
	let uptime = '-';
	let status: 'connecting' | 'open' | 'closed' | 'error' | 'fallback' = 'connecting';

	let chartCpu: UPlot;
	const xs: number[] = [];
	const ysCpu: number[] = [];
	const maxPoints = 180;

	const cpuOpts: uPlot.Options = {
		width: 900,
		height: 300,
		series: [
			{ label: 't' },
			{
				label: 'CPU %',
				stroke: '#ffd60a',
				width: 2.5,
				points: { show: true, size: 4, width: 0 },
				fill: () => 'rgba(255,214,10,0.08)'
			}
		],
		axes: [
			{
				stroke: '#888',
				grid: { stroke: '#2a2b30' },
				label: 'time',
				values: (u, vals) => vals.map((v) => new Date(v * 1000).toLocaleTimeString())
			},
			{
				stroke: '#888',
				grid: { stroke: '#2a2b30' },
				values: (u, vals) => vals.map((v) => v + '%')
			}
		],
		legend: { show: false }
	};

	let cpuData: uPlot.AlignedData = [xs, ysCpu];

	let ctrl: { stop(): void } | null = null;

	function toSec(t: unknown) {
		if (typeof t === 'number') return t;
		if (t instanceof Date) return Math.floor(t.getTime() / 1000);
		if (typeof t === 'string') {
			const ms = Date.parse(t);
			if (!Number.isNaN(ms)) return Math.floor(ms / 1000);
		}
		return Math.floor(Date.now() / 1000);
	}

	function apply(m: LiveSample) {
		cpu = Math.round(m.cpuTotal * 10) / 10;
		ram = Math.round(m.ramUsedPercent * 10) / 10;
		temperature = Math.round((m.cpuTempCelsius || 0) * 10) / 10;

		xs.push(toSec(m.timestamp));
		ysCpu.push(cpu);
		if (xs.length > maxPoints) {
			xs.shift();
			ysCpu.shift();
		}
		chartCpu?.setData([xs, ysCpu]);
	}

	function formatUptime(uptimeString: string): string {
		try {
			// Parse TimeSpan format "2.18:07:12.3022068" = 2 days, 18 hours, 7 minutes, 12 seconds
			const parts = uptimeString.split('.');
			const days = parseInt(parts[0]);
			const [hours, minutes] = parts[1].split(':').map(Number);
			
			if (days > 0) {
				return `${days}d ${hours}h ${minutes}m`;
			} else if (hours > 0) {
				return `${hours}h ${minutes}m`;
			} else {
				return `${minutes}m`;
			}
		} catch {
			return uptimeString;
		}
	}

	async function loadStaticMetrics() {
		const metrics = await fetchStaticMetrics();
		if (metrics) {
			diskUsed = Math.round(metrics.diskUsedGb * 10) / 10;
			diskTotal = Math.round(metrics.diskTotalGb * 10) / 10;
			uptime = formatUptime(metrics.uptime);
		}
	}

	onMount(() => {
		ctrl = startLiveStream({
			onData: apply,
			onStatus: (s) => (status = s)
		});
		
		loadStaticMetrics();
		// Refresh static metrics every 30 seconds
		const interval = setInterval(loadStaticMetrics, 30000);
		
		return () => clearInterval(interval);
	});

	onDestroy(() => ctrl?.stop());
</script>

<div class="grid gap-4 md:grid-cols-5">
	<StatCard label="CPU" value={`${cpu}%`} icon="/icons/cpu.svg" />
	<StatCard label="RAM" value={`${ram}%`} icon="/icons/ram-memory.svg" />
	<StatCard label="Temp" value={`${temperature}°C`} icon="/icons/temperature.svg" />
	<StatCard label="Disk" value={`${Math.floor((diskUsed/diskTotal) * 100)}%`} sub={`${diskUsed}/${diskTotal} GB`} icon="/icons/disk.svg" />
	<StatCard label="Uptime" value={uptime} sub={`status: ${status}`} icon="/icons/time.svg" />
</div>

<div class="mt-6">
	<Card>
		<h2 class="mb-3 text-sm text-zinc-400">CPU usage (live)</h2>
		<UPlot bind:this={chartCpu} opts={cpuOpts} data={cpuData} />
	</Card>
</div>
