<script lang="ts">
	import type { User } from "#lib/types.ts";
	import { onMount } from "svelte";
	import UserCreate from "./userCreate.svelte";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import RequestOverlay from "../../components/requestOverlay.svelte";
	import Closable from "../../components/closable.svelte";
	import { killOverlay } from "#lib/overlay.ts";

    let users: User[] = $state([]);
    
    let editMode: boolean = $state(false);
    let editId: string = $state('');

    let createMode: boolean = $state(false);

    async function fetchUsers() {
        users = await fetch(BASE_URL + 'users', {
            credentials: 'include'
        }).then(r => r.json());

        editMode = false;
        editId = '';
    }

    onMount(async () => {
        await fetchUsers();
    });

    const possibleRoles: string[] = ['Student', 'Teacher', 'Parent', 'Admin'];

    async function closeEdit() {
        editMode = false;
        editId = '';
        
        killOverlay();

        await fetchUsers();
    }

    async function closeCreate() {
        createMode = false;
        killOverlay();

        await fetchUsers();
    }

    function requestUserEdit(id: string) {
        editMode = true;
        editId = id;
    }
</script>

<h1>Users</h1>

<button onclick={() => {createMode = true}}>Create User</button>

{#if createMode}
    <RequestOverlay>
        <Closable title="Create User" close={closeCreate}>
            <UserCreate isEditMode={false} userId={null} close={closeCreate}></UserCreate>
        </Closable>
    </RequestOverlay>
{/if}

<br><br>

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
            <button onclick={() => {requestUserEdit(user.id)}}>✏️</button>
            {#if editMode && editId == user.id}
            <RequestOverlay>
                <Closable title="Edit User" close={closeEdit}>
                    <UserCreate isEditMode={true} userId={user.id} close={closeEdit}></UserCreate>
                </Closable>
            </RequestOverlay>
            {/if}
        </div>
    {/each}
</div>

<style lang="scss">
    @import "./styles/table.scss";
</style>