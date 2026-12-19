<script lang="ts">
	import { overlay } from "#lib/overlay.ts";
    import { user } from "#lib/shared.svelte.ts";
	import RequestOverlay from "../../components/requestOverlay.svelte";
	import AddTeam from "./addTeam.svelte";
	import TeamDisplay from "./teamDisplay.svelte";

    let addingTeam: boolean = $state(false);

    function close() {
        addingTeam = false;
        $overlay = {children: null};
    }
</script>

<h1>Teams</h1>

{#if user}
    <button onclick={() => {addingTeam = !addingTeam}}>Add Team</button>

    {#if (() => {console.log(addingTeam); return false})() || addingTeam}
        <RequestOverlay>
            <AddTeam close={close}></AddTeam>
        </RequestOverlay>
    {/if}
{/if}

<TeamDisplay allowJoin={false}></TeamDisplay>

<style lang="scss">
    @import "../../styles/form.scss";
</style>