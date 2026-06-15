import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Subscription } from 'rxjs';
import { PromotionsService } from '../../../core/promotions/promotions.service';
import { PromotionResponse } from '../../../core/promotions/models/promotion-response.model';
import { ErrorMessageComponent } from '../../components/error-message/error-message.component';

@Component({
  selector: 'app-manage-promotions',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, ErrorMessageComponent],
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
      includeAll: [false],
    });
  }

  ngOnInit(): void {
    this._includeAllSub = this.filterForm.get('includeAll')!.valueChanges.subscribe((includeAll: boolean) => {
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
    const request = {
      date: includeAll ? undefined : (date?.trim() || undefined),
      productLine: productLine?.trim() || undefined,
      productCode: productCode?.trim() || undefined,
      includeAll: !!includeAll,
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
