import { Routes } from '@angular/router';
import { Create } from './crud/create/create';
import { Read } from './crud/read/read';
import { Update } from './crud/update/update';
import { Delete } from './crud/delete/delete';
import { Home } from './home/home';
import { NotFound } from './not-found/not-found';

export const routes: Routes = [
    {
        path: "",
        component: Home
    },
    {
        path: "create",
        component: Create
    },
    {
        path: "read",
        component: Read,
    },
    {
        path: "update/:id",
        component: Update
    },
    {
        path: "delete/:id",
        component: Delete
    },
    {
        path: "**",
        component: NotFound
    }
];
