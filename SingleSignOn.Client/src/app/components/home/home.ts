import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home.html',
  styleUrls: ['./home.css']
})
export class HomeComponent implements OnInit {
  secureData: any = null;

  constructor(public authService: AuthService, private router: Router) { }

  ngOnInit() {
    this.authService.user$.subscribe(user => {
      if (user) {
        this.fetchResourceData();
      }
    });
  }

  fetchResourceData() {
    this.authService.getSecureData().subscribe({
      next: (data) => {
        this.secureData = data;
      },
      error: (err) => {
        console.error('Failed to fetch resource data:', err);
      }
    });
  }

  logout() {
    this.authService.logout();
  }

  goToLogin() {
    this.router.navigate(['/login']);
  }
}
