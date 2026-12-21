<script lang="ts">
	import { registerOverlay } from "#lib/overlay.ts";

    let { children, layer } = $props();
    
    $effect(() => {
        registerOverlay({children: children}, layer);
    })
</script>