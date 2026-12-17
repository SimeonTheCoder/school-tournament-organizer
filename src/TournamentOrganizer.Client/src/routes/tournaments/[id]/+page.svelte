<script lang="ts">
	import type { TournamentDTO } from "#lib/dtos.ts";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import type { User } from "#lib/types.ts";
    import { page } from "$app/state";

    const id = page.params.id;

    let displayEntity = $derived((async () => {
        const tournament = await fetch(BASE_URL + 'tournaments/' + id).then(r => r.json()) as TournamentDTO;

        return {
            title: tournament.title,
            createdByUser: await fetch(BASE_URL + 'users/' + tournament.createdByUserId).then(r => r.json()) as User,
            start: !tournament.start ? null : new Date(tournament.start),
            end: !tournament.end ? null : new Date(tournament.end)
        };
    })());

</script>

{#await displayEntity then tournament}
<h1>{tournament.title}</h1>
<span>Added by {tournament.createdByUser.username}</span>

<br>

{#if tournament.start && tournament.end}
    <span>{tournament.start.toDateString()} - {tournament.end.toDateString()}</span>
{/if}
{/await}

<style lang="scss">
    h1 {
        font-size: 36px;
        font-weight: 900;
    }
</style>