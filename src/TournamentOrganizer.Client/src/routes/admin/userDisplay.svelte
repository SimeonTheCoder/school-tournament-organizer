<script lang="ts">
	import type { User } from "#lib/types.ts";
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
    @import "./styles/table.scss";
</style>