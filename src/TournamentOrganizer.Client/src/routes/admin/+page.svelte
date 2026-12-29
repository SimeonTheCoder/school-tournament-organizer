<script lang="ts">
	import { validateSessionAndKill } from "#lib/shared.svelte.ts";
	import { goto } from "$app/navigation";
	import { onMount } from "svelte";
	import SportDisplay from "./sportDisplay.svelte";
	import TournamentAdd from "./tournamentAdd.svelte";
    import UserView from "./userView.svelte";

    let mode = $state('users');

    onMount(async () => {
        validateSessionAndKill('Admin').then(r => {
            if (!r) goto('/');
        });
    })
</script>

<button class={{tabButton: true, selected: mode == 'users'}} onclick={() => {mode = 'users'}}>Manage Users</button>
<button class={{tabButton: true, selected: mode == 'sportDisplay'}} onclick={() => {mode = 'sportDisplay'}}>Manage Sports</button>
<button class={{tabButton: true, selected: mode == 'tournamentAdd'}} onclick={() => {mode = 'tournamentAdd'}}>Add Tournament</button>

{#if mode == 'users'}
    <UserView></UserView>
{:else if mode == 'sportDisplay'}
    <SportDisplay></SportDisplay>
{:else if mode == 'tournamentAdd'}
    <TournamentAdd></TournamentAdd>
{/if}

<style lang="scss">
    @import "../../styles/font.scss";
    @import "../../styles/theme.scss";

    .tabButton {
        padding: size(4);
        border: 0px;
        border-bottom: 1px solid var(--gray-l);
        background-color: transparent;
        font-size: size(4);

        color: var(--fg);
        background: var(--bg);

        &:hover {
            background-color: var(--accent);
        }

        &.selected {
            background-color: var(--accent-l20);
            font-weight: 800;
        }
    }
</style>