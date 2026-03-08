import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { CallbackComponent } from './components/callback/callback';
import { HomeComponent } from './components/home/home';

export const routes: Routes = [
    { path: 'login', component: LoginComponent },
    { path: 'callback', component: CallbackComponent },
    { path: 'home', component: HomeComponent },
    { path: '', redirectTo: '/login', pathMatch: 'full' }
];
