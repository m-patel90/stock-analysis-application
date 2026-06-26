import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-watchlist',
  templateUrl: './watchlist.component.html',
  styleUrls: ['./watchlist.component.scss']
})
export class WatchlistComponent implements OnInit {
  items: any[] = [];
  newSymbol = '';

  constructor(private api: ApiService, private router: Router) {}

  ngOnInit() {
    this.load();
  }

  load() {
    this.api.getWatchlist().subscribe(items => this.items = items);
  }

  add() {
    const sym = this.newSymbol.trim();
    if (!sym) return;
    this.api.addWatch(sym).subscribe(() => {
      this.newSymbol = '';
      this.load();
    });
  }

  remove(symbol: string) {
    this.api.removeWatch(symbol).subscribe(() => this.load());
  }

  open(symbol: string) {
    this.router.navigate(['/stocks', symbol]);
  }
}
