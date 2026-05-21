import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { Todo } from '../../services/todo';

@Component({
  selector: 'app-create',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './create.html'
})
export class Create {

  private todoService = inject(Todo);
  private router = inject(Router);

  title = '';

  createTodo() {

    const todo = {
      id: 0,
      title: this.title
    };

    this.todoService.addTodo(todo).subscribe(() => {
      this.router.navigateByUrl('/', { replaceUrl: true });
    });
  }
}