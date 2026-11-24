const canvas = document.querySelector('canvas');

const { width, height } = canvas.getBoundingClientRect();

canvas.width = width;
canvas.height = height;

const ctx = document.querySelector('canvas').getContext('2d');

console.log(width);
console.log(height);

let zoom = 1;
let pan = [0, 0];

function xy(coords) {
	const x = width * (0.5 + (coords[0] - 0.5 + pan[0]) * zoom);
	const y = width * (0.25 + (coords[1] - 0.25 + pan[1]) * zoom);

	return [x, y];
}

function coords(xy) {
	const coordX = (xy[0] / width - 0.5) / zoom + 0.5 - pan[0];
	const coordY = (xy[1] / width - 0.25) / zoom + 0.25 - pan[1];

	return [coordX, coordY];
}

function drawRect(from, to, radius) {
	const convertedFrom = xy(from);
	const convertedTo = xy(to);

	ctx.roundRect(
		convertedFrom[0],
		convertedFrom[1],
		convertedTo[0] - convertedFrom[0],
		convertedTo[1] - convertedFrom[1],
		radius * zoom,
	);
}

function lerp(a, b, t) {
	return a * (1 - t) + b * t;
}

function drawBlock(pos, competitors, scores, winner) {
	const from = pos;
	const to = [0.125 + pos[0], 0.05 + pos[1]];

	const h = to[1] - from[1];

	if (winner == 0) {
		const accentRectStart = xy([from[0], from[1]]);
		const accentRectEnd = xy([to[0], lerp(from[1], to[1], 0.5)]);

		ctx.fillStyle = 'lightgray';
		ctx.beginPath();
		ctx.roundRect(
			accentRectStart[0],
			accentRectStart[1],
			accentRectEnd[0] - accentRectStart[0],
			accentRectEnd[1] - accentRectStart[1],
			[10 * zoom, 10 * zoom, 0, 0],
		);
		ctx.fill();
	} else if (winner == 1) {
		const accentRectStart = xy([from[0], lerp(from[1], to[1], 0.5)]);
		const accentRectEnd = xy([to[0], to[1]]);

		ctx.fillStyle = 'lightgray';
		ctx.beginPath();
		ctx.roundRect(
			accentRectStart[0],
			accentRectStart[1],
			accentRectEnd[0] - accentRectStart[0],
			accentRectEnd[1] - accentRectStart[1],
			[0, 0, 10 * zoom, 10 * zoom],
		);
		ctx.fill();
	}

	ctx.beginPath();
	drawRect(from, to, 10);
	ctx.stroke();

	const size = 30 * zoom;

	const textStart1 = xy([from[0] + 0.01, from[1] + (h * 1) / 4 + 0.01 / 2]);
	const textStart2 = xy([from[0] + 0.01, from[1] + (h * 3) / 4 + 0.01 / 2]);

	const scoreStart1 = xy([to[0] - 0.02, from[1] + (h * 1) / 4 + 0.01 / 2]);
	const scoreStart2 = xy([to[0] - 0.02, from[1] + (h * 3) / 4 + 0.01 / 2]);

	if (winner == 0) {
		ctx.font = `bold ${size}px Arial`;
		ctx.fillStyle = 'black';
	} else {
		ctx.font = `${size}px Arial`;
		ctx.fillStyle = 'gray';
	}

	ctx.fillText(competitors[0], textStart1[0], textStart1[1]);
	ctx.fillText(scores[0], scoreStart1[0], scoreStart1[1]);

	if (winner == 1) {
		ctx.font = `bold ${size}px Arial`;
		ctx.fillStyle = 'black';
	} else {
		ctx.font = `${size}px Arial`;
		ctx.fillStyle = 'gray';
	}

	ctx.fillText(competitors[1], textStart2[0], textStart2[1]);
	ctx.fillText(scores[1], scoreStart2[0], scoreStart2[1]);

	const lineStart = xy([from[0], lerp(from[1], to[1], 0.5)]);
	const lineEnd = xy([to[0], lerp(from[1], to[1], 0.5)]);

	ctx.beginPath();
	ctx.moveTo(lineStart[0], lineStart[1]);
	ctx.lineTo(lineEnd[0], lineEnd[1]);
	ctx.stroke();

	// const lineStart = xy([from[0]])
}

function drawLine(from, to) {
	const fromCoords = xy(from);
	const toCoords = xy(to);

	const midpoint = lerp(fromCoords[0], toCoords[0], 0.5);

	ctx.beginPath();

	ctx.moveTo(fromCoords[0], fromCoords[1]);
	ctx.lineTo(midpoint, fromCoords[1]);
	ctx.lineTo(midpoint, toCoords[1]);
	ctx.lineTo(toCoords[0], toCoords[1]);

	ctx.stroke();
}

function drawLineBetweenBlocks(blockA, blockB) {
	const start = [0.125 + blockA[0] + 0.01, 0.025 + blockA[1]];
	const end = [blockB[0] - 0.01, 0.025 + blockB[1]];

	drawLine(start, end);
}

function draw() {
	requestAnimationFrame(draw);

	ctx.clearRect(0, 0, width, height);

	drawBlock([0.3, 0.075], ['Djokovich', 'Dimitrov'], [6, 4], 0);
	drawBlock([0, 0], ['Djokovich', 'Alcaraz'], [7, 6], 0);
	drawBlock([0, 0.15], ['Medvedev', 'Dimitrov'], [5, 7], 1);

	drawLineBetweenBlocks([0, 0], [0.3, 0.075]);
	drawLineBetweenBlocks([0, 0.15], [0.3, 0.075]);
}

addEventListener('wheel', (e) => {
	const scale = e.deltaY;
	if (scale > 1) zoom *= 0.95;
	if (scale < 0) zoom *= 1.05;
});

let isMousePressed = false;
let start = [0, 0];
let prevPan = [0, 0];

addEventListener('mousedown', (e) => {
	isMousePressed = true;
	canvas.style.cursor = 'grab';

	start = coords([e.clientX, e.clientY]);
});
addEventListener('mouseup', () => {
	isMousePressed = false;
	canvas.style.cursor = 'unset';

	prevPan = [pan[0], pan[1]];
});

addEventListener('mousemove', (e) => {
	if (!isMousePressed) return;

	const currPos = coords([e.clientX, e.clientY]);
	pan = [
		currPos[0] - start[0] + prevPan[0],
		currPos[1] - start[1] + prevPan[1],
	];
});

draw();
