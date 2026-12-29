<script lang="ts">
	import type { SportResponseDTO, TournamentDTO } from "#lib/dtos.ts";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import type { User } from "#lib/types.ts";
	import { goto } from "$app/navigation";
	import { onMount } from "svelte";
    
    let sports: SportResponseDTO[] = $state([]);
    let tournaments: TournamentDTO[] = $state([]);

    $inspect(tournaments);

    let tournamentsDisplay = $derived((async () => {
        const arr = [];

        for (let tournament of tournaments) {
            arr.push({
                id: tournament.id,
                title: tournament.title,
                start: !tournament.start ? null : new Date(tournament.start!),
                end: !tournament.end ? null : new Date(tournament.end!),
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

    function formatDate(date: Date) {
        if (!date) return;
        return date.toDateString();
        // console.log(date);
        // return `${date.getDate()}.${date.getMonth()}.${date.getFullYear()}`;
    }
</script>

<h1>Tournaments</h1>

{#await tournamentsDisplay then tournamentsDisplay}
{#each tournamentsDisplay as tournament}
    <div onclick={() => {goto(`/tournaments/${tournament.id}`)}}>
        <h2><a href={`/tournaments/${tournament.id}`}>{tournament.title}</a></h2>
        <h3>{tournament.sport} | Added by {tournament.user.username}</h3>
        <h3>
            📅

            {#if tournament.start && tournament.end}
                {formatDate(tournament.start)} - {formatDate(tournament.end)}
            {:else}
                Unnanounced
            {/if}
        </h3>
    </div>
{/each}
{/await}

<style lang="scss">
    @import "../../styles/theme.scss";

    @property --angle {
        syntax: '<angle>';
        inherits: false;
        initial-value: 45deg;
    }

    div {
        $color1: var(--accent-l30);
        $color2: var(--accent-l20);

        background: linear-gradient(var(--angle), $color1 50%, $color2 100%);
        color: var(--fg);

        padding: size(4);
        margin-bottom: size(4);
        border-radius: size(4);

        transform: translateX(0px);

        cursor: pointer;

        h2 {
            font-size: size(6);
            margin-top: -5px;
            color: var(--accent);
        }

        a {
            text-decoration: none;
            color: var(--accent-d30);
            font-weight: 900;
            transition: all 0.1s;
        }

        &:hover {
            // --angle: 180deg;
            transition: all 0.1s;
            box-shadow: $color2 0px 0px 100px 0px;
            transform: translateX(-20px);
            // transition: --angle 0.2s;
        }

        transition: all 0.1s;
        // transition: --angle 0.2s;
    }
</style>