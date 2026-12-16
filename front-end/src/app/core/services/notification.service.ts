import { Injectable, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private snack = inject(MatSnackBar);
  exibir(mensagem: string): void {
    this.snack.open(mensagem, 'Dispensar', { duration: 5000 });
  }
}
