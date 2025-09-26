import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { debounceTime } from 'rxjs/operators';

declare global { interface Window { __API_BASE__?: string } }

interface Weather { city: string; temp: number; }

@Component({
  selector: 'app-root',
  standalone: true,
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})



export class AppComponent {

  apiBase = new URL(window.__API_BASE__ ?? '/api', window.location.origin);

  title = 'Angular 19 + .NET 9 (Option A: Dual LB)';
  weather = signal<{city:string,temp:number}[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  // // apiBase = window.__API_BASE__ ?? 'http://BACKEND_EXTERNAL_IP:8080';
  

  // async loadWeather(){
  //   this.loading.set(true);
  //   this.error.set(null);
  //   try {
  //     // const res = await fetch(`${this.apiBase}/api/weather`);
  //     const res = await fetch(`${this.apiBase}/weather`);
  //     // const res = await fetch(`/api/weather`);
  //     if(!res.ok) throw new Error(`HTTP ${res.status}`);
  //     this.weather.set(await res.json());
  //   } catch(e:any){
  //     this.error.set(e.message ?? 'Failed');
  //   } finally {
  //     this.loading.set(false);
  //   }
  // }

  private http = inject(HttpClient);
  
  // show spinner at least this long
  private readonly minSpinnerMs = 500;

  async loadWeather() {

    this.loading.set(true);
    this.error.set(null);
    const started = performance.now();
    
    try {      
      // this.http.get<{ city: string; temp: number }[]>('weather')      
      // .subscribe({
      //   next: res => {
      //     this.weather.set(res);
      //   },
      //   error: err => {          
      //     this.weather.set([]);
      //   }
      // });

      const data = await firstValueFrom(this.http.get<Weather[]>('weather'));
      this.weather.set(data);
    } catch(e:any){
      this.error.set(e.message ?? 'Failed');
    } finally {
      const elapsed = performance.now() - started;
      const remain = Math.max(0, this.minSpinnerMs - elapsed);
      setTimeout(() => this.loading.set(false), remain);
    }
  }
}