export class Theme {
	fontSize: number = 30;
	paddingMultiplier: number = 2;

	bgColor: string = '#f0f0f0';
	fgColor: string = '#000000';
	gray: string = '#aaaaaa';
	accentColor: string = '#008080';
	accentFg: string = '#ffffff';

	getCharSize = (): number => {
		return this.fontSize / 3000;
	};
}

export class BlockTheme extends Theme {
	ratio: number = 2.5;

	baseHeight: number = 0.05;
	baseWidth: number = this.baseHeight * this.ratio;
}
