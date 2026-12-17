<script lang="ts">
	import type { Sport } from "#lib/types.ts";
	import { onMount } from "svelte";

    const BASE_URL: string = 'http://localhost:5173/proxy?endpoint=';

    let sports: Sport[] = $state([]);

    onMount(async () => {
        sports = await fetch(BASE_URL + 'sports', {
            credentials: 'include'
        }).then(r => r.json());
    });
</script>

<h1>Sports</h1>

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
            <span>✏️</span>
        </div>
    {/each}
</div>

<style lang="scss">
    @import "./styles/table.scss";
</style>