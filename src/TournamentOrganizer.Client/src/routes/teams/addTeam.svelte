<script lang="ts">
	import type { TeamDTO } from "#lib/dtos.ts";
	import { text } from "#lib/formTypes.ts";
	import { errorNotification, requestNotification, successNotification } from "#lib/notification.ts";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import Closable from "../../components/closable.svelte";
	import Form from "../../components/form.svelte";

    let { close } = $props();

    async function submit(values: Map<string, any>) {
        const body: TeamDTO = {
            name: values.get('name')! as string
        };

        const response = await fetch(BASE_URL + 'teams/add', {
            method: 'POST',
            body: JSON.stringify(body),
            headers: {
                'Content-Type': 'application/json',
                'Access-Control-Allow-Origin': BASE_URL
            }
        });

        close();

        if (response.status == 201) {
            successNotification("Team created successfully!");
        } else {
            errorNotification("Couldn't add team.", 'Something went wrong.');
        }
    }
</script>

<Closable title="Add Team" close={close}>
    <Form fields={[text('name', 'Name')]} order='lis' submitName='Create Team' onSubmit={submit}></Form>
</Closable>