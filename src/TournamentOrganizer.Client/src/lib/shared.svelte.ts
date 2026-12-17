import { browser } from '$app/env';
import { get, writable } from 'svelte/store';
import type { User } from './types';

export const BASE_URL: string = 'http://localhost:5173/proxy?endpoint=';
export let user = writable<User | null>(null);

readFromLocalStorage();

function readFromLocalStorage() {
	if (!browser) return;

	const storedUserSession = localStorage.getItem('userSession');
	if (!storedUserSession) return;

	const userSession: User = JSON.parse(storedUserSession);
	user.set(userSession);
}

user.subscribe(() => {
	if (!browser) return;

	if (!get(user) && localStorage.getItem('userSession')) {
		localStorage.removeItem('userSession');
		return;
	}

	localStorage.setItem('userSession', JSON.stringify(get(user)));
});
