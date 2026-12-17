<script lang="ts">
	import { text } from "#lib/formTypes.ts";
	import Form from "../../components/form.svelte";

    const BASE_URL: string = 'http://localhost:5173/proxy';

    type SportDTO = {
        name: string,
        scoringType: string
    }

    const ROLES: string[] = ['Student', 'Teacher', 'Parent', 'Admin'];

    async function submit(values: Map<string, any>) {
        const currRoles = [];

        for (let role of ROLES) {
            if (values.get('is' + role)! as boolean) currRoles.push(role);
        }

        const body: SportDTO = {
            name: values.get('name')! as string,
            scoringType: values.get('scoringType')! as string,
        };

        console.log(body);

        const response = await fetch(BASE_URL + '?endpoint=sports/add', {
            method: 'POST',
            body: JSON.stringify(body),
            headers: {
                'Content-Type': 'application/json',
                'Access-Control-Allow-Origin': BASE_URL
            }
        });

        if (response.status == 201) {
            alert('Sport created!');
        } else {
            alert('Something went wrong.');
        }
    }
</script>

<h1>Add Sport</h1>

<Form fields={[
    text('name', 'Sport Name'),
    {name: 'scoringType', label: 'Scoring Type', options: ['PointByPoint', 'Tennis']},
]} order='lilos' submitName='Add Sport' onSubmit={submit}></Form>