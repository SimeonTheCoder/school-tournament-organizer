<script lang="ts">
	import type { User } from "#lib/shared.svelte.ts";
	import { onMount } from "svelte";

    const BASE_URL: string = 'http://localhost:5173/proxy?endpoint=';

    let users: User[] = $state([]);

    onMount(async () => {
        users = await fetch(BASE_URL + 'users', {
            credentials: 'include'
        }).then(r => r.json());
    });

    const possibleRoles: string[] = ['Student', 'Teacher', 'Parent', 'Admin'];
</script>

<h1>Users</h1>

<div class="table">
    <div class="row">
        <span class="column-name">Name</span>
        <span class="column-name">Email</span>
        <span class="column-name">Grade</span>
        <span class="column-name">Roles</span>
        <span class="column-name">Edit</span>
    </div>

    {#each users as user, i}
        <div class={{row: true, alternative: i % 2 == 0}}>
            <span>{user.firstName} {user.lastName}{#if user.nickname} ({user.nickname}){/if}</span>
            <span>{user.email}</span>
            <span>{user.grade} {user.class}</span>
            <span>
                {#each possibleRoles as role}
                <button class={{ roleButton: true, active: user.roles.includes(role) }}>{role}</button>
                {/each}
            </span>
            <span>✏️</span>
        </div>
    {/each}
</div>

<style lang="scss">
    .row {
        display: grid;
        align-items: center;
        grid-template-columns: 25% 25% 20% 25% 5%;
        row-gap: 5px;

        border-radius: 20px;

        span {
            padding: 10px;
        }

        .column-name {
            font-weight: bold;
            background: rosybrown;
            color: white;

            &:nth-child(1 of .column-name) {
                padding-left: 20px;
                border-radius: 20px 0px 0px 20px;
            }

            &:nth-last-child(1 of .column-name) {
                padding-right: 20px;
                border-radius: 0px 20px 20px 0px;
            }
        }

        &.alternative {
            background: rgb(255, 248, 245);
        }
    }

    .roleButton {
        border: 0px;
        padding: 10px;
        padding-top: 5px;
        padding-bottom: 5px;
        margin-right: 10px;
        border-radius: 10px;

        &.active {
            background: black;
            color: white;
        }
    }
</style>