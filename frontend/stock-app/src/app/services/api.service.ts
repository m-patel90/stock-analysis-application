import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  getWatchlist() {
    return this.http.get<any[]>(`${environment.apiBaseUrl}/api/watchlist`);
  }
  addWatch(symbol: string) {
    return this.http.post<any>(`${environment.apiBaseUrl}/api/watchlist`, { symbol });
  }
  removeWatch(symbol: string) {
    return this.http.delete(`${environment.apiBaseUrl}/api/watchlist/${symbol}`);
  }
  getPrices(symbol: string, range: string) {
    return this.http.get<any>(`${environment.apiBaseUrl}/api/stocks/${symbol}/prices`, { params: { range } });
  }
  getFundamentals(symbol: string) {
    return this.http.get<any[]>(`${environment.apiBaseUrl}/api/stocks/${symbol}/fundamentals`);
  }
  refresh(symbol: string) {
    return this.http.post(`${environment.apiBaseUrl}/api/stocks/${symbol}/refresh`, {});
  }
  upload(symbol: string, fileType: string, file: File) {
    const form = new FormData();
    form.append('symbol', symbol);
    form.append('fileType', fileType);
    form.append('file', file);
    return this.http.post<any>(`${environment.apiBaseUrl}/api/fundamentals/upload`, form);
  }
}
