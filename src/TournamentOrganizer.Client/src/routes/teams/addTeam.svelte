<script lang="ts">
	import type { TeamDTO } from "#lib/dtos.ts";
	import { text } from "#lib/formTypes.ts";
	import { requestNotification } from "#lib/notification.ts";
	import { BASE_URL } from "#lib/shared.svelte.ts";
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
            requestNotification("Team created successfully!", null, 'darkgreen');
        } else {
            requestNotification("Couldn't add team.", 'Something went wrong.', 'darkred');
        }
    }
</script>

<div id="container">
    <div id="aligner">
        <h1>Add Team</h1>
        <button onclick={close}>Cancel</button>
    </div>
    <Form fields={[text('name', 'Name')]} order='lis' submitName='Create Team' onSubmit={submit}></Form>
</div>

<style lang="scss">
    @import "../../styles/form.scss";

    #container {
        background-color: white;
        padding: 20px;
        border-radius: 20px;

        position: relative;
    }

    #aligner {
        display: flex;
        justify-content: space-between;
        align-items: center;

        button {
            max-height: 4ch;
            margin-right: 0px;
        }

        h1 {
            margin-top: 0;
            margin-bottom: 0;
        }

        margin-bottom: 10px;
    }
</style>