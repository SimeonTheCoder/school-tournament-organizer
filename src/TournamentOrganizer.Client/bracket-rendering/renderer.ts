import { xy, lerp } from './math-utils.js';

let ratio = 2.5;

let baseHeight = 0.05;
let baseWidth = baseHeight * ratio;

export let fontSize = 30;

function calculateCharSize() {
	return fontSize / 3000;
}

let charSize = calculateCharSize();

export function setFontSize(newFontSize: number) {
	fontSize = newFontSize;
	charSize = calculateCharSize();
}

export let zoom: number = 1;
export let pan: number[] = [0, 0];

export let paddingMultiplier: number = 2;

export function setPaddingMultiplier(newMultiplier: number) {
	paddingMultiplier = newMultiplier;
}

export function setPan(newPanX: number, newPanY: number) {
	pan[0] = newPanX;
	pan[1] = newPanY;
}

export function setZoom(newZoom: number) {
	zoom = newZoom;
}

export let width: number;
export let height: number;

const canvas = document.querySelector('canvas')!;

width = canvas.getBoundingClientRect().width;
height = canvas.getBoundingClientRect().height;

canvas.width = width;
canvas.height = height;

const ctx = canvas.getContext('2d')!;

function drawRect(from: number[], to: number[], radius: number | number[]) {
	const convertedFrom = xy(from[0], from[1]);
	const convertedTo = xy(to[0], to[1]);

	ctx.roundRect(
		convertedFrom[0],
		convertedFrom[1],
		convertedTo[0] - convertedFrom[0],
		convertedTo[1] - convertedFrom[1],
		typeof radius == 'number'
			? radius * zoom
			: (radius as number[]).map((r) => r * zoom),
	);
}

class Block {
	id: number;
	competitors: string[];
	scores: number[];
	winner?: number;
	parents: number[];
	children: number[];
	round: number = -1;
	pos?: number[];

	constructor(
		id: number,
		competitors: string[],
		scores: number[],
		children: number[],
		parents: number[],
		round?: number,
		winner?: number,
		pos?: number[],
	) {
		this.id = id;
		this.competitors = competitors;
		this.scores = scores;
		this.winner = winner;
		this.children = children;
		this.parents = parents;
		this.round = round ? round : -1;
		this.pos = pos;
	}
}

function highlightPlayer(from: number[], to: number[], winner: number) {
	const midpointY: number = lerp(from[1], to[1], 0.5);

	ctx.beginPath();

	switch (winner) {
		case 0:
			drawRect([from[0], from[1]], [to[0], midpointY], [10, 10, 0, 0]);
			break;

		case 1:
			drawRect([from[0], midpointY], [to[0], to[1]], [0, 0, 10, 10]);
			break;
	}

	ctx.fillStyle = 'lightgray';
	ctx.fill();
	ctx.fillStyle = 'white';
}

function blockWidth(): number {
	return baseWidth + 2 * charSize * paddingMultiplier + 2 * charSize;
}

function blockHeight(): number {
	return baseHeight + 2 * charSize * paddingMultiplier;
}

function drawBlock(block: Block) {
	if (!block.pos) return;

	const from = block.pos;
	const to = [block.pos[0] + blockWidth(), block.pos[1] + blockHeight()];

	const h = to[1] - from[1];

	if (block.winner == 0 || block.winner == 1)
		highlightPlayer(from, to, block.winner);

	ctx.beginPath();
	drawRect(from, to, 10);
	ctx.stroke();

	const size = fontSize * zoom;

	const textStart1 = xy(
		from[0] + charSize * paddingMultiplier,
		from[1] + (h * 1) / 4 + charSize / 2,
	);
	const textStart2 = xy(
		from[0] + charSize * paddingMultiplier,
		from[1] + (h * 3) / 4 + charSize / 2,
	);

	const scoreStart1 = xy(
		lerp(from[0], to[0], 0.9) - charSize * paddingMultiplier,
		from[1] + (h * 1) / 4 + charSize / 2,
	);
	const scoreStart2 = xy(
		lerp(from[0], to[0], 0.9) - charSize * paddingMultiplier,
		from[1] + (h * 3) / 4 + charSize / 2,
	);

	if (block.winner == 0) {
		ctx.font = `bold ${size}px Arial`;
		ctx.fillStyle = 'black';
	} else {
		ctx.font = `${size}px Arial`;
		ctx.fillStyle = 'gray';
	}

	ctx.fillText(block.competitors[0], textStart1[0], textStart1[1]);
	ctx.fillText(block.scores[0].toString(), scoreStart1[0], scoreStart1[1]);

	if (block.winner == 1) {
		ctx.font = `bold ${size}px Arial`;
		ctx.fillStyle = 'black';
	} else {
		ctx.font = `${size}px Arial`;
		ctx.fillStyle = 'gray';
	}

	ctx.fillText(block.competitors[1], textStart2[0], textStart2[1]);
	ctx.fillText(block.scores[1].toString(), scoreStart2[0], scoreStart2[1]);

	const lineStart = xy(from[0], lerp(from[1], to[1], 0.5));
	const lineEnd = xy(to[0], lerp(from[1], to[1], 0.5));

	ctx.beginPath();
	ctx.moveTo(lineStart[0], lineStart[1]);
	ctx.lineTo(lineEnd[0], lineEnd[1]);
	ctx.stroke();
}

