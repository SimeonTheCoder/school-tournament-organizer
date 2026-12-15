<script lang="ts">
    import MainMenu from "../../components/main-menu.svelte";
    import LoginForm from "../../components/login-form.svelte";
</script>

<main>
    <h1>Login</h1>

    <vspacer></vspacer>

    <LoginForm></LoginForm>
</main>

<style lang="scss">
    main {
        display: flex;
        justify-content: center;
        flex-direction: column;
        align-items: center;
    }

    vspacer {
        height: 50px;
    }
</style>