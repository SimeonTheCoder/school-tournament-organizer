<script lang="ts">
	import type { LoginDTO } from "#lib/dtos.ts";
    import * as fields from "#lib/formTypes.ts";
	import { requestNotification } from "#lib/notification.ts";
    import { BASE_URL, user } from "#lib/shared.svelte.ts";
	import type { User } from "#lib/types.ts";
    import { goto } from "$app/navigation";
	import Form from "../../components/form.svelte";

    async function submitForm(values: Map<string, any>) {
        const body: LoginDTO = {
            email: values.get('email')! as string,
            password: values.get('password')! as string
        };

        const response = await fetch(BASE_URL + 'auth/login', {
            method: 'POST',
            body: JSON.stringify(body),
            headers: {
                'Content-Type': 'application/json',
                'Access-Control-Allow-Origin': BASE_URL
            }
        });

        if (response.status != 200) {
            requestNotification("Login failed", null, "darkred");
            return;
        }

        const responseUser: User = await response.json();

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