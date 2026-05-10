import { Injectable } from '@angular/core';
import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandler,
  HttpInterceptor,
  HttpRequest
} from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';

@Injectable()
export class HttpErrorInterceptor implements HttpInterceptor {
  intercept(req: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    return next.handle(req).pipe(
      catchError((error: unknown) => {
        if (error instanceof HttpErrorResponse) {
          const status = error.status || 0;
          const message = error.message || 'Unexpected API error';
          console.error(`[HTTP ${status}] ${req.method} ${req.url}: ${message}`);
        } else {
          console.error('Unexpected error while calling API', error);
        }

        return throwError(() => error);
      })
    );
  }
}
