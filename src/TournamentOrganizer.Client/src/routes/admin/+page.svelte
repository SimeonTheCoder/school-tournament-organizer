<script lang="ts">
	import UserCreate from "./userCreate.svelte";
    import UserDisplay from "./userDisplay.svelte";

    let mode = $state('userDisplay');
</script>

<button onclick={() => {mode = 'userDisplay'}}>Manage Users</button>
<button onclick={() => {mode = 'createUser'}}>Add User</button>

{#if mode == 'userDisplay'}
    <UserDisplay></UserDisplay>
{:else if mode == 'createUser'}
    <UserCreate></UserCreate>
{/if}