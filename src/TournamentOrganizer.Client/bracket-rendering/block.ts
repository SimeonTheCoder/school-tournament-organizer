import { lerp } from './math-utils.js';
import {
	drawRect,
	drawLine,
	beginPath,
	stroke,
	fill,
	fillStyle,
	setFont,
	text,
} from './renderer.js';

export let ratio = 2.5;

export let baseHeight = 0.05;
export let baseWidth = baseHeight * ratio;

export let fontSize = 30;

function calculateCharSize() {
	return fontSize / 3000;
}

let charSize = calculateCharSize();

export let paddingMultiplier: number = 2;

export class Block {
	id: number;
	competitors: string[];
	scores: number[];
	winner?: number;
	parents: number[];
	children: number[];
	round: number = -1;
	pos?: number[];

	constructor(
		id: number,
		competitors: string[],
		scores: number[],
		children: number[],
		parents: number[],
		round?: number,
		winner?: number,
		pos?: number[],
	) {
		this.id = id;
		this.competitors = competitors;
		this.scores = scores;
		this.winner = winner;
		this.children = children;
		this.parents = parents;
		this.round = round ? round : -1;
		this.pos = pos;
	}

	static getWidth = (): number => {
		return baseWidth + 2 * charSize * paddingMultiplier + 2 * charSize;
	};

	static getHeight = (): number => {
		return baseHeight + 2 * charSize * paddingMultiplier;
	};

	draw = () => {
		function highlightPlayer(from: number[], to: number[], winner: number) {
			const midpointY: number = lerp(from[1], to[1], 0.5);

			beginPath();

			switch (winner) {
				case 0:
					drawRect(
						[from[0], from[1]],
						[to[0], midpointY],
						[10, 10, 0, 0],
					);
					break;

				case 1:
					drawRect(
						[from[0], midpointY],
						[to[0], to[1]],
						[0, 0, 10, 10],
					);
					break;
			}

			fill('lightgray');
		}

		function drawPlayer(block: Block, player: number) {
			if (!block.pos) return;

			const h = (Block.getHeight() * (player == 0 ? 1 : 3)) / 4;
			const to = [block.pos[0] + Block.getWidth(), block.pos[1] + h];

			const textPos = [
				block.pos[0] + charSize * paddingMultiplier,
				block.pos[1] + h + charSize / 2,
			];

			const scorePos = [
				lerp(block.pos[0], to[0], 0.9) - charSize * paddingMultiplier,
				block.pos[1] + h + charSize / 2,
			];

			if (block.winner == player) {
				setFont('Arial', fontSize, true);
				fillStyle('black');
			} else {
				setFont('Arial', fontSize);
				fillStyle('gray');
			}

			text(block.competitors[player], textPos);
			text(block.scores[player].toString(), scorePos);
		}

		if (!this.pos) return;

		const from = this.pos;
		const to = [
			this.pos[0] + Block.getWidth(),
			this.pos[1] + Block.getHeight(),
		];

		if (this.winner == 0 || this.winner == 1)
			highlightPlayer(from, to, this.winner);

		beginPath();
		drawRect(from, to, 10);
		stroke();

		for (let i = 0; i < this.competitors.length; i++) drawPlayer(this, i);

		drawLine(
			[from[0], lerp(from[1], to[1], 0.5)],
			[to[0], lerp(from[1], to[1], 0.5)],
		);
	};

	lineTo = (blockB: number[]) => {
		if (!this.pos) return;

		const start = [
			this.pos[0] + Block.getWidth() + charSize,
			this.pos[1] + Block.getHeight() / 2,
		];

		const end = [blockB[0] - charSize, blockB[1] + Block.getHeight() / 2];

		drawLine(start, end, true);
	};
}
