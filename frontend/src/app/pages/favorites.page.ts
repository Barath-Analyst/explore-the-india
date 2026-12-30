import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PlaceSummary, PlacesService } from '../core/api';

@Component({
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <main class="wrap favourites-page"><span class="eyebrow">YOUR PERSONAL LITTLE LIST</span><h1>Places to <em>come back to.</em></h1><p class="lede">A few lovely ideas, saved for whenever the time feels right.</p><p class="error" *ngIf="error()">{{ error() }}</p><div class="cards" *ngIf="places().length; else empty"><article class="card" *ngFor="let place of places()"><a [routerLink]="['/places', place.placeId]" class="photo"><img [src]="place.imageUrl || fallback" [alt]="place.name"><span>↗</span></a><div class="body"><div class="title-line"><h2>{{ place.name }}</h2><span>★ {{ place.averageRating ? (place.averageRating | number:'1.1-1') : 'New' }}</span></div><p>{{ place.bestTimeToVisit }} · ₹ {{ place.entryFeeInr | number:'1.0-0' }} entry</p><div class="actions"><a [routerLink]="['/places', place.placeId]">See the details ↗</a><button type="button" (click)="remove(place.placeId)" [disabled]="removing() === place.placeId">{{ removing() === place.placeId ? 'Removing…' : 'Remove ♥' }}</button></div></div></article></div><ng-template #empty><section class="empty"><div>♡</div><h2>Your list is still a blank page.</h2><p>That's the nice thing about a blank page—anything could go on it.</p><a routerLink="/places">Find a place to save ↗</a></section></ng-template></main>
  `,
  styles: [`
    :host{display:block}.wrap{width:min(1060px,calc(100% - 48px));margin:auto}.favourites-page{padding:67px 0 100px;min-height:65vh}.eyebrow{color:#688ca2;font-size:9px;letter-spacing:.17em;font-weight:800}.favourites-page h1{font:700 clamp(37px,5vw,53px)/1 'Plus Jakarta Sans';letter-spacing:-.065em;color:#1e3e55;margin:15px 0 11px}.favourites-page h1 em{font-style:normal;background:linear-gradient(100deg,#3a86ff,#00b4d8);background-clip:text;color:transparent}.lede{font-size:12px;color:#8495a2}.cards{display:grid;grid-template-columns:repeat(3,1fr);gap:16px;margin-top:28px}.card{background:white;padding:9px;border:1px solid #e2edf2;border-radius:12px}.photo{height:180px;display:block;position:relative;overflow:hidden;border-radius:8px}.photo img{width:100%;height:100%;object-fit:cover;transition:transform .4s}.photo:hover img{transform:scale(1.05)}.photo span{position:absolute;right:10px;top:10px;width:28px;height:28px;border-radius:50%;background:#ffffffed;color:#327cc5;display:grid;place-items:center}.body{padding:12px 6px 7px}.title-line{display:flex;justify-content:space-between;align-items:center;gap:8px}.title-line h2{font:700 14px 'Plus Jakarta Sans';color:#254259;margin:0}.title-line span{font-size:9px;color:#d4a143;font-weight:800}.body>p{font-size:9px;color:#8c9aa5;margin:7px 0 13px}.actions{display:flex;justify-content:space-between;border-top:1px solid #edf2f5;padding-top:10px;align-items:center}.actions a,.actions button{font:700 9px 'Inter';color:#327fc2;text-decoration:none}.actions button{border:0;background:none;color:#9a6c72;cursor:pointer}.empty{text-align:center;padding:67px 20px;background:#fff;border:1px dashed #ccdae4;border-radius:14px;margin-top:29px}.empty>div{font-size:38px;color:#54a2d7}.empty h2{font:700 21px 'Plus Jakarta Sans';color:#2c4c62;margin:11px 0 8px}.empty p{font-size:11px;color:#8797a4}.empty a{display:inline-block;margin-top:11px;background:#3a86ff;color:white;border-radius:7px;padding:11px 14px;text-decoration:none;font-size:10px;font-weight:700}.error{color:#a53e3e}@media(max-width:760px){.cards{grid-template-columns:repeat(2,1fr)}}@media(max-width:540px){.wrap{width:calc(100% - 32px)}.favourites-page{padding-top:44px}.cards{grid-template-columns:1fr}.photo{height:215px}}
  `]
})
export class FavouritesPage implements OnInit {
  private readonly api = inject(PlacesService);
  readonly places = signal<PlaceSummary[]>([]);
  readonly removing = signal(0);
  readonly error = signal('');
  readonly fallback = 'https://images.unsplash.com/photo-1548013146-72479768bada?auto=format&fit=crop&w=1000&q=80';
  ngOnInit(): void { this.load(); }
  load(): void { this.api.getFavourites().subscribe({ next: items => { this.places.set(items); this.error.set(''); }, error: () => this.error.set('Could not load your favourites. Please try again.') }); }
  remove(id: number): void { this.removing.set(id); this.api.removeFavourite(id).subscribe({ next: () => { this.places.update(items => items.filter(item => item.placeId !== id)); this.removing.set(0); }, error: () => { this.error.set('Could not remove that place. Please try again.'); this.removing.set(0); } }); }
}
