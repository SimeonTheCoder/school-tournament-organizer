import { xy, lerp } from './math-utils.js';
import { Block } from './block.js';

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

export function drawRect(
	from: number[],
	to: number[],
	radius: number | number[],
) {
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

export function beginPath() {
	ctx.beginPath();
}

export function fill(fillStyle?: string) {
	ctx.closePath();
	if (fillStyle) ctx.fillStyle = fillStyle;
	ctx.fill();
}

export function fillStyle(fillStyle: string) {
	ctx.fillStyle = fillStyle;
}

export function stroke(strokeStyle?: string) {
	ctx.closePath();
	if (strokeStyle) ctx.strokeStyle = strokeStyle;
	ctx.stroke();
}

export function setFont(font: string, size: number, bold?: boolean) {
	ctx.font = `${bold ? 'bold ' : ''}${size * zoom}px ${font}`;
}

export function text(content: string, pos: number[]) {
	const [x, y] = xy(pos[0], pos[1]);
	ctx.fillText(content, x, y);
}

export function drawLine(from: number[], to: number[], step?: boolean) {
	const fromCoords = xy(from[0], from[1]);
	const toCoords = xy(to[0], to[1]);

	if (!step) {
		ctx.beginPath();
		ctx.moveTo(fromCoords[0], fromCoords[1]);
		ctx.lineTo(toCoords[0], toCoords[1]);
		ctx.stroke();

		return;
	}

	const midpoint = lerp(fromCoords[0], toCoords[0], 0.5);

	ctx.beginPath();

	ctx.moveTo(fromCoords[0], fromCoords[1]);
	ctx.lineTo(midpoint, fromCoords[1]);
	ctx.lineTo(midpoint, toCoords[1]);
	ctx.lineTo(toCoords[0], toCoords[1]);

	ctx.stroke();
}

function findIslands(arr: Block[]): Block[] {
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

	return islands;
}

function calculateDepth(arr: Block[], islands: Block[]): number {
	const queue: Block[] = [...islands];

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

	return depth;
}

function calculatePositions(arr: Block[], maxDepth: number) {
	for (let i = 0; i < maxDepth; i++) {
		const currDepthElements: Block[] = arr.filter((b) => b.round == i);

		const xPos = ((1 / maxDepth) * (2 * i + 1)) / 2 - Block.getWidth() / 2;

		for (let j = 0; j < currDepthElements.length; j++) {
			const yPos =
				((height / width / currDepthElements.length) * (2 * j + 1)) /
					2 -
				Block.getHeight() / 2;

			currDepthElements[j].pos = [xPos, yPos];
		}
	}
}

function parseData(data: object[]): Block[] {
	const arrUnsafe: Block[] = JSON.parse(JSON.stringify(data)); //UNSAFE AF
	const arr: Block[] = arrUnsafe.map(
		(b) =>
			new Block(
				b.id,
				b.competitors,
				b.scores,
				b.children,
				b.parents,
				b.round,
				b.winner,
			),
	);

	const islands = findIslands(arr);

	const maxDepth = calculateDepth(arr, islands);
	calculatePositions(arr, maxDepth);

	return arr;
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

const blocks: Block[] = parseData(data);

export function render() {
	requestAnimationFrame(render);

	ctx.clearRect(0, 0, width, height);

	for (let block of blocks) {
		block.draw();

		for (let child of block.children)
			block.lineTo(blocks.filter((b) => b.id == child)[0].pos!);
	}
}
