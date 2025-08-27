<script lang="ts">
	import '../app.css';
	export const ssr = false;     
	export const prerender = false; 
</script>

<div class="min-h-dvh relative">
	<div class="fixed top-4 left-1/2 -translate-x-1/2 z-50 sm:left-4 sm:translate-x-0">
		<img
			src="/logo.png"
			alt="Pi Monitor"
			class="select-none pointer-events-none w-16 h-16 sm:w-16 sm:h-16 md:w-20 md:h-20 lg:w-24 lg:h-24 logo-glow" />
	</div>

	<main class="mx-auto max-w-screen-2xl px-6 py-6 pt-24 sm:pl-24 sm:pt-6 md:pl-28 lg:pl-32 space-y-6">
		<slot />
	</main>
</div>
