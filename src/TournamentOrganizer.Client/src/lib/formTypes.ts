export type Field = {
	name: string;
	label: string;
	type: string;
};

export function email(name: string = 'email', label: string = 'Email'): Field {
	return {
		name: name,
		label: label,
		type: 'email',
	};
}

export function text(name: string = 'text', label: string = 'Text'): Field {
	return {
		name: name,
		label: label,
		type: 'text',
	};
}

export function password(
	name: string = 'password',
	label: string = 'Password',
): Field {
	return {
		name: name,
		label: label,
		type: 'password',
	};
}

export function checkbox(
	name: string = 'checkbox',
	label: string = 'Checkbox',
): Field {
	return {
		name: name,
		label: label,
		type: 'checkbox',
	};
}

export type Select = {
	name: string;
	label: string;
	options: string[];
};
