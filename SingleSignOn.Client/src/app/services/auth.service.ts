import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7117/api/account';
  private clientId = 'angular-client';
  private clientSecret = 'angular-secret';
  private redirectUri = `${window.location.origin}/callback`;

  private userSubject = new BehaviorSubject<any>(null);
  public user$ = this.userSubject.asObservable();

  constructor(private http: HttpClient, private router: Router) {
    const savedUser = localStorage.getItem('user');
    if (savedUser) {
      this.userSubject.next(JSON.parse(savedUser));
    }
    this.checkAuth();
  }

  checkAuth() {
    const token = localStorage.getItem('access_token');
    if (!token) return;

    this.http.get(`${this.apiUrl}/user`, {
      headers: { 'Authorization': `Bearer ${token}` }
    }).subscribe({
      next: (user) => {
        console.log('User profile fetched:', user);
        this.userSubject.next(user);
        localStorage.setItem('user', JSON.stringify(user));
      },
      error: (err) => {
        console.error('Session verification failed:', err);
        if (err.status === 401) {
          this.logout();
        }
      }
    });
  }

  login(provider: string) {
    // 1. Build the standard OIDC Authorize URL
    const authorizeUrl = `https://localhost:7117/connect/authorize?` +
      `client_id=${this.clientId}&` +
      `redirect_uri=${encodeURIComponent(this.redirectUri)}&` +
      `response_type=code&` +
      `scope=openid%20profile%20email%20api`;

    // 2. Redirect to our backend's external login endpoint, 
    // passing the authorizeUrl as the return point.
    // This makes the flow: Client -> Backend (Google) -> Google -> Backend -> OIDC Authorize -> Client Callback
    window.location.href = `${this.apiUrl}/login/${provider}?returnUrl=${encodeURIComponent(authorizeUrl)}`;
  }

  handleCallback(code: string): Observable<any> {
    const body = new URLSearchParams();
    body.set('grant_type', 'authorization_code');
    body.set('client_id', this.clientId);
    body.set('client_secret', this.clientSecret);
    body.set('code', code);
    body.set('redirect_uri', this.redirectUri);

    return this.http.post(`https://localhost:7117/connect/token`, body.toString(), {
      headers: { 'Content-Type': 'application/x-www-form-urlencoded' }
    });
  }

  setUser(data: any) {
    localStorage.setItem('access_token', data.access_token);
    localStorage.setItem('id_token', data.id_token);
    this.checkAuth();
  }

  logout() {
    localStorage.removeItem('access_token');
    localStorage.removeItem('id_token');
    localStorage.removeItem('user');
    this.userSubject.next(null);
    this.router.navigate(['/login']);
  }

  IsAuthenticated(): boolean {
    return !!this.userSubject.value;
  }

  getSecureData(): Observable<any> {
    const token = localStorage.getItem('access_token');
    return this.http.get(`https://localhost:7118/api/SecureData`, {
      headers: { 'Authorization': `Bearer ${token}` }
    });
  }
}
