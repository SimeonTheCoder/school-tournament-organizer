<script lang="ts">
	import type { User } from "#lib/shared.svelte.ts";
	import { onMount } from "svelte";

    const BASE_URL: string = 'http://localhost:5000';

    let users: User[] = $state([]);

    onMount(async () => {
        users = await fetch(BASE_URL + '/api/users/', {
            credentials: 'include'
        }).then(r => r.json());
    })
</script>

<h1>Users</h1>

{#each users as user}
    <div>
        <span>
            {user.firstName} {user.lastName}
        </span>
        <span>
            {user.email}
        </span>
        {#if user.grade && user.class}
            <span>
                {user.grade} {user.class}
            </span>
        {/if}
    </div>
{/each}