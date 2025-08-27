import adapter from '@sveltejs/adapter-static';
import { vitePreprocess } from '@sveltejs/vite-plugin-svelte';

/** @type {import('@sveltejs/kit').Config} */
const config = {
	// Consult https://svelte.dev/docs/kit/integrations
	// for more information about preprocessors
	preprocess: vitePreprocess(),
	kit: {
    adapter: adapter({
      fallback: 'index.html', 
      strict: false
    }),
    prerender: { entries: [] },
    alias: {
      $lib: 'src/lib',
      $components: 'src/components',
      $modules: 'src/modules',
      $layouts: 'src/layouts'
    }
  }
};

export default config;
