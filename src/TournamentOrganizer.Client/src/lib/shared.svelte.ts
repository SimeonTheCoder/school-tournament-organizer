import { browser } from '$app/env';
import { get, writable } from 'svelte/store';

export type User = {
	id: string;
	username: string;
	firstName: string;
	lastName: string;
	nickname: string | undefined;
	class: string | undefined;
	grade: number | undefined;
	createdOn: Date;
	active: boolean;
	email: string;
	roles: string[];
};

export type Sport = {
	id: string;
	name: string;
	scoringType: string;
};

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
