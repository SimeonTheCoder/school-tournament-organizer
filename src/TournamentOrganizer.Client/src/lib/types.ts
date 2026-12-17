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

export type RegisterDTO = {
	email: string;
	firstName: string;
	lastName: string;
	nickname: string | null;
	password: string;
	repeatPassword: string;
	roles: string[];
	grade: number | null;
	class: string | null;
};
