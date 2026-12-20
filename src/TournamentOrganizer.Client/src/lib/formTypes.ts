export interface EditMode {
	editModeEnabled: boolean;
}

export type Field = EditMode & {
	name: string;
	label: string;
	type: 'email' | 'text' | 'password' | 'number' | 'date' | 'checkbox';
};

export function email(
	name: string = 'email',
	label: string = 'Email',
	value: string | null = null,
	editModeEnabled: boolean = true,
): Field {
	return {
		name: name,
		label: label,
		type: 'email',
		editModeEnabled: editModeEnabled,
	};
}

export function text(
	name: string = 'text',
	label: string = 'Text',
	value: string | null = null,
	editModeEnabled: boolean = true,
): Field {
	return {
		name: name,
		label: label,
		type: 'text',
		editModeEnabled: editModeEnabled,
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
		editModeEnabled: false,
	};
}

export function date(
	name: string = 'date',
	label: string = 'Date',
	value: string | null = null,
	editModeEnabled: boolean = true,
): Field {
	return {
		name: name,
		label: label,
		type: 'date',
		editModeEnabled: editModeEnabled,
	};
}

export function number(
	name: string = 'number',
	label: string = 'Number',
	value: string | null = null,
	editModeEnabled: boolean = true,
): Field {
	return {
		name: name,
		label: label,
		type: 'number',
		editModeEnabled: editModeEnabled,
	};
}

export function checkbox(
	name: string = 'checkbox',
	label: string = 'Checkbox',
	value: string | null = 'false',
	editModeEnabled: boolean = true,
): Field {
	return {
		name: name,
		label: label,
		type: 'checkbox',
		editModeEnabled: editModeEnabled,
	};
}

export type Select = EditMode & {
	name: string;
	label: string;
	options: string[];
};
