import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../core/api';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <main class="account-layout"><section class="account-art"><a routerLink="/" class="art-brand"><span class="brand-symbol">✳</span> explore <b>the india</b></a><div class="art-copy"><span class="eyebrow">THE WORLD IS A LITTLE BIGGER HERE</span><h1>There’s a place<br>with your name<br><em>on it.</em></h1><p>Find the place. Feel the moment. Keep the story.</p></div><div class="art-image"><img src="https://images.unsplash.com/photo-1564507592333-c60657eea523?auto=format&fit=crop&w=1000&q=85" alt="The Taj Mahal at golden hour"><span>India looks good on you.</span></div><span class="art-loop"></span></section><section class="account-form-side"><div class="account-card"><span class="eyebrow">{{ role === 'Admin' ? 'YOUR CREATOR SPACE' : 'YOUR NEXT STORY STARTS HERE' }}</span><h2>{{ isRegister ? 'Join the journey.' : 'Welcome back.' }}</h2><p class="subhead">{{ isRegister ? 'A whole world of places is waiting.' : 'Your next favourite place is just a sign in away.' }}</p><div class="role-switch"><a [routerLink]="[isRegister ? '/login/user' : '/register/user']" [class.active]="role === 'User'">Traveller</a><a [routerLink]="[isRegister ? '/login/admin' : '/register/admin']" [class.active]="role === 'Admin'">Admin</a></div><form (ngSubmit)="submit()" #accountForm="ngForm"><label *ngIf="isRegister">Username<input name="username" [(ngModel)]="username" required minlength="3" maxlength="50" autocomplete="username" placeholder="Choose a username"></label><label *ngIf="isRegister">Email address<input type="email" name="email" [(ngModel)]="email" required maxlength="254" autocomplete="email" placeholder="you@example.com"></label><label *ngIf="!isRegister">Username<input name="username" [(ngModel)]="username" required autocomplete="username" placeholder="Your username"></label><label>Password<input name="password" [(ngModel)]="password" required minlength="8" maxlength="128" [autocomplete]="isRegister ? 'new-password' : 'current-password'" placeholder="At least 8 characters" type="password"></label><label *ngIf="isRegister">Gender<select name="gender" [(ngModel)]="gender" required><option value="" disabled>Select an option</option><option>Female</option><option>Male</option><option>Other</option><option>Prefer not to say</option></select></label><label *ngIf="isRegister && role === 'Admin'">Admin registration code<input name="adminCode" [(ngModel)]="adminCode" required autocomplete="off" placeholder="Enter your admin code" type="password"></label><div class="error" role="alert" *ngIf="error()">{{ error() }}</div><button type="submit" [disabled]="accountForm.invalid || busy()">{{ busy() ? 'One moment…' : isRegister ? 'Create my account' : 'Sign in' }} <span>↗</span></button></form><p class="switch-mode">{{ isRegister ? 'Already have an account?' : 'New around here?' }} <a [routerLink]="[isRegister ? '/login/' + routeRole : '/register/' + routeRole]">{{ isRegister ? 'Sign in' : 'Create an account' }}</a></p><a class="back-home" routerLink="/">← Back to exploring</a></div></section></main>
  `,
  styles: [`
    :host{display:block}.account-layout{min-height:calc(100vh - 140px);display:grid;grid-template-columns:1fr 1fr;background:#f7fafc}.account-art{min-height:690px;position:relative;overflow:hidden;padding:33px clamp(30px,6vw,80px);background:linear-gradient(145deg,#d8edf5,#b9dce8 62%,#b6e3ed)}.art-brand{position:relative;z-index:2;color:#28506a;font-size:14px;text-decoration:none;letter-spacing:-.04em}.art-brand b{font-weight:800}.brand-symbol{color:#3a86ff;margin-right:7px;font-size:17px}.art-copy{position:relative;z-index:2;margin-top:79px}.eyebrow{color:#4e819a;font-size:9px;letter-spacing:.17em;font-weight:800}.art-copy h1{color:#20445c;font:700 clamp(40px,5vw,61px)/1.04 'Plus Jakarta Sans';letter-spacing:-.065em;margin:16px 0}.art-copy h1 em{font-style:normal;color:#258dcc}.art-copy p{color:#54788b;font-size:12px}.art-image{position:absolute;right:9%;bottom:0;width:57%;height:38%;border-radius:46% 46% 0 0;overflow:hidden;transform:rotate(3deg);box-shadow:0 15px 35px #234c5b2a}.art-image img{width:100%;height:100%;object-fit:cover}.art-image span{position:absolute;left:12px;bottom:13px;color:#fff;font-size:10px;font-weight:700;text-shadow:0 1px 6px #000}.art-loop{position:absolute;right:-100px;bottom:-180px;width:570px;height:430px;border:1px solid #ffffff96;border-radius:50%;transform:rotate(-35deg);box-shadow:0 0 0 28px #ffffff2d,0 0 0 56px #ffffff1c}.account-form-side{display:grid;place-items:center;padding:48px 25px}.account-card{width:min(390px,100%)}.account-card>.eyebrow{font-size:9px;color:#6095b0}.account-card h2{font:700 33px 'Plus Jakarta Sans';letter-spacing:-.06em;color:#1f3f56;margin:11px 0 5px}.subhead{font-size:11px;color:#8a9aa7;margin:0 0 24px}.role-switch{display:flex;background:#eaf1f5;padding:4px;border-radius:8px;margin-bottom:19px}.role-switch a{flex:1;text-align:center;padding:9px;color:#778d9d;text-decoration:none;font-size:10px;font-weight:700;border-radius:6px}.role-switch a.active{background:#fff;color:#3a7dbd;box-shadow:0 2px 6px #193b5014}form{display:grid;gap:13px}form label{display:grid;gap:6px;color:#526f81;font-size:10px;font-weight:700}form input,form select{width:100%;box-sizing:border-box;padding:12px 12px;border-radius:7px;border:1px solid #dce7ed;background:#fff;color:#29475d;font:inherit;font-size:11px;outline:none}form input:focus,form select:focus{border-color:#78b1e9;box-shadow:0 0 0 3px #3a86ff15}form input::placeholder{color:#a5b2bc}form button{border:0;background:#3a86ff;color:#fff;display:flex;justify-content:center;align-items:center;gap:12px;border-radius:8px;padding:13px;font:700 11px 'Inter';box-shadow:0 9px 20px #3a86ff35;cursor:pointer;margin-top:3px}form button:disabled{opacity:.5;cursor:not-allowed}.error{background:#fff0ee;color:#9f3f3a;border-radius:7px;padding:10px;font-size:10px}.switch-mode{text-align:center;color:#8797a2;font-size:10px;margin-top:18px}.switch-mode a{color:#317bc4;text-decoration:none;font-weight:800}.back-home{display:block;text-align:center;color:#8ba0ad;text-decoration:none;font-size:10px;margin-top:22px}@media(max-width:760px){.account-layout{grid-template-columns:1fr}.account-art{min-height:370px;padding:25px 26px}.art-copy{margin-top:45px}.art-copy h1{font-size:43px}.art-image{width:36%;height:55%;right:8%;bottom:-27px}.account-form-side{padding:42px 24px 60px}}@media(max-width:480px){.account-art{min-height:310px}.art-copy{margin-top:37px}.art-copy h1{font-size:38px}.art-image{width:38%;height:42%;right:6%;bottom:-18px}.account-form-side{padding-top:36px}}
  `]
})
export class AccountPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly role: 'Admin' | 'User' = this.route.snapshot.data['role'] === 'Admin' ? 'Admin' : 'User';
  readonly routeRole = this.role.toLowerCase();
  readonly isRegister = this.router.url.startsWith('/register');
  username = '';
  email = '';
  password = '';
  gender = '';
  adminCode = '';

  submit(): void {
    this.error.set('');
    this.busy.set(true);
    const request = this.isRegister
      ? this.auth.register(this.role, { username: this.username.trim(), email: this.email.trim(), password: this.password, gender: this.gender, ...(this.role === 'Admin' ? { adminCode: this.adminCode } : {}) })
      : this.auth.login(this.role, this.username.trim(), this.password);
    request.subscribe({
      next: session => { this.busy.set(false); void this.router.navigateByUrl(session.role === 'Admin' ? '/admin' : '/places'); },
      error: (response: HttpErrorResponse) => {
        const message = response.error?.title as string | undefined;
        this.error.set(message || (response.status === 0 ? 'The API could not be reached. Start the backend and try again.' : response.status === 401 ? (this.isRegister ? 'The registration code was not accepted.' : 'Check your username and password.') : response.status === 409 ? 'That username or email is already in use.' : 'We could not complete your request. Please try again.'));
        this.busy.set(false);
      }
    });
  }
}
