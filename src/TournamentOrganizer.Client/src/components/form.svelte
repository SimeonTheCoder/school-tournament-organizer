<script lang="ts">
	import type { Field } from "#lib/formTypes.ts";

    type FormProps = {
        fields: Field[],
        submitName: string,
        onSubmit: (values: Map<string, string | null>) => {},
        order: string
    };
    
    const { fields, order, submitName, onSubmit }: FormProps = $props();

    const toAdd = $derived((() => {
        const arr = [];

        let labelCounter = 0;
        let inputCounter = 0;

        for (let i = 0; i < order.length; i ++) {
            if (order[i] == 's') {
                arr.push({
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

    let values: Map<string, string | null> = new Map();

    let valueArr: (string | null)[] = $derived((() => {
        const arr = [];
        for (let i = 0; i < fields.length; i ++) arr.push(null);

        return arr;
    })());    

    async function submitForm() {
        console.log('SUBMITTING!!!');
        console.log(valueArr);
        console.log(fields);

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
            <input type={currElement.field.type} name={currElement.field.name} bind:value={valueArr[currElement.index]}/>
        {:else if currElement.type == 's'}
            <input type="submit" value={submitName} onclick={submitForm}>
        {/if}
    {/each}
</div>

<style lang="scss">
    div {
        display: grid;
        width: 50%;

        grid-gap: 20px;

        grid-template-columns: auto auto;
    }

    input {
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
                box-shadow: black 0px 0px 20px 0px;
                transition: all 0.2s;
            }

            transition: all 0.2s;
        }
    }
</style>