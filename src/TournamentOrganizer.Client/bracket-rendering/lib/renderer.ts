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
