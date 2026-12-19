<script lang="ts">
	import { overlay } from "#lib/overlay.ts";

    let { children } = $props();
    
    $effect(() => {
        $overlay.children = children;
    })
</script>