import { lerp } from './math-utils.js';
import { Block } from './block.js';
import { BlockTheme, Theme } from './theme.js';

export class Viewport {
	zoom: number = 0.33;
	pan: number[] = [0, 0];

	width: number;
	height: number;

	constructor(width: number, height: number) {
		this.width = width;
		this.height = height;
	}

	xy = (cx: number, cy: number): number[] => {
		const x = this.width * (0.5 + (cx - 0.5 + this.pan[0]) * this.zoom);
		const y = this.width * (0.25 + (cy - 0.25 + this.pan[1]) * this.zoom);

		return [x, y];
	};

	coords = (x: number, y: number): number[] => {
		const coordX = (x / this.width - 0.5) / this.zoom + 0.5 - this.pan[0];
		const coordY = (y / this.width - 0.25) / this.zoom + 0.25 - this.pan[1];

		return [coordX, coordY];
	};
}

export class Renderer {
	view: Viewport;
	ctx: CanvasRenderingContext2D;

	theme: Theme = null!;
	blockTheme: BlockTheme = null!;

	blocks: Block[] = [];

	constructor(canvas: HTMLCanvasElement) {
		const width = canvas.getBoundingClientRect().width;
		const height = canvas.getBoundingClientRect().height;

		this.view = new Viewport(width, height);

		canvas.width = width;
		canvas.height = height;

		this.ctx = canvas.getContext('2d')!;
	}

	drawRect = (from: number[], to: number[], radius: number | number[]) => {
		const convertedFrom = this.view.xy(from[0], from[1]);
		const convertedTo = this.view.xy(to[0], to[1]);

		this.ctx.roundRect(
			convertedFrom[0],
			convertedFrom[1],
			convertedTo[0] - convertedFrom[0],
			convertedTo[1] - convertedFrom[1],
			typeof radius == 'number'
				? radius * this.view.zoom
				: (radius as number[]).map((r) => r * this.view.zoom),
		);
	};

	beginPath = () => {
		this.ctx.beginPath();
	};

	fill = (fillStyle?: string) => {
		this.ctx.closePath();
		if (fillStyle) this.ctx.fillStyle = fillStyle;
		this.ctx.fill();
	};

	fillStyle = (fillStyle: string) => {
		this.ctx.fillStyle = fillStyle;
	};

	stroke = (strokeStyle?: string) => {
		this.ctx.closePath();
		if (strokeStyle) this.ctx.strokeStyle = strokeStyle;
		this.ctx.stroke();
	};

	setFont = (font: string, size: number, bold?: boolean) => {
		this.ctx.font = `${bold ? 'bold ' : ''}${size * this.view.zoom}px ${font}`;
	};

	text = (content: string, pos: number[]) => {
		const [x, y] = this.view.xy(pos[0], pos[1]);
		this.ctx.fillText(content, x, y);
	};

	drawLine = (
		from: number[],
		to: number[],
		step?: boolean,
		stepPos?: number,
	) => {
		const fromCoords = this.view.xy(from[0], from[1]);
		const toCoords = this.view.xy(to[0], to[1]);

		if (!step) {
			this.ctx.beginPath();
			this.ctx.moveTo(fromCoords[0], fromCoords[1]);
			this.ctx.lineTo(toCoords[0], toCoords[1]);
			this.ctx.stroke();

			return;
		}

		const midpoint = lerp(
			fromCoords[0],
			toCoords[0],
			stepPos ? stepPos : 0.5,
		);

		this.ctx.beginPath();

		this.ctx.moveTo(fromCoords[0], fromCoords[1]);
		this.ctx.lineTo(midpoint, fromCoords[1]);
		this.ctx.lineTo(midpoint, toCoords[1]);
		this.ctx.lineTo(toCoords[0], toCoords[1]);

		this.ctx.stroke();
	};

	render = () => {
		requestAnimationFrame(this.render);

		// step(this.blocks);

		this.ctx.clearRect(0, 0, this.view.width, this.view.height);

		for (let block of this.blocks) {
			block.draw(this);

			for (let child of block.children)
				block.lineTo(this.blocks.filter((b) => b.id == child)[0], this);
		}
	};
}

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
	let minScore = 99_999;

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

export function parseData(data: object[], renderer: Renderer): Block[] {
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
