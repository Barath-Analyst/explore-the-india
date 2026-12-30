import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/api';

@Component({
  selector: 'app-root',
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet],
  template: `
    <header class="site-header"><div class="nav-shell"><a class="brand" routerLink="/" aria-label="Explore the India home"><span class="brand-mark">✳</span><span>explore <b>the india</b><small>FIND YOUR SOMEWHERE</small></span></a><nav class="main-nav" [class.open]="menuOpen()"><a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{exact:true}" (click)="menuOpen.set(false)">Home</a><a routerLink="/places" routerLinkActive="active" (click)="menuOpen.set(false)">Places</a><a *ngIf="auth.session()?.role === 'User'" routerLink="/favourites" routerLinkActive="active" (click)="menuOpen.set(false)">Favourites</a><a *ngIf="auth.session()?.role === 'Admin'" routerLink="/admin" routerLinkActive="active" (click)="menuOpen.set(false)">Dashboard</a><a class="mobile-account" *ngIf="!auth.session()" routerLink="/login/user" (click)="menuOpen.set(false)">Sign in</a></nav><div class="nav-actions"><span *ngIf="auth.session() as session" class="welcome">Hi, {{ session.username }}</span><button *ngIf="auth.session()" class="logout-button" (click)="logout()">Sign out</button><a *ngIf="!auth.session()" class="nav-cta" routerLink="/login/user">Start exploring <span>↗</span></a><button class="menu-toggle" type="button" (click)="menuOpen.update(value => !value)" [attr.aria-expanded]="menuOpen()" aria-label="Toggle navigation">{{ menuOpen() ? '×' : '☰' }}</button></div></div></header>
    <router-outlet />
    <footer class="site-footer"><div class="footer-main"><div class="footer-about"><a class="footer-brand" routerLink="/"><span>✳</span> explore <b>the india</b></a><p>For the curious, the wanderers, and everyone who has ever taken the long way home.</p><div class="socials"><a href="https://www.instagram.com/" aria-label="Instagram">ig</a><a href="https://www.youtube.com/" aria-label="YouTube">yt</a><a href="https://www.pinterest.com/" aria-label="Pinterest">p</a></div></div><div class="footer-column"><b>EXPLORE</b><a routerLink="/places">All places</a><a routerLink="/places">Find a feeling</a><a routerLink="/">Our story</a></div><div class="footer-column"><b>YOUR JOURNEY</b><a routerLink="/login/user">Sign in</a><a routerLink="/register/user">Join the journey</a><a routerLink="/favourites">Saved places</a></div><div class="footer-note"><span class="footer-sun">✺</span><b>Take the scenic route.</b><small>India will meet you there.</small><a routerLink="/places">Make a little plan ↗</a></div></div><div class="footer-bottom"><span>© {{ year }} Explore the India. Made for the curious.</span><span>Go gently. Leave only good stories.</span></div></footer>
  `,
})
export class App {
  readonly auth = inject(AuthService);
  readonly menuOpen = signal(false);
  readonly year = new Date().getFullYear();
  private readonly router = inject(Router);
  logout(): void { this.auth.logout(); this.menuOpen.set(false); void this.router.navigateByUrl('/'); }
}
