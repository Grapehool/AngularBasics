import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { Todo, TodoItem } from '../../services/todo';

@Component({
  selector: 'app-update',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './update.html'
})
export class Update implements OnInit {

  private todoService = inject(Todo);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  todo: TodoItem = {
    id: 0,
    title: ''
  };

  ngOnInit(): void {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.todoService.getTodoById(id).subscribe(data => {
      this.todo = data;
    });
  }

  updateTodo() {

    this.todoService.updateTodo(this.todo).subscribe(() => {
      this.router.navigate(['/']);
    });
  }
}