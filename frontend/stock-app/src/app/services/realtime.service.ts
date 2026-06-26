import { Injectable, NgZone } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from '../../environments/environment';
import { Subject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class RealtimeService {
  private hub?: signalR.HubConnection;
  public tick$ = new Subject<any>();
  public candle$ = new Subject<any>();

  constructor(private zone: NgZone) {}

  connect() {
    if (this.hub) return;
    this.hub = new signalR.HubConnectionBuilder()
      .withUrl(environment.hubUrl)
      .withAutomaticReconnect()
      .build();

    this.hub.on('priceTick', (msg) => this.zone.run(() => this.tick$.next(msg)));
    this.hub.on('candleUpdate', (msg) => this.zone.run(() => this.candle$.next(msg)));

    this.hub.start();
  }

  async joinSymbol(symbol: string) {
    this.connect();
    await this.hub!.invoke('JoinSymbol', symbol);
  }

  async leaveSymbol(symbol: string) {
    if (!this.hub) return;
    await this.hub.invoke('LeaveSymbol', symbol);
  }
}
