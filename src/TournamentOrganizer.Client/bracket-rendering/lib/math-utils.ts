import { zoom, pan, width } from './renderer.js';

export function xy(cx: number, cy: number): number[] {
	const x = width * (0.5 + (cx - 0.5 + pan[0]) * zoom);
	const y = width * (0.25 + (cy - 0.25 + pan[1]) * zoom);

	return [x, y];
}

export function coords(x: number, y: number): number[] {
	const coordX = (x / width - 0.5) / zoom + 0.5 - pan[0];
	const coordY = (y / width - 0.25) / zoom + 0.25 - pan[1];

	return [coordX, coordY];
}

export function lerp(a: number, b: number, t: number): number {
	return a * (1 - t) + b * t;
}
