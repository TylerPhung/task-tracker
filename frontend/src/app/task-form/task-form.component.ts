import { Component } from '@angular/core';
import { FormControl, Validators } from '@angular/forms';
import { TaskService } from '../task.service';

@Component({
  selector: 'task-form',
  standalone: true,
  template: <div><input [formControl]=""title""><button (click)=""submit()"">Add</button></div>
})
export class TaskFormComponent {
  title = new FormControl('', [Validators.required]);
  constructor(private taskService: TaskService) {}
  submit(){ if(this.title.valid) this.taskService.addTask(this.title.value).subscribe(); }
}
