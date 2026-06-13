import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { PromotionsService } from '../../../core/promotions/promotions.service';
import { PromotionResponse } from '../../../core/promotions/models/promotion-response.model';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

@Component({
  selector: 'app-promotions',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent],
  templateUrl: './promotions.component.html',
})
export class PromotionsComponent implements OnInit {
  promotions: PromotionResponse[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  filterForm: FormGroup;

  constructor(
    private readonly _promotionsService: PromotionsService,
    private readonly _fb: FormBuilder
  ) {
    this.filterForm = this._fb.group({
      date: [''],
      productLine: [''],
      productCode: [''],
    });
  }

  ngOnInit(): void {
    this.loadPromotions();
  }

  loadPromotions(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { date, productLine, productCode } = this.filterForm.value;
    const request = {
      date: date?.trim() || undefined,
      productLine: productLine?.trim() || undefined,
      productCode: productCode?.trim() || undefined,
      includeAll: false,
    };
    this._promotionsService.getPromotions(request).subscribe({
      next: (promotions) => {
        this.promotions = promotions;
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      },
    });
  }

  search(): void {
    this.loadPromotions();
  }

  onKeyEnter(event: KeyboardEvent): void {
    if (event.key === 'Enter') {
      this.search();
    }
  }
}
