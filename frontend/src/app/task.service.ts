import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../environments/environment';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private base = environment.apiUrl || '';
  constructor(private http: HttpClient) {}
  getTasks() { return this.http.get<any>(${this.base}/tasks); }
  addTask(title: string) { return this.http.post<any>(${this.base}/tasks, { title }); }
  completeTask(id: number) { return this.http.put<any>(${this.base}/tasks//complete, {}); }
}
