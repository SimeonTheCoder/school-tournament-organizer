import { xy, coords, lerp } from './math-utils.js';

export let zoom: number = 1;
export let pan: number[] = [0, 0];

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
	competitors: string[];
	scores: number[];
	winner?: number;

	constructor(competitors: string[], scores: number[], winner?: number) {
		this.competitors = competitors;
		this.scores = scores;
		this.winner = winner;
	}
}

function highlightPlayer(from: number[], to: number[], winner: number) {
	const midpointY: number = lerp(from[1], to[1], 0.5);

	ctx.beginPath();

	switch (winner) {
		case 0:
			drawRect(
				xy(from[0], from[1]),
				xy(to[0], midpointY),
				[10, 10, 0, 0],
			);
			break;

		case 1:
			drawRect(xy(from[0], midpointY), xy(to[0], to[1]), [0, 0, 10, 10]);
			break;
	}

	ctx.fillStyle = 'lightgray';
	ctx.fill();
	ctx.fillStyle = 'white';
}

function drawBlock(pos: number[], block: Block) {
	const from = pos;
	const to = [0.125 + pos[0], 0.05 + pos[1]];

	const h = to[1] - from[1];

	if (block.winner == 0 || block.winner == 1)
		highlightPlayer(from, to, block.winner);

	ctx.beginPath();
	drawRect(from, to, 10);
	ctx.stroke();

	const size = 30 * zoom;

	const textStart1 = xy(from[0] + 0.01, from[1] + (h * 1) / 4 + 0.01 / 2);
	const textStart2 = xy(from[0] + 0.01, from[1] + (h * 3) / 4 + 0.01 / 2);

	const scoreStart1 = xy(to[0] - 0.02, from[1] + (h * 1) / 4 + 0.01 / 2);
	const scoreStart2 = xy(to[0] - 0.02, from[1] + (h * 3) / 4 + 0.01 / 2);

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
	const start = [0.125 + blockA[0] + 0.01, 0.025 + blockA[1]];
	const end = [blockB[0] - 0.01, 0.025 + blockB[1]];

	drawLine(start, end);
}

export function render() {
	requestAnimationFrame(render);

	ctx.clearRect(0, 0, width, height);

	const round00 = new Block(['Djokovich', 'Alcaraz'], [7, 6], 0);
	const round01 = new Block(['Djokovich', 'Alcaraz'], [7, 6], 0);

	const round1 = new Block(['Djokovich', 'Dimitrov'], [6, 4], 0);

	drawBlock([0, 0], round00);
	drawBlock([0, 0.15], round01);

	drawBlock([0.3, 0.075], round1);

	drawLineBetweenBlocks([0, 0], [0.3, 0.075]);
	drawLineBetweenBlocks([0, 0.15], [0.3, 0.075]);
}
