<script lang="ts">
	import { user } from '#lib/shared.svelte.ts';

	import favicon from '#lib/assets/favicon.svg';
	import type { LayoutProps } from './$types';

	import MainMenu from '../components/main-menu.svelte';

	let { children }: LayoutProps = $props();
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

<style lang="scss">
	@import "../styles/font.scss";
	@import "../styles/form.scss";

	article {
		margin-top: 20px;
		width: 70%;
	}

    main {
        display: flex;
        justify-content: center;
        flex-direction: column;
        align-items: center;
    }
</style>