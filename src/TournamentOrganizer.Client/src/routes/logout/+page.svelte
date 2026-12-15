<script lang="ts">
    import { user } from "#lib/shared.svelte.ts";
    import { goto } from "$app/navigation";
	import { onMount } from "svelte";

    onMount(() => {
        $user = null;
        goto('/login');
    })
</script>