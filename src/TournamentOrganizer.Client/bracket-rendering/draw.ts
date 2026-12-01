import { Block } from './lib/block.js';
import { Theme, BlockTheme } from './lib/theme.js';
import { Renderer, parseData } from './lib/renderer.js';
import { lerp } from './lib/math-utils.js';

const canvas = document.querySelector('canvas')!;

const { width, height } = canvas.getBoundingClientRect();

canvas.width = width;
canvas.height = height;

const data: object[] = [];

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

console.log(competitors);

type RoundDTO = {
	id: number;
	competitors: string[];
	scores: number[];
	winner?: number;
	children: number[];
	parents: number[];
};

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

console.log(matches);

// const data = [
// 	{
// 		id: 0,
// 		competitors: ['Djokovich', 'Alcaraz'],
// 		scores: [7, 6],
// 		winner: 0,
// 		children: [2],
// 		parents: [],
// 	},
// 	{
// 		id: 1,
// 		competitors: ['Medvedev', 'Dimitrov'],
// 		scores: [5, 7],
// 		winner: 1,
// 		children: [2],
// 		parents: [],
// 	},
// 	{
// 		id: 2,
// 		competitors: ['Djokovich', 'Dimitrov'],
// 		scores: [6, 4],
// 		winner: 0,
// 		children: [],
// 		parents: [0, 1],
// 	},
// ];

const theme = new Theme();
const blockTheme = new BlockTheme();

const renderer = new Renderer(canvas);
renderer.theme = theme;
renderer.blockTheme = blockTheme;

const blocks = parseData(matches, renderer);

renderer.blocks = blocks;
renderer.render();

let isMousePressed = false;
let start = [0, 0];
let prevPan = [0, 0];

function setupPanAndZoom() {
	addEventListener('wheel', (e) => {
		const scale = e.deltaY;

		if (scale > 1) renderer.view.zoom *= 0.95;
		if (scale < 0) renderer.view.zoom *= 1.05;
	});

	addEventListener('mousedown', (e) => {
		isMousePressed = true;
		canvas.style.cursor = 'grab';

		start = renderer.view.coords(e.clientX, e.clientY);
	});
	addEventListener('mouseup', () => {
		isMousePressed = false;
		canvas.style.cursor = 'unset';

		prevPan[0] = renderer.view.pan[0];
		prevPan[1] = renderer.view.pan[1];
	});

	addEventListener('mousemove', (e) => {
		if (!isMousePressed) return;

		const currPos = renderer.view.coords(e.clientX, e.clientY);

		renderer.view.pan[0] = lerp(
			renderer.view.pan[0],
			currPos[0] - start[0] + prevPan[0],
			0.1,
		);

		renderer.view.pan[1] = lerp(
			renderer.view.pan[1],
			currPos[1] - start[1] + prevPan[1],
			0.1,
		);
	});
}

setupPanAndZoom();
