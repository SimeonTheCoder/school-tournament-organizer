<script lang="ts">
	import type { User } from "#lib/types.ts";
	import { onMount } from "svelte";
	import UserCreate from "./userCreate.svelte";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import RequestOverlay from "../../components/requestOverlay.svelte";
	import Closable from "../../components/closable.svelte";
	import { overlay } from "#lib/overlay.ts";

    let users: User[] = $state([]);
    let editing: boolean[] = $state([]);

    onMount(async () => {
        users = await fetch(BASE_URL + 'users', {
            credentials: 'include'
        }).then(r => r.json());

        editing = users.map(u => false);
    });

    const possibleRoles: string[] = ['Student', 'Teacher', 'Parent', 'Admin'];

    function close(id: string) {
        editing[users.indexOf(users.find(u => u.id == id)!)] = false;
        $overlay.children = null;
    }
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
            <button onclick={() => {editing[i] = !editing[i]}}>✏️</button>
            {#if editing[i]}
            <RequestOverlay>
                <Closable title="Edit User" close={() => {close(user.id)}}>
                    <UserCreate mode='edit' userId={user.id}></UserCreate>
                </Closable>
            </RequestOverlay>
            {/if}
        </div>
    {/each}
</div>

<style lang="scss">
    @import "./styles/table.scss";
</style>