function drawLine(from: number[], to: number[]) {
	const fromCoords = xy(from[0], from[1]);
	const toCoords = xy(to[0], to[1]);

	const midpoint = lerp(fromCoords[0], toCoords[0], 0.5);

	ctx.beginPath();

	ctx.moveTo(fromCoords[0], fromCoords[1]);
	ctx.lineTo(midpoint, fromCoords[1]);
	ctx.lineTo(midpoint, toCoords[1]);
	ctx.lineTo(toCoords[0], toCoords[1]);

	ctx.stroke();
}

function drawLineBetweenBlocks(blockA: number[], blockB: number[]) {
	const start = [
		blockA[0] + blockWidth() + charSize,
		blockA[1] + blockHeight() / 2,
	];
	const end = [blockB[0] - charSize, blockB[1] + blockHeight() / 2];

	drawLine(start, end);
}

const data = [
	{
		id: 0,
		competitors: ['Djokovich', 'Alcaraz'],
		scores: [7, 6],
		winner: 0,
		children: [2],
		parents: [],
	},
	{
		id: 1,
		competitors: ['Medvedev', 'Dimitrov'],
		scores: [5, 7],
		winner: 1,
		children: [2],
		parents: [],
	},
	{
		id: 2,
		competitors: ['Djokovich', 'Dimitrov'],
		scores: [6, 4],
		winner: 0,
		children: [],
		parents: [0, 1],
	},
];

function parseData(data: object[]): Block[] {
	const arrUnsafe: Block[] = JSON.parse(JSON.stringify(data)); //UNSAFE AF
	const arr: Block[] = [];

	for (let entry of arrUnsafe) {
		arr.push(
			new Block(
				entry.id,
				entry.competitors,
				entry.scores,
				entry.children,
				entry.parents,
				entry.round,
				entry.winner,
			),
		);
	}

	const islands: Block[] = [];
	const queue: Block[] = [];

	for (let block of arr) {
		let ref = block;
		queue.push(ref);

		let iterations = 0;

		while (queue.length > 0 && iterations < 100) {
			iterations++;
			const curr = queue.splice(0, 1)[0];

			if (islands.filter((i) => i.id == curr.id).length > 0) continue;

			if (curr.parents.length == 0) {
				islands.push(curr);
				continue;
			}

			for (let i = 0; i < curr.parents.length; i++)
				queue.push(...arr.filter((b) => b.id == curr.parents[i]));
		}
	}

	console.log(islands);
	queue.splice(0, queue.length);

	queue.push(...islands);

	let depth = 0;
	while (queue.length > 0) {
		const newPool: Block[] = [];

		while (queue.length > 0) {
			const curr = queue.splice(0, 1)[0];

			if (curr.round == -1) curr.round = depth;

			for (let i = 0; i < curr.children.length; i++)
				newPool.push(...arr.filter((b) => b.id == curr.children[i]));
		}

		queue.push(...newPool);
		depth++;
	}

	console.log(arr);
	console.log(depth);

	for (let i = 0; i < depth; i++) {
		const currDepthElements: Block[] = arr.filter((b) => b.round == i);

		const xPos = ((1 / depth) * (2 * i + 1)) / 2 - blockWidth() / 2;

		for (let j = 0; j < currDepthElements.length; j++) {
			const yPos =
				((height / width / currDepthElements.length) * (2 * j + 1)) /
					2 -
				blockHeight() / 2;

			currDepthElements[j].pos = [xPos, yPos];
		}
	}

	return arr;
}

const blocks: Block[] = parseData(data);

export function render() {
	requestAnimationFrame(render);

	ctx.clearRect(0, 0, width, height);

	for (let block of blocks) {
		drawBlock(block);

		for (let child of block.children) {
			drawLineBetweenBlocks(
				block.pos!,
				blocks.filter((b) => b.id == child)[0].pos!,
			);
		}
	}
}
