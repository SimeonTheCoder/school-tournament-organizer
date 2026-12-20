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

    #container {
        background-color: var(--bg);
        padding: 20px;
        border-radius: 20px;

        position: relative;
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

        margin-bottom: 10px;
    }
</style>