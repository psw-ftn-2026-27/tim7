import { Component, input, output } from '@angular/core';
import { PromotionSuggestionDto } from '../../api/payment-api-types';

@Component({
  selector: 'app-promotion-suggestion',
  styleUrl: './promotion-suggestion.scss',
  templateUrl: './promotion-suggestion.html',
})
export class PromotionSuggestion {
  readonly suggestion = input.required<PromotionSuggestionDto>();
  readonly pending = input(false);

  // The ids of the products the author sees in the suggestion.
  readonly accepted = output<string[]>();

  protected accept(): void {
    this.accepted.emit(this.suggestion().suggestedProducts.map((product) => product.entityId));
  }
}
