<script lang="ts">
	import { theme } from '#lib/shared.svelte.ts';

	import favicon from '#lib/assets/favicon.svg';
	import type { LayoutProps } from './$types';

	import MainMenu from '../components/main-menu.svelte';
	import Overlay from '../components/overlay.svelte';
	import Notification from '../components/notification.svelte';
	import { onMount } from 'svelte';
	import { browser } from '$app/env';
	import Prompt from '../components/prompt.svelte';
	import RequestOverlay from '../components/requestOverlay.svelte';

	let { children }: LayoutProps = $props();

	$effect((() => {
		if (!browser) return;

		document.querySelector(':root')?.classList.remove('dark');
		document.querySelector(':root')?.classList.remove('light');

		document.querySelector(':root')?.classList.add($theme);
	}));

	onMount(() => {
		document.querySelector(':root')?.classList.add($theme);
	})
</script>

<svelte:head>
	<link rel="icon" href={favicon} />
</svelte:head>

<MainMenu></MainMenu>

<main>
	<article>
		{@render children()}
	</article>
</main>

<Overlay></Overlay>
<Notification></Notification>

<Prompt></Prompt>

<style lang="scss">
	@import "../styles/theme.scss";
	@import "../styles/font.scss";
	@import "../styles/form.scss";

	:global(body) {
		background-color: var(--bg-dark);
		color: var(--fg-dark);
	}

	article {
		margin-top: size(4);
		width: 70%;
	}

    main {
        display: flex;
        justify-content: center;
        flex-direction: column;
        align-items: center;

		background-color: var(--bg-dark);
		color: var(--fg-dark);
    }
</style>