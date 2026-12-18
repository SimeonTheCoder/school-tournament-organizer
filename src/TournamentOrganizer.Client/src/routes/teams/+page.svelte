<script lang="ts">
    import { BASE_URL, user } from "#lib/shared.svelte.ts";
	import AddTeam from "./addTeam.svelte";
	import TeamDisplay from "./teamDisplay.svelte";

    let addingTeam: boolean = $state(false);
</script>

<h1>Teams</h1>

{#if user}
    <button onclick={() => {addingTeam = !addingTeam}}>Add Team</button>

    {#if addingTeam}
        <AddTeam></AddTeam>
    {/if}
{/if}

<TeamDisplay allowJoin={false}></TeamDisplay>

<style lang="scss">
    @import "../../styles/form.scss";
</style>