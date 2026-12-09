import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, max, min, required, validate } from '@angular/forms/signals';
import { serverMessage } from '../../../../shared/util/server-message';
import { DiscountDto, DiscountInputDto, ProductForSaleDto } from '../../api/payment-api-types';
import { DiscountManagement } from '../discount-management';

interface DiscountFormModel {
  products: { entityId: string; name: string; selected: boolean }[];
  percentage: number | null;
  start: string;
  end: string;
}

@Component({
  imports: [FormField],
  selector: 'app-my-discounts',
  templateUrl: './my-discounts.html',
})
export class MyDiscounts {
  private readonly discountManagement = inject(DiscountManagement);

  protected readonly discounts = httpResource<DiscountDto[]>(() => '/api/payment/discounts/mine');
  protected readonly productsForSale = httpResource<ProductForSaleDto[]>(
    () => '/api/payment/discounts/products-for-sale',
  );

  protected readonly pending = signal(false);
  // The error of a delete or an early end, shown above the list.
  protected readonly listError = signal<string | null>(null);
  // The error of a create or a change, shown above the form.
  protected readonly formError = signal<string | null>(null);

  protected readonly formOpen = signal(false);
  // The discount being changed; null while the form creates a new one.
  protected readonly editingId = signal<string | null>(null);

  private readonly model = signal<DiscountFormModel>({
    products: [],
    percentage: null,
    start: '',
    end: '',
  });

  protected readonly form = form(this.model, (path) => {
    required(path.percentage, { message: 'Percentage is required.' });
    min(path.percentage, 1, { message: 'Percentage must be at least 1.' });
    max(path.percentage, 99, { message: 'Percentage must be at most 99.' });
    validate(path.percentage, ({ value }) =>
      value() === null || Number.isInteger(value())
        ? null
        : { kind: 'integer', message: 'Percentage must be a whole number.' },
    );
    required(path.start, { message: 'Start date is required.' });
    required(path.end, { message: 'End date is required.' });
  });

  protected readonly hasProduct = computed(() =>
    this.model().products.some((product) => product.selected),
  );

  protected openCreate(): void {
    this.openForm(null, [], null, '', '');
  }

  protected openChange(discount: DiscountDto): void {
    this.openForm(
      discount.id,
      discount.products.map((product) => product.entityId),
      discount.percentage,
      this.dayOf(new Date(discount.start)),
      this.dayOf(this.lastDayOf(discount.end)),
    );
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const model = this.model();
    if (model.percentage === null) {
      return;
    }
    const dto: DiscountInputDto = {
      productIds: model.products
        .filter((product) => product.selected)
        .map((product) => product.entityId),
      percentage: model.percentage,
      start: this.startOf(model.start),
      end: this.endOf(model.end),
    };
    const discountId = this.editingId();
    this.pending.set(true);
    this.formError.set(null);
    try {
      if (discountId === null) {
        await this.discountManagement.create(dto);
      } else {
        await this.discountManagement.change(discountId, dto);
      }
      this.formOpen.set(false);
      this.discounts.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Could not save the discount.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async delete(discountId: string): Promise<void> {
    this.pending.set(true);
    this.listError.set(null);
    try {
      await this.discountManagement.delete(discountId);
    } catch (failure) {
      this.listError.set(serverMessage(failure, 'Could not delete the discount.'));
    } finally {
      this.discounts.reload();
      this.pending.set(false);
    }
  }

  protected async endEarly(discountId: string): Promise<void> {
    this.pending.set(true);
    this.listError.set(null);
    try {
      await this.discountManagement.endEarly(discountId);
    } catch (failure) {
      this.listError.set(serverMessage(failure, 'Could not end the discount.'));
    } finally {
      this.discounts.reload();
      this.pending.set(false);
    }
  }

  protected productNames(discount: DiscountDto): string {
    return discount.products.map((product) => product.name).join(', ');
  }

  protected formatDate(value: string): string {
    return new Date(value).toLocaleDateString('en-GB');
  }

  protected formatLastDay(end: string): string {
    return this.lastDayOf(end).toLocaleDateString('en-GB');
  }

  // Lists every product for sale, with the given ones already checked.
  private openForm(
    discountId: string | null,
    selectedIds: string[],
    percentage: number | null,
    start: string,
    end: string,
  ): void {
    this.form().reset({
      products: (this.productsForSale.value() ?? []).map((product) => ({
        entityId: product.entityId,
        name: product.name,
        selected: selectedIds.includes(product.entityId),
      })),
      percentage,
      start,
      end,
    });
    this.editingId.set(discountId);
    this.formError.set(null);
    this.formOpen.set(true);
  }

  // A date input gives a local day; the discount starts at the beginning of that day.
  // The server rejects a start before its current moment, so a discount that starts today
  // starts a minute from now instead, leaving time for the request to reach the server.
  private startOf(day: string): string {
    const start = new Date(`${day}T00:00`);
    const soon = new Date(Date.now() + 60_000);
    if (day === this.dayOf(new Date()) && start < soon) {
      return soon.toISOString();
    }
    return start.toISOString();
  }

  // The chosen local day is the last day of the discount, so it ends when the next day begins.
  private endOf(day: string): string {
    const end = new Date(`${day}T00:00`);
    end.setDate(end.getDate() + 1);
    return end.toISOString();
  }

  // The last day of the discount: the end itself is exclusive, so the day of the moment just before it.
  private lastDayOf(end: string): Date {
    return new Date(new Date(end).getTime() - 1);
  }

  // The local day of a moment in the form a date input uses, for example 2026-12-09.
  private dayOf(moment: Date): string {
    const month = String(moment.getMonth() + 1).padStart(2, '0');
    const day = String(moment.getDate()).padStart(2, '0');
    return `${moment.getFullYear()}-${month}-${day}`;
  }
}
