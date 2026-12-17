<script lang="ts">
	import type { LoginDTO } from "#lib/dtos.ts";
    import * as fields from "#lib/formTypes.ts";
    import { user } from "#lib/shared.svelte.ts";
	import type { User } from "#lib/types.ts";
    import { goto } from "$app/navigation";
	import Form from "../../components/form.svelte";

    const BASE_URL: string = 'http://localhost:5173/proxy';

    async function submitForm(values: Map<string, any>) {
        const body: LoginDTO = {
            email: values.get('email')! as string,
            password: values.get('password')! as string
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

<h1>Login</h1>

<vspacer></vspacer>

<Form fields={[fields.email(), fields.password()]} order='lilis' submitName="Log In" onSubmit={submitForm}></Form>

<style lang="scss">
    vspacer {
        height: 50px;
    }
</style>