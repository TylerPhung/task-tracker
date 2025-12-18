import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatToolbarModule } from '@angular/material/toolbar';
import { TaskListComponent } from './task-list/task-list.component';
import { TaskFormComponent } from './task-form/task-form.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, MatToolbarModule, TaskListComponent, TaskFormComponent],
  template: 
    <mat-toolbar color=""primary"">Task Tracker</mat-toolbar>
    <div class=""container""> <task-form></task-form> <task-list></task-list> </div>
  ,
  styles: ['.container { max-width: 800px; margin: 24px auto; }']
})
export class AppComponent { }
