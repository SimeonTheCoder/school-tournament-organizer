<script lang="ts">
	import { checkbox, email, password, text } from "#lib/formTypes.ts";
    import type { RegisterDTO } from "#lib/dtos.ts";
	import Form from "../../components/form.svelte";
	import { BASE_URL } from "#lib/shared.svelte.ts";
	import { errorNotification, successNotification } from "#lib/notification.ts";
	import type { User } from "#lib/types.ts";

    const ROLES: string[] = ['Student', 'Teacher', 'Parent', 'Admin'];

    type UserCreateProps = {
        isEditMode: boolean,
        userId: string | null,
        close: () => void
    };

    let { isEditMode, userId, close }: UserCreateProps = $props();

    let formDataEditMode = $derived((async () => {
        if (!isEditMode) return null;

        const user: User = await fetch(BASE_URL + 'users/' + userId).then(r => r.json());
        const data = new Map<string, any>();

        for (let key in user)
            data.set(key, (user as any)[key]);

        data.set('isStudent', user.roles.includes('Student'));
        data.set('isTeacher', user.roles.includes('Teacher'));
        data.set('isAdmin', user.roles.includes('Admin'));
        data.set('isParent', user.roles.includes('Parent'));

        return data;
    })());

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

        if (!isEditMode) {
            const response = await fetch(BASE_URL + 'auth/create', {
                method: 'POST',
                body: JSON.stringify(body),
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': BASE_URL
                }
            });

            if (response.status == 201) {
                successNotification('User created!');
            } else {
                errorNotification('Something went wrong.');
            }
        } else {
            const response = await fetch(BASE_URL + 'users/' + userId + '/edit', {
                method: 'PUT',
                body: JSON.stringify(body),
                headers: {
                    'Content-Type': 'application/json',
                    'Access-Control-Allow-Origin': BASE_URL
                }
            });

            if (response.status == 200) {
                successNotification('User edited!');
            } else {
                errorNotification('Something went wrong.');
            }
        }

        close();
    }
</script>

<section>
    {#await formDataEditMode then formDataEditMode}
    <Form editMode={isEditMode} fields={[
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
    ]}
    order='lliili li llii lili lililili s'
    submitName={(!isEditMode ? 'Create' : 'Edit') + ' User'}
    formData={formDataEditMode}
    onSubmit={submit}>
    </Form>
    {/await}
</section>