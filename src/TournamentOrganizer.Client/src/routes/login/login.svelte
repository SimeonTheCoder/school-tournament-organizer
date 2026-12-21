<script lang="ts">
	import type { LoginDTO } from "#lib/dtos.ts";
    import * as fields from "#lib/formTypes.ts";
	import { requestNotification } from "#lib/notification.ts";
	import { killOverlay } from "#lib/overlay.ts";
    import { BASE_URL, user } from "#lib/shared.svelte.ts";
	import type { User } from "#lib/types.ts";
	import Closable from "../../components/closable.svelte";
	import Form from "../../components/form.svelte";
	import RequestOverlay from "../../components/requestOverlay.svelte";

    let { onClose } = $props();

    let login: boolean = $state(true);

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
        login = false;
        killOverlay(0);
        onClose();
    }

    function closeLogin() {
        login = false;
        killOverlay(0);
        onClose();
    }
</script>

{#if login}
<RequestOverlay layer={0}>
    <Closable title="Login" close={closeLogin}>
        <Form
        fields={[fields.email(), fields.password()]}
        order='lilis'
        submitName="Log In"
        onSubmit={submitForm}
        editMode={false}
        formData={null}>
        </Form>
    </Closable>
</RequestOverlay>
{/if}

<style lang="scss">
    vspacer {
        height: 50px;
    }
</style>