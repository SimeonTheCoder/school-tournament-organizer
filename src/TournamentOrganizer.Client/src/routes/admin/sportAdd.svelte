<script lang="ts">
	import type { SportDTO } from "#lib/dtos.ts";
	import { text } from "#lib/formTypes.ts";
	import { errorNotification, successNotification } from "#lib/notification.ts";
	import { killOverlay } from "#lib/overlay.ts";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import Form from "../../components/form.svelte";

    let { mode, sportId, close } = $props();

    async function submit(values: Map<string, any>) {
        const body: SportDTO = {
            name: values.get('name')! as string,
            scoringType: values.get('scoringType')! as string,
        };

        if (mode == 'create') {
            const response = await fetch(BASE_URL + 'sports/add', {
                method: 'POST',
                body: JSON.stringify(body),
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': BASE_URL
                }
            });

            if (response.status == 201) {
                successNotification('Sport created!');
            } else {
                errorNotification('Something went wrong.');
            }
        } else if (mode == 'edit') {
            const response = await fetch(BASE_URL + 'sports/' + sportId + '/edit', {
                method: 'PUT',
                body: JSON.stringify(body),
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': BASE_URL
                }
            });

            if (response.status == 200) {
                successNotification('Sport edited!');
            } else {
                errorNotification('Something went wrong.');
            }
        }

        close();
    }
</script>

<Form fields={[
    text('name', 'Sport Name'),
    {name: 'scoringType', label: 'Scoring Type', options: ['PointByPoint', 'Tennis']},
]} order='lilos' submitName='Add Sport' onSubmit={submit}></Form>