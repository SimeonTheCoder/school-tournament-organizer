import { Block } from './lib/block.js';
import { Theme, BlockTheme } from './lib/theme.js';
import { Renderer, parseData } from './lib/renderer.js';
import { lerp } from './lib/math-utils.js';

const canvas = document.querySelector('canvas')!;

const { width, height } = canvas.getBoundingClientRect();

canvas.width = width;
canvas.height = height;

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

const theme = new Theme();
const blockTheme = new BlockTheme();

const renderer = new Renderer(canvas);
renderer.theme = theme;
renderer.blockTheme = blockTheme;

const blocks = parseData(data, renderer);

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
