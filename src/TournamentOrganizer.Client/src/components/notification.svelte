<script lang="ts">
    import { notification } from "#lib/notification.ts";
	import { fly } from "svelte/transition";
	import Closable from "./closable.svelte";

    type NotificationProps = {
        title: string | null,
        subtitle: string | null,
        color: string | null,
    };

    let timeout: number;

    let { title, subtitle = null, color = 'gray' }: NotificationProps = $derived((() => {
        timeout = setTimeout(() => {
            title = null;
            subtitle = null;
        }, 10000);

        return $notification;
    })());

    function close() {
        title = null;
        subtitle = null;
        clearTimeout(timeout);
    }
</script>

{#if title}
<div id="block" style="background-color: {color};" in:fly={{y: 200, duration: 500}} out:fly={{y: 200, duration: 500}}>
    <div id="aligner" onclick={close}>
        <h1>{title}</h1>
        <button onclick={close}>X</button>
    </div>

    {#if subtitle}
        <p>{subtitle}</p>
    {/if}
</div>
{/if}

<style lang="scss">
    @import "../styles/font.scss";
    @import "../styles/form.scss";

    #block {
        position: fixed;
        transform: translateY(-100%) translateX(-100%);

        top: calc(100% - size(4));
        left: calc(100% - size(4));

        color: white;
        width: 20vw;
        padding: size(4);
        border-radius: size(4);

        h1 {
            margin-top: 0px;
            margin-bottom: 0px;
        }

        p {
            margin-bottom: 0px;
        }
    }

    #aligner {
        display: flex;
        justify-content: space-between;
        align-items: center;

        button {
            max-height: 4ch;
            margin-right: 0px;
        }

        h1 {
            margin-top: 0;
            margin-bottom: 0;
        }

        margin-bottom: size(2);
    }

    button {
        background: transparent;
        border: 0px;
        color: white;
    }
</style>