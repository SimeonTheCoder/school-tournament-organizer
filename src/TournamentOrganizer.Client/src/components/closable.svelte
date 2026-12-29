<script lang="ts">
    let { title, children, close } = $props();
</script>

<div id="container">
    <div id="aligner">
        <h1>{title}</h1>
        <button onclick={close}>Cancel</button>
    </div>
    {@render children()}
</div>

<style lang="scss">
    @import "../styles/form.scss";
    @import "../styles/theme.scss";

    #container {
        background-color: var(--bg-dark);
        padding: size(4);
        border-radius: size(4);

        position: relative;
    }

    #aligner {
        display: flex;
        justify-content: space-between;
        align-items: center;

        button {
            max-height: 4ch;
            margin-right: 0px;

            background: var(--bg);
            color: var(--fg);
        }

        h1 {
            margin-top: -#{size(1)/2.5};
            margin-left: 0;
            margin-right: 0;
            margin-bottom: 0;
        }

        margin-bottom: size(2);
    }
</style>