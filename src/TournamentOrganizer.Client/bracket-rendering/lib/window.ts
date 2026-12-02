import { parseTree, RoundDTO } from './bracket.js';
import { lerp } from './math-utils.js';
import { Renderer } from './renderer.js';
import { BlockTheme, Theme } from './theme.js';

export class BracketWindow {
	private renderer: Renderer;
	private canvas: HTMLElement;

	public theme: Theme;
	public blockTheme: BlockTheme;

	constructor(canvas: HTMLCanvasElement) {
		this.canvas = canvas;

		const { width, height } = canvas.getBoundingClientRect();

		canvas.width = width;
		canvas.height = height;

		this.renderer = new Renderer(canvas);

		this.theme = new Theme();
		this.blockTheme = new BlockTheme();

		this.renderer.theme = this.theme;
		this.renderer.blockTheme = this.blockTheme;

		this.setupPanAndZoom();
	}

	setData(data: RoundDTO[]) {
		this.renderer.blocks = parseTree(data, this.renderer);
	}

	render() {
		this.renderer.render();
	}

	private isMousePressed: boolean = false;
	private panStart: number[] = [0, 0];
	private prevPan: number[] = [0, 0];

	private setupPanAndZoom = () => {
		this.canvas.addEventListener('wheel', (e) => {
			const scale = e.deltaY;

			if (scale > 1) this.renderer.view.zoom *= 0.95;
			if (scale < 0) this.renderer.view.zoom *= 1.05;
		});

		this.canvas.addEventListener('mousedown', (e) => {
			this.isMousePressed = true;
			this.canvas.style.cursor = 'grab';

			this.panStart = this.renderer.view.coords(e.clientX, e.clientY);
		});

		this.canvas.addEventListener('mouseup', () => {
			this.isMousePressed = false;
			this.canvas.style.cursor = 'unset';

			this.prevPan[0] = this.renderer.view.pan[0];
			this.prevPan[1] = this.renderer.view.pan[1];
		});

		this.canvas.addEventListener('mousemove', (e) => {
			if (!this.isMousePressed) return;

			const currPos = this.renderer.view.coords(e.clientX, e.clientY);

			this.renderer.view.pan[0] = lerp(
				this.renderer.view.pan[0],
				currPos[0] - this.panStart[0] + this.prevPan[0],
				0.1,
			);

			this.renderer.view.pan[1] = lerp(
				this.renderer.view.pan[1],
				currPos[1] - this.panStart[1] + this.prevPan[1],
				0.1,
			);
		});
	};
}
