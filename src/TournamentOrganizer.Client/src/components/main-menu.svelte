<script lang="ts">
    import { user } from "#lib/shared.svelte.ts";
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
                    <a href="/login">Log In</a>
                {:else}
                    <a href="/logout">Log Out</a>
                {/if}
            </li>
        </div>
    </ul>
</nav>

<style lang="scss">
    $bg: white;
    $fg: black;
    $accent: orange;

    $size-1: 20px;
    $size-2: 36px;

    @import "../styles/font.scss";

    nav {
        border-radius: $size-1;

        display: flex;
        flex-direction: row;
        justify-content: center;
        align-items: center;

        background-color: $fg;
        color: $bg;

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
                    color: $accent;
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