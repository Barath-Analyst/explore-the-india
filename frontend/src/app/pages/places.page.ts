import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { PlaceSummary, PlacesService } from '../core/api';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <main class="wrap listing-page">
      <div class="page-kicker">A LITTLE INSPIRATION <span>✳</span></div>
      <div class="page-head"><div><h1>Places with a <em>story.</em></h1><p>Find a corner of India that feels like it was waiting for you.</p></div><span class="result-count">{{ places().length }} lovely places</span></div>
      <div class="filters"><label class="search-box"><span>⌕</span><input [(ngModel)]="search" (ngModelChange)="load()" placeholder="Try Goa, temples, coast…" aria-label="Search places"><kbd>/</kbd></label><label class="season-select"><span>Best time</span><select [(ngModel)]="season" (ngModelChange)="load()"><option value="">Any season</option><option value="October">October–March</option><option value="November">November–February</option></select></label></div>
      <div class="message error" *ngIf="error()">{{ error() }}</div>
      <div class="cards" *ngIf="places().length; else empty"><a class="place-card" *ngFor="let place of places()" [routerLink]="['/places', place.placeId]"><div class="card-cover"><img [src]="place.imageUrl || fallback" [alt]="place.name" loading="lazy"><span class="season-pill">{{ place.bestTimeToVisit }}</span><span class="card-open">↗</span></div><div class="card-content"><div class="card-title-row"><h2>{{ place.name }}</h2><span class="rating">★ {{ place.averageRating ? (place.averageRating | number:'1.1-1') : 'New' }}</span></div><p>{{ place.description }}</p><div class="card-meta"><span>⌖ India</span><span>₹ {{ place.entryFeeInr | number:'1.0-0' }} entry</span><span>{{ place.reviewCount }} reviews</span></div></div></a></div>
      <ng-template #empty><div class="empty-state"><span class="empty-icon">⌕</span><h2>No places found just yet</h2><p>Try another search or clear the season filter.</p><button type="button" (click)="clear()">Clear filters</button></div></ng-template>
    </main>
  `,
  styles: [`
    :host{display:block}.wrap{width:min(1120px,calc(100% - 48px));margin:auto}.listing-page{padding:68px 0 100px;min-height:65vh}.page-kicker{font-size:10px;letter-spacing:.17em;font-weight:800;color:#6e8ba0}.page-kicker span{color:#00b4d8;font-size:16px;margin-left:5px}.page-head{display:flex;justify-content:space-between;align-items:end;margin-top:14px}.page-head h1{font:700 clamp(40px,5vw,57px)/1 'Plus Jakarta Sans';letter-spacing:-.065em;color:#1c3850;margin:0}.page-head h1 em{font-style:normal;background:linear-gradient(100deg,#3a86ff,#00b4d8);background-clip:text;color:transparent}.page-head p{color:#8393a0;font-size:13px;margin:13px 0 0}.result-count{font-size:10px;color:#788c9a;background:#e5f0f6;padding:9px 12px;border-radius:20px;margin-bottom:4px}.filters{display:flex;gap:12px;margin:29px 0 25px}.search-box,.season-select{height:45px;background:#ffffffc9;border:1px solid #dfebf1;border-radius:8px;display:flex;align-items:center;padding:0 13px;gap:10px}.search-box{flex:1;max-width:520px;color:#3a86ff}.search-box>span{font-size:23px}.search-box input{flex:1;border:0;outline:0;background:none;font:inherit;color:#29465c;font-size:12px;min-width:0}.search-box kbd{font-size:10px;color:#91a2b0;border:1px solid #dce6ed;padding:3px 6px;border-radius:4px}.season-select{gap:14px}.season-select span{font-size:10px;color:#7f92a0}.season-select select{border:0;outline:0;background:transparent;color:#36556c;font:inherit;font-size:11px}.cards{display:grid;grid-template-columns:repeat(3,1fr);gap:17px}.place-card{border:1px solid #e5eef3;background:#ffffffd9;border-radius:13px;padding:9px;text-decoration:none;color:inherit;transition:transform .22s,box-shadow .22s}.place-card:hover{transform:translateY(-4px);box-shadow:0 16px 36px #224c6518}.card-cover{position:relative;height:195px;border-radius:9px;overflow:hidden}.card-cover:after{content:'';position:absolute;inset:40% 0 0;background:linear-gradient(transparent,#051e3180)}.card-cover img{width:100%;height:100%;object-fit:cover;transition:transform .45s}.place-card:hover .card-cover img{transform:scale(1.05)}.season-pill{position:absolute;z-index:1;left:12px;top:12px;background:#fffffff0;color:#3b637b;border-radius:20px;padding:7px 10px;font-size:9px;font-weight:700}.card-open{position:absolute;z-index:1;right:11px;bottom:11px;width:29px;height:29px;display:grid;place-items:center;color:#1d68b4;background:#ffffffeb;border-radius:50%}.card-content{padding:13px 7px 8px}.card-title-row{display:flex;align-items:center;justify-content:space-between;gap:8px}.card-title-row h2{font:700 15px 'Plus Jakarta Sans';color:#254259;margin:0}.rating{white-space:nowrap;color:#dca544;font-size:10px;font-weight:800}.card-content>p{min-height:48px;color:#81909d;font-size:10px;line-height:1.6;margin:9px 0 11px}.card-meta{border-top:1px solid #edf2f5;display:flex;align-items:center;justify-content:space-between;padding-top:10px;color:#8d9ca8;font-size:9px}.message{margin:12px 0;padding:12px;border-radius:8px;font-size:12px}.error{color:#9b3d3d;background:#fff1ef}.empty-state{text-align:center;padding:70px 20px;background:#ffffff99;border:1px dashed #ccdae4;border-radius:15px}.empty-icon{font-size:35px;color:#5f9ed6}.empty-state h2{font:700 20px 'Plus Jakarta Sans';color:#29465c;margin:12px 0 6px}.empty-state p{color:#8494a2;font-size:12px}.empty-state button{border:0;background:#3a86ff;color:white;border-radius:7px;padding:10px 14px;font-weight:700;margin-top:10px;cursor:pointer}@media(max-width:780px){.cards{grid-template-columns:repeat(2,1fr)}}@media(max-width:560px){.wrap{width:calc(100% - 32px)}.listing-page{padding-top:44px}.page-head{display:block}.result-count{display:inline-block;margin-top:17px}.filters{flex-direction:column}.search-box{max-width:none}.season-select{justify-content:space-between}.cards{grid-template-columns:1fr}.card-cover{height:220px}}
  `]
})
export class PlacesPage implements OnInit {
  private readonly api = inject(PlacesService);
  readonly places = signal<PlaceSummary[]>([]);
  readonly error = signal('');
  readonly fallback = 'https://images.unsplash.com/photo-1548013146-72479768bada?auto=format&fit=crop&w=1000&q=80';
  search = '';
  season = '';
  ngOnInit(): void { this.load(); }
  load(): void { this.api.getPlaces(this.search, this.season).subscribe({ next: items => { this.places.set(items); this.error.set(''); }, error: () => this.error.set('Could not load places. Please check that the API is running.') }); }
  clear(): void { this.search = ''; this.season = ''; this.load(); }
}
