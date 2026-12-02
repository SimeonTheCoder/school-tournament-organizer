import { RoundDTO } from './bracket.js';

export function generateMockData(): RoundDTO[] {
	const firstNames = [
		'Alice',
		'Bob',
		'Charlie',
		'Daniel',
		'Elizabeth',
		'George',
		'Michael',
		'Jason',
		'Zach',
		'Simon',
	];

	const lastNames = [
		'Smith',
		'Johnson',
		'Elias',
		'Vercetti',
		'Karlson',
		'Yankovic',
		'Jones',
		'Phelps',
		'Baker',
		'Page',
		'Vance',
		'Pine',
	];

	const competitors: string[] = [];

	for (let i = 0; i < 20; i++) {
		const currName =
			firstNames[Math.floor(Math.random() * firstNames.length)] +
			' ' +
			lastNames[Math.floor(Math.random() * lastNames.length)];

		competitors.push(currName + ' ' + i);
	}

	const matches: RoundDTO[] = [];

	for (let i = 0; i < 100 && competitors.length > 1; i++) {
		const competitorA =
			competitors[Math.floor(Math.random() * competitors.length)];

		let competitorB =
			competitors[Math.floor(Math.random() * competitors.length)];

		while (competitorB == competitorA)
			competitorB =
				competitors[Math.floor(Math.random() * competitors.length)];

		const scoreA = Math.floor(Math.random() * 10);
		const scoreB = Math.floor(Math.random() * 10);

		const winner: number = scoreA > scoreB ? 0 : 1;

		const parents: number[] = [];

		parents.push(
			...matches
				.filter((m) => m.competitors.includes(competitorA))
				.slice(-1)
				.map((m) => m.id),
		);

		parents.push(
			...matches
				.filter((m) => m.competitors.includes(competitorB))
				.slice(-1)
				.map((m) => m.id),
		);

		matches.push({
			id: i,
			competitors: [competitorA, competitorB],
			scores: [scoreA, scoreB],
			winner: winner,
			parents: parents,
			children: [],
		});

		competitors.splice(
			competitors.indexOf(winner == 0 ? competitorB : competitorA),
			1,
		);
	}

	for (let i = 0; i < matches.length; i++) {
		matches[i].children.push(
			...matches
				.filter((m) => m.parents.includes(matches[i].id))
				.map((m) => m.id),
		);
	}

	return matches;
}
