import { Component, inject, signal } from '@angular/core';
import { FormField, email, form, minLength, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Analytics } from '../../../shared/analytics/analytics';
import { serverMessage } from '../../../shared/util/server-message';
import { Auth } from '../auth';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-register',
  styleUrl: './register.scss',
  templateUrl: './register.html',
})
export class Register {
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);
  private readonly analytics = inject(Analytics);

  // The birth date is 'YYYY-MM-DD', as the date input gives it.
  protected readonly form = form(
    signal({ email: '', password: '', firstName: '', lastName: '', birthDate: '', city: '' }),
    (path) => {
      required(path.email, { message: 'Email is required.' });
      email(path.email, { message: 'Enter a valid email address.' });
      required(path.password, { message: 'Password is required.' });
      minLength(path.password, 6, { message: 'Password must be at least 6 characters.' });
      required(path.firstName, { message: 'First name is required.' });
      required(path.lastName, { message: 'Last name is required.' });
      required(path.birthDate, { message: 'Birth date is required.' });
      required(path.city, { message: 'City is required.' });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.auth.register(this.form().value());
      // The server confirmed the registration and the user is already signed in, so the event
      // carries the role 'explorer'. It is recorded before the navigation away from this page.
      this.analytics.record('user_registered', {});
      await this.router.navigate(['/']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Registration failed. Please try again.'));
    } finally {
      this.pending.set(false);
    }
  }
}
