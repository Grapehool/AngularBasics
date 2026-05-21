import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Todo, TodoItem } from '../../services/todo';

@Component({
  selector: 'app-read',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './read.html',
  styleUrl: './read.css'
})
export class Read {

  private todoService = inject(Todo);

  todos = signal<TodoItem[]>([]);

  constructor() {
    this.loadTodos();
  }

  loadTodos() {
    this.todoService.getTodos().subscribe({
      next: data => {
        this.todos.set(data);
      },
      error: err => console.error(err)
    });
  }

  deleteTodo(id: number) {
    this.todoService.deleteTodo(id).subscribe(() => {
      this.loadTodos();
    });
  }
}