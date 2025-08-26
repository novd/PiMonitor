import type { LiveSample } from '$lib/types';
import { LIVE_ENDPOINT } from '$lib/config';

type Handlers = {
    onData: (m: LiveSample) => void;
    onStatus?: (s: 'connecting' | 'open' | 'closed' | 'error' | 'fallback') => void;
};

export function startLiveStream({ onData, onStatus }: Handlers) {
    let es: EventSource | null = null;
    let stopped = false;
    let attempt = 0;

    const notify = (s: Parameters<NonNullable<typeof onStatus>>[0]) => {
        console.log('notify', s);
        onStatus?.(s);
    }

    const handle = (e: MessageEvent) => {
        try {
            const m = JSON.parse(e.data) as LiveSample;
            onData(m);
        } catch { }
    };

    const connect = () => {
        if (stopped) return;
        notify('connecting');

        es = new EventSource(LIVE_ENDPOINT);
        es.onopen = () => { attempt = 0; notify('open'); };

        es.onmessage = handle;

        es.addEventListener('sample', handle);

        es.onerror = async () => {
            notify('error');
            es?.close();

            attempt++;
            const backoff = Math.min(15000, 500 * Math.pow(2, attempt));
            await new Promise(r => setTimeout(r, backoff));

            if (!stopped) connect();
        };
    };

    connect();

    return {
        stop() { stopped = true; es?.close(); notify('closed'); }
    };
}
