import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class PolicyService {
  private baseUrl = 'https://localhost:7072/api/Policy'; 

  constructor(private http: HttpClient) {}

  getAllPolicy(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/getPolicy`);
  }
}