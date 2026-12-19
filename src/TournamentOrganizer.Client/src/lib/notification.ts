import type { Snippet } from 'svelte';
import { writable } from 'svelte/store';

type Notification = {
	title: string | null;
	subtitle: string | null;
	color: string | null;
};

export let notification = writable<Notification>({
	title: null,
	subtitle: null,
	color: null,
});

export function requestNotification(
	title: string | null,
	subtitle: string | null = null,
	color: string | null = null,
) {
	notification.set({
		title: title,
		subtitle: subtitle,
		color: color,
	});
}
