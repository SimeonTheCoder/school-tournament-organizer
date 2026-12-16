<script lang="ts">
    import { user, type User } from "#lib/shared.svelte.ts";
    import { goto } from "$app/navigation";

    const BASE_URL: string = 'http://localhost:5173/proxy';

    let email: string = $state('');
    let password: string = $state('');

    type LoginDTO = {
        email: string,
        password: string
    }

    async function submitForm() {
        console.log(email);
        console.log(password);

        const body: LoginDTO = {
            email: email,
            password: password
        };

        const responseUser: User = await fetch(BASE_URL + '?endpoint=auth/login', {
            method: 'POST',
            body: JSON.stringify(body),
            headers: {
                'Content-Type': 'application/json',
                'Access-Control-Allow-Origin': BASE_URL
            }
        }).then(r => r.json());

        $user = responseUser;
        goto('/');
    }
</script>

<div>
    <label for="email">Email: </label>
    <input type="email" name="email" bind:value={email}>

    <label for="password">Password: </label>
    <input type="password" name="password" bind:value={password}>

    <input type="submit" value="Submit" onclick={submitForm}>
</div>

<style lang="scss">
    div {
        display: grid;
        width: 50%;

        grid-gap: 20px;

        grid-template-columns: auto auto;
    }

    input {
        padding-left: 20px;
        padding-right: 20px;

        padding-top: 10px;
        padding-bottom: 10px;

        border-radius: 20px;
        border: 0px;
        background-color: rgb(236, 236, 236);

        &[type="submit"] {
            cursor: pointer;

            &:hover {
                box-shadow: black 0px 0px 20px 0px;
                transition: all 0.2s;
            }

            transition: all 0.2s;
        }
    }
</style>