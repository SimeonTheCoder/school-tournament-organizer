<script lang="ts">
    import { user } from "#lib/shared.svelte.ts";
</script>

{#if $user == null}

<h1>Sign In pls pls pls</h1>

{:else}

<h1>Welcome, {$user.firstName + " " + $user.lastName}!</h1>

{/if}