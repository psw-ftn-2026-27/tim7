import { Component, input, output } from '@angular/core';
import { SuggestedUserDto } from '../../api/identity-api-types';

@Component({
  selector: 'app-suggested-users',
  styleUrl: './suggested-users.scss',
  templateUrl: './suggested-users.html',
})
export class SuggestedUsers {
  readonly users = input.required<SuggestedUserDto[]>();
  readonly pending = input(false);

  readonly sendRequest = output<string>();

  // An account made before names were asked for has none, so it is shown by its e-mail.
  protected nameOf(user: SuggestedUserDto): string {
    if (user.firstName && user.lastName) {
      return `${user.firstName} ${user.lastName}`;
    }
    return user.email;
  }
}
