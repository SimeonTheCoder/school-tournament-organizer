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
{@render children()}
