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

export type TournamentDTO = {
	title: string;
	sportId: string;
	tournamentFormat: string;
	start: Date | null;
	end: Date | null;
	capacity: number | null;
	public: boolean;
};

export type LoginDTO = {
	email: string;
	password: string;
};
