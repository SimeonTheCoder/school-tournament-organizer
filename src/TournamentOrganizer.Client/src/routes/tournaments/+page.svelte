<script lang="ts">
	import type { SportResponseDTO, TournamentDTO } from "#lib/dtos.ts";
	import type { User } from "#lib/types.ts";
	import { onMount } from "svelte";

    const BASE_URL = 'http://localhost:5173/proxy?endpoint='
    
    let sports: SportResponseDTO[] = $state([]);
    let tournaments: TournamentDTO[] = $state([]);

    $inspect(tournaments);

    let tournamentsDisplay = $derived((async () => {
        const arr = [];

        for (let tournament of tournaments) {
            arr.push({
                title: tournament.title,
                start: tournament.start,
                end: tournament.end,
                capacity: tournament.capacity,
                user: await fetch(BASE_URL + 'users/' + tournament.createdByUserId).then(r => r.json()) as User,
                sport: sports.find(s => s.id == tournament.sportId)?.name
            });
        }

        console.log(arr);
        return arr;
    })());

    onMount(async () => {
        tournaments = await fetch(BASE_URL + 'tournaments').then(r => r.json());
        sports = await fetch(BASE_URL + 'sports').then(r => r.json());
    })
</script>

<h1>Tournaments</h1>

{#await tournamentsDisplay then tournamentsDisplay}
{#each tournamentsDisplay as tournament}
    <div>
        <h2>{tournament.title}</h2>
        <h5>{tournament.sport}</h5>
        <h5>Added by {tournament.user.username}</h5>
        <h6>
            {#if tournament.start && tournament.end}
                {tournament.start} - {tournament.end}
            {:else}
                Unnanounced
            {/if}
        </h6>
    </div>
{/each}
{/await}

<style lang="scss">
    div {
        background-color: lightgray;
        padding: 20px;
        margin-bottom: 20px;
        border-radius: 20px;

        h2 {
            font-size: 36px;
        }
    }
</style>