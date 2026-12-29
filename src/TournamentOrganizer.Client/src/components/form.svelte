<script lang="ts">
	import type { Field, Select } from "#lib/formTypes.ts";

    type FormProps = {
        fields: (Field | Select)[],
        submitName: string,
        onSubmit: (values: Map<string, any>) => {},
        order: string,
        editMode: boolean,
        formData: Map<string, any> | null
    };
    
    const { fields, order, submitName, onSubmit, editMode, formData = null }: FormProps = $props();

    let values: Map<string, any> = new Map();

    let valueArr: any[] = $derived((() => {
        const arr = [];
        for (let i = 0; i < fields.length; i ++) arr.push(null);

        return arr;
    })());

    $inspect(formData);

    const toAdd = $derived((() => {
        const arr = [];

        let labelCounter = 0;
        let inputCounter = 0;

        for (let i = 0; i < order.length; i ++) {
            if (order[i] == 's' || order[i] == ' ') {
                arr.push({
                    isField: true,
                    type: order[i],
                    field: {name: '', type: '', label: ''},
                    index: 0,
                    value: submitName
                });

                continue;
            }

            const index = (order[i] == 'l') ? labelCounter++ : inputCounter++;

            if (editMode && !fields[index].editModeEnabled) continue;

            if (editMode && formData!.has(fields[index].name))
                valueArr[index] = formData!.get(fields[index].name);

            arr.push({
                type: order[i],
                field: fields[index],
                index: index
            });
        }

        return arr;
    })());

    async function submitForm() {
        for (let i = 0; i < fields.length; i ++) {
            values.set(fields[i].name, valueArr[i]);
        }

        await onSubmit(values);
    };
</script>

<div>
    {#each toAdd as currElement}
        {#if currElement.type == 'l'}
            <label for={currElement.field.name}>{currElement.field.label}</label>
        {:else if currElement.type == 'i'}
            {#if (currElement.field as Field).type != 'checkbox'}
                <input type={(currElement.field as Field).type} name={currElement.field.name} bind:value={valueArr[currElement.index]}/>
            {:else}
                <input type='checkbox' name={currElement.field.name} bind:checked={valueArr[currElement.index]}/>
            {/if}
        {:else if currElement.type == 's'}
            <input type="submit" value={submitName} onclick={submitForm}>
        {:else if currElement.type == 'o'}
            <select name={currElement.field.name} bind:value={valueArr[currElement.index]}>
                {#each (currElement.field as Select).options as option}
                    <option>{option}</option>
                {/each}
            </select>
        {:else if currElement.type == ' '}
            <span class="seperator"></span>
            <br>
        {/if}
    {/each}
</div>

<style lang="scss">
    @import "../styles/form.scss";
    @import "../styles/theme.scss";

    div {
        display: grid;
        width: 50%;
        min-width: 800px;

        grid-gap: size(4);

        grid-template-columns: auto auto;

        border: 1px solid var(--gray-l);
        padding: size(4);
        border-radius: size(3);
        box-shadow: var(--gray-l) 0px 0px 100px 0px;

        background-color: var(--bg-mid-dark);
    }

    .seperator {
        width: calc(200% + size(4));
        border-top: 1px solid var(--gray-l);
        padding: unset;
        margin-bottom: size(4);
    }
</style>