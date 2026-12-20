import type { Snippet } from 'svelte';
import { writable } from 'svelte/store';

type OverlayType = {
	children: Snippet | null;
};

export let overlay = writable<OverlayType>({
	children: null,
});

export function killOverlay() {
	overlay.set({ children: null });
}
