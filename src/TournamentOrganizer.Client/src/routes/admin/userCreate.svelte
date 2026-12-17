<script lang="ts">
	import { checkbox, email, password, text } from "#lib/formTypes.ts";
    import type { RegisterDTO } from "#lib/dtos.ts";
	import Form from "../../components/form.svelte";

    const BASE_URL: string = 'http://localhost:5173/proxy';
    const ROLES: string[] = ['Student', 'Teacher', 'Parent', 'Admin'];

    type UserCreateProps = {
        mode: 'create' | 'edit',
        userId: string | null
    };

    let { mode, userId }: UserCreateProps = $props();

    async function submit(values: Map<string, any>) {
        const currRoles = [];

        for (let role of ROLES) {
            if (values.get('is' + role)! as boolean) currRoles.push(role);
        }

        const body: RegisterDTO = {
            email: values.get('email')!,
            password: values.get('password')!,
            repeatPassword: values.get('repeatPassword')!,
            firstName: values.get('firstName')!,
            lastName: values.get('lastName')!,
            nickname: !values.get('nickname') ? null : values.get('nickname')!,
            roles: currRoles,
            grade: !values.get('grade') ? null : values.get('grade')! as number,
            class: !values.get('class') ? null : values.get('class')! as string
        };

        console.log(body);

        if (mode == 'create') {
            const response = await fetch(BASE_URL + '?endpoint=auth/create', {
                method: 'POST',
                body: JSON.stringify(body),
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': BASE_URL
                }
            });

            if (response.status == 201) {
                alert('User created!');
            } else {
                alert('Something went wrong.');
            }
        } else if (mode == 'edit') {
            const response = await fetch(BASE_URL + '?endpoint=users/' + userId + '/edit', {
                method: 'PUT',
                body: JSON.stringify(body),
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': BASE_URL
                }
            });

            if (response.status == 200) {
                alert('User edited!');
            } else {
                alert('Something went wrong.');
            }
        }
    }
</script>

<section>
    <h1>{mode == 'create' ? 'Create' : 'Edit'} User</h1>

    <Form fields={[
        text('firstName', 'First Name'),
        text('lastName', 'Last Name'),
        text('nickname', 'Nickname'),
        email(),
        text('grade', 'Grade'),
        text('class', 'Class'),
        password(),
        password('repeatPassword', 'Repeat Password'),
        checkbox('isStudent', 'Has Student Access'),
        checkbox('isTeacher', 'Has Teacher Access'),
        checkbox('isParent', 'Has Parent Access'),
        checkbox('isAdmin', 'Has Admin Access'),
    ]} order='lliili li llii lili lililili s' submitName={(mode == 'create' ? 'Create' : 'Edit') + ' User'} onSubmit={submit}></Form>
</section>