import { browser } from '$app/env';
import { get, writable } from 'svelte/store';
import type { User } from './types';
import { errorNotification } from './notification';

export const BASE_URL: string = 'http://localhost:5173/proxy?endpoint=';
export let user = writable<User | null>(null);

export let theme = writable<string>('light');

let interval: number = -1;

readThemeFromLocalStorage();
await readFromLocalStorage();

function readThemeFromLocalStorage() {
	if (!browser) return;

	let val = localStorage.getItem('theme');

	if (val) theme.set(val);
	else localStorage.setItem('theme', 'light');
}

async function isValidSession(role: string = '') {
	const ping = await fetch(
		BASE_URL + 'auth/ping' + (role != '' ? '/' + role : ''),
		{
			method: 'GET',
		},
	);

	return { valid: ping.status == 200, message: await ping.text() };
}

function killSession(reason: string = '') {
	user.set(null);

	if (!browser) return;

	localStorage.setItem('userSession', JSON.stringify(null));

	if (reason == '') {
		errorNotification('Your session has expired', 'Please log in');
	} else {
		errorNotification(`You don't have permission to access this page!`);
	}

	if (interval && interval != -1) clearInterval(interval);
}

export async function validateSessionAndKill(role: string = '') {
	const res = await isValidSession(role);

	if (!res.valid) {
		killSession(res.message);
		return false;
	}

	return true;
}

async function readFromLocalStorage() {
	if (!browser) return;

	const storedUserSession = localStorage.getItem('userSession');
	if (!storedUserSession || storedUserSession == 'null') return;

	const userSession: User = JSON.parse(storedUserSession);
	user.set(userSession);

	const pingResult = await isValidSession();

	if (!pingResult.valid) {
		killSession(pingResult.message);
	} else {
		if (!browser) return;

		const res = await isValidSession();

		interval = setInterval(async () => {
			if (!res.valid) killSession(res.message);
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

theme.subscribe(() => {
	if (!browser) return;
	localStorage.setItem('theme', get(theme));
});

export async function logOut() {
	console.log('Hello!');
	user.set(null);
	killSession();
}
