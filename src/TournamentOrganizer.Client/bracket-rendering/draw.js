import { xy, coords, lerp } from './lib/math-utils.js';
import { render, pan, zoom, setPan, setZoom } from './lib/renderer.js';

const canvas = document.querySelector('canvas');

const { width, height } = canvas.getBoundingClientRect();

canvas.width = width;
canvas.height = height;

let isMousePressed = false;
let start = [0, 0];
let prevPan = [0, 0];

function setupPanAndZoom() {
	addEventListener('wheel', (e) => {
		const scale = e.deltaY;

		if (scale > 1) setZoom(zoom * 0.95);
		if (scale < 0) setZoom(zoom * 1.05);
	});

	addEventListener('mousedown', (e) => {
		isMousePressed = true;
		canvas.style.cursor = 'grab';

		start = coords(e.clientX, e.clientY);
	});
	addEventListener('mouseup', () => {
		isMousePressed = false;
		canvas.style.cursor = 'unset';

		prevPan[0] = pan[0];
		prevPan[1] = pan[1];
	});

	addEventListener('mousemove', (e) => {
		if (!isMousePressed) return;

		const currPos = coords(e.clientX, e.clientY);

		setPan(
			pan[0] * 0.9 + 0.1 * (currPos[0] - start[0] + prevPan[0]),
			pan[1] * 0.9 + 0.1 * (currPos[1] - start[1] + prevPan[1]),
		);
	});
}

setupPanAndZoom();
render();
