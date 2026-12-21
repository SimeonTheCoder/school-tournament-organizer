import { writable } from 'svelte/store';

type Prompt = {
	title: string | null;
	accept: string | null;
	decline: string | null;
	acceptMethod: () => void;
	declineMethod: () => void;
};

export let prompt = writable<Prompt | null>(null);

export function requestPrompt(
	title: string = 'Are you sure?',
	accept: string = 'Confirm',
	decline: string = 'Cancel',
	acceptMethod: () => void,
	declineMethod: () => void,
) {
	prompt.set({
		title: title,
		accept: accept,
		decline: decline,
		acceptMethod: acceptMethod,
		declineMethod: declineMethod,
	});
}

export function killPrompt() {
	prompt.set(null);
}
