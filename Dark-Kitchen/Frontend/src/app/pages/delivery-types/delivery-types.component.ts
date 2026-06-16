import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { DeliveryTypesService } from '../../../core/delivery-types/delivery-types.service';
import { DeliveryTypeResponse } from '../../../core/delivery-types/models';
import { ErrorMessageComponent, SpinnerComponent } from '../../components';

@Component({
  selector: 'app-delivery-types',
  standalone: true,
  imports: [CommonModule, RouterModule, ErrorMessageComponent, SpinnerComponent],
  templateUrl: './delivery-types.component.html',
})
export class DeliveryTypesComponent implements OnInit {
  deliveryTypes: DeliveryTypeResponse[] = [];
  isLoading = false;
  errorMessage: string | null = null;

  constructor(
    private readonly _deliveryTypesService: DeliveryTypesService,
    private readonly _router: Router
  ) {}

  ngOnInit(): void {
    this.loadDeliveryTypes();
  }

  loadDeliveryTypes(): void {
    this.isLoading = true;
    this.errorMessage = null;
    this._deliveryTypesService.getDeliveryTypes().subscribe({
      next: (deliveryTypes) => {
        this.deliveryTypes = deliveryTypes;
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      },
    });
  }

  editDeliveryType(deliveryType: DeliveryTypeResponse): void {
    this._router.navigate(['/delivery-types/edit', deliveryType.id], { state: { deliveryType } });
  }
}
