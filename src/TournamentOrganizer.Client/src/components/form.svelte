<script lang="ts">
	import type { Field, Select } from "#lib/formTypes.ts";

    type FormProps = {
        fields: (Field | Select)[],
        submitName: string,
        onSubmit: (values: Map<string, any>) => {},
        order: string
    };
    
    const { fields, order, submitName, onSubmit }: FormProps = $props();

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
                });

                continue;
            }

            const index = (order[i] == 'l') ? labelCounter++ : inputCounter++;

            arr.push({
                type: order[i],
                field: fields[index],
                index: index
            });
        }

        return arr;
    })());

    let values: Map<string, any> = new Map();

    let valueArr: any[] = $derived((() => {
        const arr = [];
        for (let i = 0; i < fields.length; i ++) arr.push(null);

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
    div {
        display: grid;
        width: 50%;

        grid-gap: 20px;

        grid-template-columns: auto auto;

        border: 1px solid lightgray;
        padding: 20px;
        border-radius: 20px;
        box-shadow: lightgray 0px 0px 100px 0px;
    }

    input, select {
        font-family: 'Sofia Sans';
        font-size: 16px;

        padding-left: 20px;
        padding-right: 20px;

        padding-top: 10px;
        padding-bottom: 10px;

        border-radius: 20px;
        border: 0px;
        background-color: rgb(236, 236, 236);

        &[type="submit"] {
            cursor: pointer;

            &:hover {
                box-shadow: lightgray 0px 5px 20px 0px;
                background-color: coral;
                transition: all 0.2s;
            }

            transition: all 0.2s;
        }

        &[type="checkbox"] {
            width: 20px;
            height: 20px;
        }
    }

    .seperator {
        width: calc(200% + 20px);
        border-top: 1px solid lightgray;
        padding: unset;
        margin-bottom: 20px;
    }
</style>