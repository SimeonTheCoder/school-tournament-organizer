<script lang="ts">
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import type { Sport } from "#lib/types.ts";
	import { onMount } from "svelte";
	import SportAdd from "./sportAdd.svelte";
	import RequestOverlay from "../../components/requestOverlay.svelte";
	import Closable from "../../components/closable.svelte";
	import { killOverlay } from "#lib/overlay.ts";

    let sports: Sport[] = $state([]);

    onMount(async () => {
        sports = await fetch(BASE_URL + 'sports', {
            credentials: 'include'
        }).then(r => r.json());
    });

    let addMode: boolean = $state(false);
    let editMode: boolean = $state(false);
    let editId: string = '';

    function closeAddSport() {
        addMode = false;
        killOverlay();
    }

    function requestEdit(id: string) {
        editMode = true;
        editId = id;
    }

    function closeEditSport() {
        editMode = false;
        editId = '';
        killOverlay();
    }
</script>

<h1>Sports</h1>

<button onclick={() => {addMode = true}}>Add Sport</button>

{#if addMode}
    <RequestOverlay>
        <Closable title="Add Sport" close={closeAddSport}>
            <SportAdd mode='create' sportId={null} close={closeAddSport}></SportAdd>
        </Closable>
    </RequestOverlay>
{/if}

<br>
<br>

{#if editMode}
    <RequestOverlay>
        <Closable title="Edit Sport" close={closeEditSport}>
            <SportAdd mode='edit' sportId={editId} close={closeEditSport}></SportAdd>
        </Closable>
    </RequestOverlay>
{/if}

<div class="table">
    <div class="row">
        <span class="column-name">Name</span>
        <span class="column-name">Scoring Type</span>
        <span class="column-name">Edit</span>
    </div>

    {#each sports as sport, i}
        <div class={{row: true, alternative: i % 2 == 0}}>
            <span>{sport.name}</span>
            <span>{sport.scoringType}</span>
            <span><button onclick={() => requestEdit(sport.id)}>✏️</button></span>
        </div>
    {/each}
</div>

<style lang="scss">
    @import "../../styles/table.scss";
</style>