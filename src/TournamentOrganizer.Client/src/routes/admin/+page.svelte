<script lang="ts">
	import SportAdd from "./sportAdd.svelte";
	import SportDisplay from "./sportDisplay.svelte";
	import TournamentAdd from "./tournamentAdd.svelte";
	import UserCreate from "./userCreate.svelte";
    import UserDisplay from "./userDisplay.svelte";

    let mode = $state('userDisplay');
</script>

<button onclick={() => {mode = 'userDisplay'}}>Manage Users</button>
<button onclick={() => {mode = 'createUser'}}>Add User</button>
<button onclick={() => {mode = 'sportDisplay'}}>Manage Sports</button>
<button onclick={() => {mode = 'sportAdd'}}>Add Sport</button>
<button onclick={() => {mode = 'tournamentAdd'}}>Add Tournament</button>

{#if mode == 'userDisplay'}
    <UserDisplay></UserDisplay>
{:else if mode == 'createUser'}
    <UserCreate></UserCreate>
{:else if mode == 'sportDisplay'}
    <SportDisplay></SportDisplay>
{:else if mode == 'sportAdd'}
    <SportAdd></SportAdd>
{:else if mode == 'tournamentAdd'}
    <TournamentAdd></TournamentAdd>
{/if}