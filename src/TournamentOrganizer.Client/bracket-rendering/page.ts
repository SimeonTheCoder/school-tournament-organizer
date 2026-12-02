import { generateMockData } from './lib/mock.js';
import { BracketWindow } from './lib/window.js';

const canvas = document.querySelector('canvas')!;

const bracketWindow = new BracketWindow(canvas);

bracketWindow.setData(generateMockData());
bracketWindow.render();
