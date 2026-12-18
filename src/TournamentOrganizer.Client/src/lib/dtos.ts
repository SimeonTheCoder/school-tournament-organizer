export type SportDTO = {
	name: string;
	scoringType: string;
};

export type SportResponseDTO = {
	id: string;
	name: string;
	scoringType: string;
	addedOn: Date;
};

export type TournamentCreateDTO = {
	title: string;
	sportId: string;
	tournamentFormat: string;
	start: Date | null;
	end: Date | null;
	capacity: number | null;
	public: boolean;
};

export type TournamentDTO = {
	id: string;
	title: string;
	sportId: string | null;
	tournamentFormat: string | null;
	start: Date | null;
	end: Date | null;
	capacity: number | null;
	public: boolean;
	active: boolean;
	createdByUserId: string;
	followableId: string;
};

export type LoginDTO = {
	email: string;
	password: string;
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

export type TeamDTO = {
	name: string;
};

export type TeamResponseDTO = {
	id: string;
	name: string;
	createdOn: Date;
	createdByUserId: string;
	followableId: string | null;
	active: boolean;
};
