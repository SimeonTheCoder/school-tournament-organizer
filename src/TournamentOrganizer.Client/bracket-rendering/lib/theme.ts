export class Theme {
	static fontSize: number = 30;
	static paddingMultiplier: number = 2;

	static bgColor: string = '#f0f0f0';
	static fgColor: string = '#000000';
	static gray: string = '#aaaaaa';
	static accentColor: string = '#008080';
	static accentFg: string = '#ffffff';

	static getCharSize = (): number => {
		return Theme.fontSize / 3000;
	};
}

export class BlockTheme extends Theme {
	static ratio: number = 2.5;

	static baseHeight: number = 0.05;
	static baseWidth: number = BlockTheme.baseHeight * BlockTheme.ratio;
}
