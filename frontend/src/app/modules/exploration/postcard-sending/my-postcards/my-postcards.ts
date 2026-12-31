import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MyPostcardDto } from '../../api/exploration-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-my-postcards',
  styleUrl: './my-postcards.scss',
  templateUrl: './my-postcards.html',
})
export class MyPostcards {
  // The tourist's own postcards, newest first.
  protected readonly postcards = httpResource<MyPostcardDto[]>(
    () => '/api/exploration/postcards/mine',
  );
}
