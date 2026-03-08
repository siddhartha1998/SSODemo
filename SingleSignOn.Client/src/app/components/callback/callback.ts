import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-callback',
  standalone: true,
  templateUrl: './callback.html',
  styleUrls: ['./callback.css']
})
export class CallbackComponent implements OnInit {
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private authService: AuthService
  ) { }

  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      const code = params['code'];
      console.log('Received auth code:', code);
      if (code) {
        console.log('Exchanging code for token...');
        this.authService.handleCallback(code).subscribe({
          next: (data) => {
            console.log('Token exchange success! Data:', data);
            this.authService.setUser(data);
            console.log('Navigating to home...');
            this.router.navigate(['/home']);
          },
          error: (err) => {
            console.error('Token exchange failed miserably:', err);
            this.router.navigate(['/login']);
          }
        });
      } else {
        // Fallback for cookie-based session (if OIDC exchange was skipped)
        this.authService.checkAuth();
        setTimeout(() => this.router.navigate(['/home']), 1000);
      }
    });
  }
}
