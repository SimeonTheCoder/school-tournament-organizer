<script lang="ts">
	import { checkbox, date, number, text } from "#lib/formTypes.ts";
	import { onMount } from "svelte";
	import Form from "../../components/form.svelte";
	import type { SportResponseDTO, TournamentCreateDTO } from "#lib/dtos.ts";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import { errorNotification, successNotification } from "#lib/notification.ts";

    let sports: SportResponseDTO[] = $state([]);

    async function fetchSports() {
        sports = await fetch(BASE_URL + 'sports').then(r => r.json());
    }

    onMount(async () => {
        await fetchSports();
    })

    async function submit(values: Map<string, any>) {
        const body: TournamentCreateDTO = {
            title: values.get('title')! as string,
            sportId: sports.find(s => s.name == values.get('sport')! as string)!.id,
            tournamentFormat: values.get('tournamentFormat')! as string,
            start: values.get('start') as Date,
            end: values.get('end') as Date,
            capacity: values.get('capacity') as number,
            public: values.get('public')! as boolean
        };

        const response = await fetch(BASE_URL + 'tournaments/add', {
            method: 'POST',
            body: JSON.stringify(body),
            headers: {
                'Content-Type': 'application/json',
                'Access-Control-Allow-Origin': BASE_URL
            }
        });

        if (response.status == 201) {
            successNotification('Tournament created!');
        } else {
            errorNotification('Something went wrong.');
        }
    }
</script>

<h1>Add Tournament</h1>

<Form editMode={false} fields={[
    text('title', 'Title'),
    {name: 'sport', label: 'Sport', options: sports.map(s => s.name), value: null, editModeEnabled: true},
    {name: 'tournamentFormat', label: 'Tournament Format', options: [
        'SingleElimination',
        'DoubleElimination',
        'RoundRobin',
        'Swiss',
        'GroupStageElimination',
        'Custom'
    ], value: null, editModeEnabled: true},
    date('start', 'Start'),
    date('end', 'End'),
    number('capacity', 'Capacity'),
    checkbox('public', 'Is Public')
]} order='lilolo llii lilis' submitName='Add Tournament' onSubmit={submit}></Form>