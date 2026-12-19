import { browser } from '$app/env';
import { get, writable } from 'svelte/store';
import type { User } from './types';

export const BASE_URL: string = 'http://localhost:5173/proxy?endpoint=';
export let user = writable<User | null>(null);

let interval: number = -1;

await readFromLocalStorage();

async function isValidSession() {
	try {
		const ping = await fetch(BASE_URL + 'auth/ping', {
			method: 'POST',
		});

		return true;
	} catch (e) {
		return false;
	}
}

function killSession() {
	user.set(null);
	localStorage.setItem('userSession', JSON.stringify(null));

	if (!browser) return;
	if (interval && interval != -1) clearInterval(interval);
}

async function readFromLocalStorage() {
	if (!browser) return;

	const storedUserSession = localStorage.getItem('userSession');
	if (!storedUserSession) return;

	const userSession: User = JSON.parse(storedUserSession);
	user.set(userSession);

	if (!(await isValidSession())) {
		killSession();
	} else {
		if (!browser) return;

		interval = setInterval(async () => {
			if (!(await isValidSession())) killSession();
		}, 120_000);
	}
}

user.subscribe(() => {
	if (!browser) return;

	if (!get(user) && localStorage.getItem('userSession')) {
		localStorage.removeItem('userSession');
		return;
	}

	localStorage.setItem('userSession', JSON.stringify(get(user)));
});
