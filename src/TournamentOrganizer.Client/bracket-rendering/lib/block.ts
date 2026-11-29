import { lerp } from './math-utils.js';
import { Renderer } from './renderer.js';

import { Theme, BlockTheme } from './theme.js';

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

	static getWidth = (theme: BlockTheme): number => {
		return (
			theme.baseWidth +
			2 * theme.getCharSize() * theme.paddingMultiplier +
			2 * theme.getCharSize()
		);
	};

	static getHeight = (theme: BlockTheme): number => {
		return (
			theme.baseHeight + 2 * theme.getCharSize() * theme.paddingMultiplier
		);
	};

	draw = (renderer: Renderer) => {
		const theme = renderer.blockTheme;
		const charSize = theme.getCharSize();

		function highlightPlayer(from: number[], to: number[], winner: number) {
			const midpointY: number = lerp(from[1], to[1], 0.5);

			renderer.beginPath();

			switch (winner) {
				case 0:
					renderer.drawRect(
						[from[0], from[1]],
						[to[0], midpointY],
						[10, 10, 0, 0],
					);
					break;

				case 1:
					renderer.drawRect(
						[from[0], midpointY],
						[to[0], to[1]],
						[0, 0, 10, 10],
					);
					break;
			}

			renderer.fill(theme.accentColor);
		}

		function drawPlayer(block: Block, player: number) {
			if (!block.pos) return;

			const h = (Block.getHeight(theme) * (player == 0 ? 1 : 3)) / 4;
			const to = [block.pos[0] + Block.getWidth(theme), block.pos[1] + h];

			const textPos = [
				block.pos[0] + charSize * theme.paddingMultiplier,
				block.pos[1] + h + charSize / 2,
			];

			const scorePos = [
				lerp(block.pos[0], to[0], 0.9) -
					charSize * theme.paddingMultiplier,
				block.pos[1] + h + charSize / 2,
			];

			if (block.winner == player) {
				renderer.setFont('Arial', theme.fontSize, true);
				renderer.fillStyle(theme.accentFg);
			} else {
				renderer.setFont('Arial', theme.fontSize);
				renderer.fillStyle(theme.gray);
			}

			renderer.text(block.competitors[player], textPos);
			renderer.text(block.scores[player].toString(), scorePos);
		}

		if (!this.pos) return;

		const from = this.pos;
		const to = [
			this.pos[0] + Block.getWidth(theme),
			this.pos[1] + Block.getHeight(theme),
		];

		renderer.beginPath();
		renderer.drawRect(from, to, 10);
		renderer.fill(theme.bgColor);

		if (this.winner == 0 || this.winner == 1)
			highlightPlayer(from, to, this.winner);

		renderer.beginPath();
		renderer.drawRect(from, to, 10);
		renderer.stroke(theme.fgColor);

		for (let i = 0; i < this.competitors.length; i++) drawPlayer(this, i);

		renderer.drawLine(
			[from[0], lerp(from[1], to[1], 0.5)],
			[to[0], lerp(from[1], to[1], 0.5)],
		);
	};

	lineTo = (blockB: Block, renderer: Renderer) => {
		if (!this.pos) return;

		const theme = renderer.blockTheme;

		const start = [
			this.pos[0] + Block.getWidth(theme) + theme.getCharSize(),
			this.pos[1] + (Block.getHeight(theme) * (1 + this.winner! * 2)) / 4,
		];

		let inheritedPlayer: number;

		const indexFirst = blockB.competitors.indexOf(this.competitors[0]);
		const indexSecond = blockB.competitors.indexOf(this.competitors[1]);

		inheritedPlayer = indexFirst != -1 ? indexFirst : indexSecond;

		const end = [
			blockB.pos![0] - theme.getCharSize(),
			blockB.pos![1] +
				(Block.getHeight(theme) * (1 + inheritedPlayer * 2)) / 4,
		];

		const roundDiff = blockB.round - this.round;

		renderer.drawLine(start, end, true, roundDiff / (1 + roundDiff));
	};
}
