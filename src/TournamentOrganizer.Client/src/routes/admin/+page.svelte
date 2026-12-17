<script lang="ts">
	import SportAdd from "./sportAdd.svelte";
	import SportDisplay from "./sportDisplay.svelte";
	import TournamentAdd from "./tournamentAdd.svelte";
	import UserCreate from "./userCreate.svelte";
    import UserDisplay from "./userDisplay.svelte";

    let mode = $state('userDisplay');
</script>

<button class={{tabButton: true, selected: mode == 'userDisplay'}} onclick={() => {mode = 'userDisplay'}}>Manage Users</button>
<button class={{tabButton: true, selected: mode == 'createUser'}} onclick={() => {mode = 'createUser'}}>Add User</button>
<button class={{tabButton: true, selected: mode == 'sportDisplay'}} onclick={() => {mode = 'sportDisplay'}}>Manage Sports</button>
<button class={{tabButton: true, selected: mode == 'sportAdd'}} onclick={() => {mode = 'sportAdd'}}>Add Sport</button>
<button class={{tabButton: true, selected: mode == 'tournamentAdd'}} onclick={() => {mode = 'tournamentAdd'}}>Add Tournament</button>

{#if mode == 'userDisplay'}
    <UserDisplay></UserDisplay>
{:else if mode == 'createUser'}
    <UserCreate mode='create' userId={null}></UserCreate>
{:else if mode == 'sportDisplay'}
    <SportDisplay></SportDisplay>
{:else if mode == 'sportAdd'}
    <SportAdd></SportAdd>
{:else if mode == 'tournamentAdd'}
    <TournamentAdd></TournamentAdd>
{/if}

<style lang="scss">
    @import "../../styles/font.scss";

    .tabButton {
        padding: 20px;
        border: 0px;
        border-bottom: 1px solid lightgray;
        background-color: transparent;
        font-size: 20px;

        &:hover {
            background-color: coral;
        }

        &.selected {
            background-color: lighten(coral, 20%);
            font-weight: 800;
        }
    }
</style>