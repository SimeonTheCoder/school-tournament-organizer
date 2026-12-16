import type { RequestHandler } from './$types';

const BASE_URL = 'http://localhost:5000';

export const GET: RequestHandler = async ({ request, url }) => {
	const endpoint = url.searchParams.get('endpoint');

	const cookie: string | null = request.headers.get('Cookie');

	const headers = new Headers();
	headers.append('Content-Type', 'application/json');

	if (cookie) headers.append('Cookie', cookie);

	return await fetch(`${BASE_URL}/api/${endpoint}`, {
		headers: headers,
		credentials: 'include',
	});
};

export const POST: RequestHandler = async ({ url, request }) => {
	const endpoint = url.searchParams.get('endpoint');
	const body = await request.json();

	return await fetch(`${BASE_URL}/api/${endpoint}`, {
		headers: {
			'Content-Type': 'application/json',
			credentials: 'include',
		},
		method: 'POST',
		body: JSON.stringify(body),
		credentials: 'include',
	});
};
