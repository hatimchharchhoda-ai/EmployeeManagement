import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { EmployeeDetail } from '../Models/empDetail';

@Injectable({
  providedIn: 'root',
})
export class Employees {
  private baseUrl = 'https://localhost:7072/api/Employee'; 

  constructor(private http: HttpClient) {}

  getAllEmployee(): Observable<EmployeeDetail[]> {
    return this.http.get<EmployeeDetail[]>(`${this.baseUrl}/getAllEmployee`);
  }

  create(data: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/createEmployee`, data);
  }
}