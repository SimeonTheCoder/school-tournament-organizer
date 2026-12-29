<script>
	import { killOverlay } from "#lib/overlay.ts";
	import { prompt } from "#lib/prompt.ts";
	import RequestOverlay from "./requestOverlay.svelte";

    let curr = $derived($prompt);

    function clearPrompt() {
        killOverlay(1);
        $prompt = null;
    }
</script>

{#if curr}
<RequestOverlay layer={1}>
    <div id="container">
        <h1>{curr.title}</h1>

        <div id="options">
            <button id="green" onclick={() => {curr.acceptMethod(); clearPrompt();}}>
                {curr.accept}
            </button>
            
            <button id="red" onclick={() => {curr.declineMethod(); clearPrompt();}}>
                {curr.decline}
            </button>
        </div>
    </div>
</RequestOverlay>
{/if}

<style lang="scss">
    @import "../styles/font.scss";
    @import "../styles/font.scss";

    #container {
        h1 {
            margin-top: 0;
        }

        padding: size(4);
        border-radius: size(4);
        box-shadow: var(--gray-l) 0px 0px 50px 0px;

        width: 20vw;

        display: flex;
        flex-direction: column;
        justify-content: center;
        align-items: center;

        background: var(--bg);
        color: var(--fg);
    }

    #options {
        display: flex;
        gap: size(2);

        button {
            padding-left: size(4);
            padding-right: size(4);
            padding-top: size(2);
            padding-bottom: size(2);

            color: white;
            border-radius: size(4);
            border: none;

            cursor: pointer;

            &#green {
                background-color: darkgreen;
            }

            &#red {
                background-color: darkred;
            }

            &:hover {
                transform: translateY(2px);
                box-shadow: var(--gray-l) 0px 5px 10px 0px;
                transition: all 0.2s;
                filter: brightness(135%);
            }

            transition: all 0.2s;
        }
    }
</style>