<script lang="ts">
	import { overlays, type OverlayType } from "#lib/overlay.ts";
	import { fade } from "svelte/transition";

    let screens: OverlayType[] = $derived((() => {
        console.log('UPDATE!!!');
        
        const arr = [];

        for(let [_, value] of $overlays.overlays) {
            arr.push(value);
        }

        return arr;
    })());
</script>

{#each screens as screen, i}
    {#if screen.children}
        <div id="bg" in:fade={{duration: 200}} out:fade={{duration: 200}}></div>

        <div id="content" in:fade={{duration: 200}} out:fade={{duration: 200}}>
            {@render screen.children()}
        </div>
    {/if}
{/each}

<style lang="scss">
    @import "../styles/font.scss";
    @import "../styles/form.scss";

    @mixin fit-screen {
        width: 100vw;
        height: 100vh;
    }

    #bg {
        @include fit-screen();

        position: fixed;
        top: 0;
        bottom: 0;

        margin-left: -10px;
        margin-right: 0;

        overflow: hidden;

        backdrop-filter: blur(4px) brightness(80%);
        // background-color: black
    }

    #content {
        @include fit-screen();

        position: fixed;
        overflow: hidden;
        
        top: 0;
        bottom: 0;

        display: flex;
        justify-content: center;
        align-items: center;

        h1 {
            color: white;
        }
    }
</style>