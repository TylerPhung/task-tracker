import { Component, OnInit } from '@angular/core';
import { TaskService } from '../task.service';

@Component({
  selector: 'task-list',
  standalone: true,
  template: <div *ngFor=""let t of tasks"">{{t.title}}</div>
})
export class TaskListComponent implements OnInit {
  tasks: any[] = [];
  constructor(private taskService: TaskService) {}
  ngOnInit(){ this.taskService.getTasks().subscribe(r => this.tasks = r.data || []); }
}
