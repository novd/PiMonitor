<script lang="ts">
  export let label: string;
  export let value: string | number;
  export let sub: string | undefined = undefined;
  export let icon: string | undefined = undefined;
</script>

<div class="relative rounded-xl2 bg-[color:var(--color-surface-2)]/40 backdrop-blur-md border border-white/10 shadow-lg">
  <div class="relative p-5">
    {#if icon}
      <div class="absolute top-3 right-3 w-6 h-6">
        <img src={icon} alt="" class="w-full h-full" />
      </div>
    {/if}
    <div class="text-[11px] uppercase tracking-wide text-zinc-400">{label}</div>
    <div class="mt-1 text-4xl font-extrabold leading-none text-[color:var(--color-accent)]">
      {value}
    </div>
    {#if sub}<div class="mt-1 text-[11px] text-zinc-500">{sub}</div>{/if}
  </div>
</div>
