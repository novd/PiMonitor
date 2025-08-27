<script lang="ts">
	import Card from '$components/Card.svelte';
	import StatCard from '$components/StatCard.svelte';
	import UPlot from '$components/UPlot.svelte';
	import type uPlot from 'uplot';
	import { startLiveStream } from './liveClient';
	import type { LiveSample } from '$lib/types';
	import { onMount, onDestroy } from 'svelte';

	let cpu = 0,
		ram = 0,
		temperature = 0,
		disk = 0;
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
		cpu = Math.round(m.cpuTotal);
		ram = Math.round(m.ramUsedPercent);
		temperature = Math.round(m.cpuTempCelsius || 0);

		xs.push(toSec(m.timestamp));
		ysCpu.push(cpu);
		if (xs.length > maxPoints) {
			xs.shift();
			ysCpu.shift();
		}
		chartCpu?.setData([xs, ysCpu]);
	}

	onMount(() => {
		ctrl = startLiveStream({
			onData: apply,
			onStatus: (s) => (status = s)
		});
	});

	onDestroy(() => ctrl?.stop());
</script>

<div class="grid gap-4 md:grid-cols-5">
	<StatCard label="CPU" value={`${cpu}%`} icon="/icons/cpu.svg" />
	<StatCard label="RAM" value={`${ram}%`} icon="/icons/ram-memory.svg" />
	<StatCard label="Temp" value={`${temperature}°C`} icon="/icons/temperature.svg" />
	<StatCard label="Disk" value={`${disk}%`} icon="/icons/disk.svg" />
	<StatCard label="Uptime" value={uptime} sub={`status: ${status}`} icon="/icons/time.svg" />
</div>

<div class="mt-6">
	<Card>
		<h2 class="mb-3 text-sm text-zinc-400">CPU usage (live)</h2>
		<UPlot bind:this={chartCpu} opts={cpuOpts} data={cpuData} />
	</Card>
</div>
