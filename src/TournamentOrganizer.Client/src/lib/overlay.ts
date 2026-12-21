import type { Snippet } from 'svelte';
import { writable, get } from 'svelte/store';

export type OverlayStore = {
	overlays: Map<number, OverlayType>;
};

export type OverlayType = {
	children: Snippet | null;
};

export let overlays = writable<OverlayStore>({
	overlays: new Map(),
});

export function killOverlay(layer: number) {
	get(overlays).overlays.set(layer, { children: null });
	overlays.set(get(overlays));
}

export function registerOverlay(newOverlay: OverlayType, layer: number) {
	get(overlays).overlays.set(layer, newOverlay);
	overlays.set(get(overlays));
}
