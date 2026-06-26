import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { AppRoutingModule } from './app-routing.module';
import { WatchlistComponent } from './components/watchlist/watchlist.component';
import { StockDetailComponent } from './components/stock-detail/stock-detail.component';
import { UploadComponent } from './components/upload/upload.component';
import { NgxEchartsModule } from 'ngx-echarts';
import { AppComponent } from './app.component';

@NgModule({
  declarations: [AppComponent, WatchlistComponent, StockDetailComponent, UploadComponent],
  imports: [BrowserModule, HttpClientModule, FormsModule, AppRoutingModule, NgxEchartsModule.forRoot({})],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule {}
