const canvas = document.querySelector('canvas');

const { width, height } = canvas.getBoundingClientRect();

canvas.width = width;
canvas.height = height;

const ctx = document.querySelector('canvas').getContext('2d');

console.log(width);
console.log(height);

const zoom = 1;

function xy(coords) {
	const x = width * coords[0] * zoom;
	const y = width * coords[1] * zoom;

	return [x, y];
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

function drawBlock(pos) {
	const from = pos;
	const to = [0.125 + pos[0], 0.05 + pos[1]];

	const h = to[1] - from[1];

	ctx.beginPath();
	drawRect(from, to, 10);
	ctx.stroke();

	const size = 30 * zoom;

	const textStart1 = xy([from[0] + 0.01, from[1] + (h * 1) / 4 + 0.01 / 2]);
	const textStart2 = xy([from[0] + 0.01, from[1] + (h * 3) / 4 + 0.01 / 2]);

	const scoreStart1 = xy([to[0] - 0.02, from[1] + (h * 1) / 4 + 0.01 / 2]);
	const scoreStart2 = xy([to[0] - 0.02, from[1] + (h * 3) / 4 + 0.01 / 2]);

	ctx.font = `bold ${size}px Arial`;
	ctx.fillText('Djokovich', textStart1[0], textStart1[1]);
	ctx.fillText('6', scoreStart1[0], scoreStart1[1]);

	ctx.font = `${size}px Arial`;
	ctx.fillText('Dimitrov', textStart2[0], textStart2[1]);
	ctx.fillText('4', scoreStart2[0], scoreStart2[1]);

	const lineStart = xy([from[0] + 0.005, lerp(from[1], to[1], 0.5)]);
	const lineEnd = xy([to[0] - 0.005, lerp(from[1], to[1], 0.5)]);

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

	drawBlock([0, 0.075]);
	drawBlock([0.3, 0]);
	drawBlock([0.3, 0.15]);

	drawLineBetweenBlocks([0, 0.075], [0.3, 0]);
	drawLineBetweenBlocks([0, 0.075], [0.3, 0.15]);
}

addEventListener('wheel', (e) => {
	const scale = e.delta;
	console.log(e.deltaY);
});

draw();
