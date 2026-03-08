import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class LoginComponent {
  constructor(private authService: AuthService) { }

  loginWithGoogle() {
    this.authService.login('Google');
  }

  loginWithGitHub() {
    this.authService.login('GitHub');
  }
}
