import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Subscription } from 'rxjs';
import { PromotionResponse } from '../../../core/promotions/models';
import { PromotionsService } from '../../../core/promotions/promotions.service';
import { ErrorMessageComponent, SpinnerComponent } from '../../components';

@Component({
  selector: 'app-manage-promotions',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent, SpinnerComponent],
  templateUrl: './manage-promotions.component.html',
})
export class ManagePromotionsComponent implements OnInit, OnDestroy {
  promotions: PromotionResponse[] = [];
  isLoading = false;
  errorMessage: string | null = null;
  filterForm: FormGroup;
  private _includeAllSub?: Subscription;

  constructor(
    private readonly _promotionsService: PromotionsService,
    private readonly _router: Router,
    private readonly _fb: FormBuilder
  ) {
    this.filterForm = this._fb.group({
      date: [''],
      productLine: [''],
      productCode: [''],
      includeAll: ['false'],
    });
  }

  ngOnInit(): void {
    this._includeAllSub = this.filterForm.get('includeAll')!.valueChanges.subscribe((value: string) => {
      const includeAll = value === 'true';
      const dateControl = this.filterForm.get('date')!;
      if (includeAll) {
        dateControl.reset({ value: '', disabled: true });
      } else {
        dateControl.enable();
      }
    });
    this.loadPromotions();
  }

  ngOnDestroy(): void {
    this._includeAllSub?.unsubscribe();
  }

  loadPromotions(): void {
    this.isLoading = true;
    this.errorMessage = null;
    const { date, productLine, productCode, includeAll } = this.filterForm.getRawValue();
    const includeAllValue = includeAll === 'true';
    const request = {
      date: includeAllValue ? undefined : (date?.trim() || undefined),
      productLine: productLine?.trim() || undefined,
      productCode: productCode?.trim() || undefined,
      includeAll: includeAllValue,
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

  editPromotion(promotion: PromotionResponse): void {
    this._router.navigate(['/promotions/manage/edit', promotion.id], { state: { promotion } });
  }
}
