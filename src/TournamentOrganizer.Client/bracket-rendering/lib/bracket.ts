import { Block } from './block.js';
import { Renderer } from './renderer.js';
import { BlockTheme } from './theme.js';

export type RoundDTO = {
	id: number;
	competitors: string[];
	scores: number[];
	winner?: number;
	children: number[];
	parents: number[];
};

export function findIslands(arr: Block[]): Block[] {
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

export function calculateDepth(arr: Block[], islands: Block[]): number {
	const queue: Block[] = [...islands];

	let depth = 0;
	while (queue.length > 0) {
		const newPool: Block[] = [];

		while (queue.length > 0) {
			const curr = queue.splice(0, 1)[0];

			curr.round = depth;

			for (let i = 0; i < curr.children.length; i++)
				newPool.push(...arr.filter((b) => b.id == curr.children[i]));
		}

		queue.push(...newPool);
		depth++;
	}

	for (let block of arr) {
		if (!block.children || block.children.length == 0) continue;

		let d = 999;

		for (let ch of block.children) {
			d = Math.min(d, arr.filter((b) => b.id == ch)[0].round);
		}

		block.round = d - 1;
	}

	return depth;
}

export function calculatePositions(
	arr: Block[],
	maxDepth: number,
	width: number,
	height: number,
	theme: BlockTheme,
) {
	for (let i = 0; i < maxDepth; i++) {
		const currDepthElements: Block[] = arr.filter((b) => b.round == i);

		const xPos =
			((3 / maxDepth) * (2 * i + 1)) / 2 - Block.getWidth(theme) / 2 - 1;

		for (let j = 0; j < currDepthElements.length; j++) {
			const yPos =
				(((3 * height) / width / currDepthElements.length) *
					(2 * j + 1)) /
					2 -
				Block.getHeight(theme) / 2 -
				0.5;

			currDepthElements[j].pos = [xPos, yPos];
		}
	}

	for (let i = 0; i < arr.length; i++) {
		if (!arr[i].children || arr[i].children.length == 0) continue;

		const child: Block = arr.find((b) => b.id == arr[i].children[0])!;
		if (child.parents.length == 1) arr[i].pos![1] = child.pos![1];
	}
}

function arrangeBlocks(arr: Block[]): Block[] {
	const finalist = arr.filter((b) => b.children.length == 0)[0];

	const queue: Block[] = [];

	queue.push(finalist);

	const arrCopy: Block[] = [];

	let depth = finalist.round;

	while (queue.length > 0) {
		const currArr: Block[] = [...queue];
		queue.splice(0, queue.length);

		for (let curr of currArr) {
			curr.round = depth;
			arrCopy.push(curr);
			queue.push(...curr.parents.map((p) => arr.find((b) => b.id == p)!));
		}

		depth--;
	}

	return arrCopy;
}

export function parseTree(data: object[], renderer: Renderer): Block[] {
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
	const rearranged = arrangeBlocks(arr);

	calculatePositions(
		rearranged,
		maxDepth,
		renderer.view.width,
		renderer.view.height,
		renderer.blockTheme,
	);

	return rearranged;
}
