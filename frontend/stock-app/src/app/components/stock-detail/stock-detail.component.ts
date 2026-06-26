import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ApiService } from '../../services/api.service';
import { RealtimeService } from '../../services/realtime.service';
import { SMA, EMA, RSI } from 'technicalindicators';

@Component({
  selector: 'app-stock-detail',
  templateUrl: './stock-detail.component.html',
  styleUrls: ['./stock-detail.component.scss']
})
export class StockDetailComponent implements OnInit, OnDestroy {
  symbol = '';
  range = '1d';
  candles: any[] = [];
  lastPrice?: number;
  options: any;
  private tickSub: any;
  private candleSub: any;

  constructor(private route: ActivatedRoute, private api: ApiService, private rt: RealtimeService) {}

  ngOnInit() {
    this.symbol = (this.route.snapshot.paramMap.get('symbol') || '').toUpperCase();
    this.load();
    this.rt.joinSymbol(this.symbol);
    this.tickSub = this.rt.tick$.subscribe(msg => {
      if (msg.symbol === this.symbol) {
        this.lastPrice = msg.price;
      }
    });
    this.candleSub = this.rt.candle$.subscribe(msg => {
      if (msg.symbol === this.symbol) {
        this.candles.push(msg);
        this.updateChart();
      }
    });
  }

  ngOnDestroy() {
    if (this.tickSub) this.tickSub.unsubscribe();
    if (this.candleSub) this.candleSub.unsubscribe();
    this.rt.leaveSymbol(this.symbol);
  }

  load() {
    this.api.getPrices(this.symbol, this.range).subscribe(res => {
      this.candles = res.candles;
      this.lastPrice = res.lastPrice;
      this.updateChart();
    });
  }

  refresh() {
    this.api.refresh(this.symbol).subscribe();
  }

  updateChart() {
    const times = this.candles.map(c => new Date(c.t));
    const prices = this.candles.map(c => Number(c.c));
    const sma = SMA.calculate({ period: 14, values: prices });
    const ema = EMA.calculate({ period: 14, values: prices });
    const rsi = RSI.calculate({ period: 14, values: prices });

    this.options = {
      tooltip: { trigger: 'axis' },
      xAxis: { type: 'category', data: times.map(t => t.toISOString()) },
      yAxis: [ { type: 'value' }, { type: 'value' } ],
      series: [
        { name: 'Close', type: 'line', data: prices },
        { name: 'SMA(14)', type: 'line', data: [ ...Array(prices.length - sma.length).fill(null), ...sma ] },
        { name: 'EMA(14)', type: 'line', data: [ ...Array(prices.length - ema.length).fill(null), ...ema ] },
        { name: 'RSI(14)', type: 'line', yAxisIndex: 1, data: [ ...Array(prices.length - rsi.length).fill(null), ...rsi ] }
      ]
    };
  }
}
