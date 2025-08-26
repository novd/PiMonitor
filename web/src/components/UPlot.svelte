<script lang="ts">
  import { onMount, onDestroy } from 'svelte';
  import uPlot from 'uplot';
  import 'uplot/dist/uPlot.min.css';

  type UOpts = Omit<uPlot.Options, 'width'> & Partial<Pick<uPlot.Options,'width'>>;
  export let opts: UOpts;
  export let data: uPlot.AlignedData;

  let host: HTMLDivElement;
  let plot: uPlot | null = null;
  let ro: ResizeObserver | null = null;

  function sizeToHost() {
    if (!plot || !host) return;
    const w = Math.max(320, host.clientWidth);
    const h = opts.height ?? 260;
    plot.setSize({ width: w, height: h });
  }

  onMount(() => {
    const w = Math.max(320, host.clientWidth || 900);
    const initData: uPlot.AlignedData = data[0].length ? data : [[Date.now()/1000],[0]];
    plot = new uPlot({ ...opts, width: w }, initData, host);
    ro = new ResizeObserver(sizeToHost);
    ro.observe(host);
  });

  onDestroy(() => { ro?.disconnect(); plot?.destroy(); });

  export function setData(d: uPlot.AlignedData) { plot?.setData(d); }
</script>

<div bind:this={host} class="w-full h-[300px]" />
