import {
	generateMockData,
	BracketWindow,
} from 'https://cdn.jsdelivr.net/gh/SimeonTheCoder/bracket-renderer-lib/dist/bundle.js';

const canvas = document.querySelector('canvas')!;

const bracketWindow = new BracketWindow(canvas);

bracketWindow.setData(generateMockData());
bracketWindow.render();
