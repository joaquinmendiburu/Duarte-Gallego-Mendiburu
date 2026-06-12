import { inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SessionService } from './session.service';

export function initializeSession(): Promise<void> {
  return firstValueFrom(inject(SessionService).revalidateSession());
}
