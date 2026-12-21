<script lang="ts">
    import { logOut, theme, user } from "#lib/shared.svelte.ts";
	import Login from "../routes/login/login.svelte";

    let logIn: boolean = $state(false);
</script>

<nav>
    <ul>
        <div>
            <li>
                <a href="/">Tournament Organizer</a>
            </li>
        </div>

        <div>
            <li>
                <a href="/tournaments">Tournaments</a>
            </li>
            <li>
                <a href="/teams">Teams</a>
            </li>
            <li>
                <a href="/about">About</a>
            </li>
            {#if $user != null && $user.roles.includes('Admin')}
            <li>
                <a href="/admin">Admin Panel</a>
            </li>
            {/if}
        </div>

        <div>
            <li>
                {#if !$user}
                    <a onclick={() => {logIn = true;}}>Log In</a>
                {:else}
                    <a onclick={async () => {logOut();}}>Log Out</a>
                {/if}
            </li>
        </div>
        <button style="background: transparent; border: none;" onclick={() => {
            $theme = (($theme == 'light') ? 'dark' : 'light');
        }}>
        {#if $theme == 'dark'}
            🌙
        {:else if $theme == 'light'}
            ☀️
        {/if}
        </button>
    </ul>
</nav>

{#if logIn}
<Login onClose={() => {logIn = false;}}></Login>
{/if}

<style lang="scss">
    @import "../styles/font.scss";
    @import "../styles/theme.scss";

    nav {
        border-radius: $size-1;

        display: flex;
        flex-direction: row;
        justify-content: center;
        align-items: center;

        background-color: var(--bg-2);
        color: var(--fg);

        ul {
            display: flex;
            flex-direction: row;
            justify-content: space-around;
            width: 80%;

            li {
                cursor: pointer;
                list-style: none;

                font-size: $size-1;

                a {
                    text-decoration: none;
                    color: inherit;
                }

                &:hover {
                    color: var(--accent);
                    transition: all 0.2s;
                }

                transition: all 0.2s;
            }

            div {
                display: flex;
                flex-direction: row;
                justify-content: space-around;
                width: 100%;
            }
        }
    }
</style>