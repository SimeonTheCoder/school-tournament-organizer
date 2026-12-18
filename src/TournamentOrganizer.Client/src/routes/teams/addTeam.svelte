<script lang="ts">
	import type { TeamDTO } from "#lib/dtos.ts";
	import { text } from "#lib/formTypes.ts";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import Form from "../../components/form.svelte";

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

        if (response.status == 201) {
            alert('Team created!');
        } else {
            alert('Something went wrong.');
        }
    }
</script>

<Form fields={[text('name', 'Name')]} order='lis' submitName='Create Team' onSubmit={submit}></Form>