<script lang="ts">
	import type { TeamResponseDTO } from "#lib/dtos.ts";
    import { BASE_URL } from "#lib/shared.svelte.ts";
	import { onMount } from "svelte";
	import type { User } from "#lib/types.ts";

    type TeamDisplayProps = {
        allowJoin: boolean
    };

    let { allowJoin }: TeamDisplayProps = $props();

    let teams: TeamResponseDTO[] = $state([]);

    onMount(async () => {
        teams = await fetch(BASE_URL + 'teams').then(r => r.json());
    });

    let displayTeams = $derived((async () => {
        const arr = [];
        
        for (let team of teams) {
            const currUser: User = await fetch(BASE_URL + 'users/' + team.createdByUserId).then(r => r.json());

            arr.push({
                name: team.name,
                createdOn: new Date(team.createdOn),
                createdByUser: currUser.nickname ? currUser.nickname : currUser.firstName + ' ' + currUser.lastName
            })
        }

        return arr;
    })());
</script>

<div id="team-container">
    {#await displayTeams then displayTeams}
    {#each displayTeams as team}
        <div class="team">
            <h1>{team.name}</h1>
            <h3>Created by {team.createdByUser} on {team.createdOn.toDateString()}</h3>
            {#if allowJoin}<button>Join</button>{/if}
        </div>
    {/each}
    {/await}
</div>

<style lang="scss">
    @import "../../styles/form.scss";

    .team {
        border: 1px solid var(--gray-l);
        padding: size(4);
        border-radius: size(4);

        h1 {
            margin-top: 0px;
        }

        background-color: var(--bg);
    }

    #team-container {
        display: grid;

        grid-template-columns: auto auto auto;
        grid-gap: size(4);

        margin-top: size(4);
    }
</style>