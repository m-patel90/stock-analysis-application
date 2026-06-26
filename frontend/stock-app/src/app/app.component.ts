import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `<nav class="nav">
  <a routerLink="/">Watchlist</a> |
  <a routerLink="/upload">Upload</a>
</nav>
<router-outlet></router-outlet>`,
  styles: [`.nav { padding: 10px; } a { margin-right: 10px; }`]
})
export class AppComponent {}
