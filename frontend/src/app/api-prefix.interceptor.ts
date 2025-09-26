import { HttpInterceptorFn, HttpHandlerFn, HttpRequest, HttpEvent, HttpErrorResponse } from '@angular/common/http';
import { catchError } from 'rxjs/operators';
import { throwError, Observable } from 'rxjs';
import { getApiBase } from './api-base';

export const apiPrefixInterceptor: HttpInterceptorFn = (
  req: HttpRequest<unknown>,
  next: HttpHandlerFn
): Observable<HttpEvent<unknown>> => {
  const apiBase = getApiBase();

  // Leave absolute URLs unchanged
  const isAbsolute = /^https?:\/\//i.test(req.url);
  let url = req.url;
  if (!isAbsolute) {
    const needsSlash = !apiBase.endsWith('/') && !req.url.startsWith('/');
    url = `${apiBase}${needsSlash ? '/' : ''}${req.url}`;
  }

  // Optionally add an Authorization header if token exists
  const token = (window as any).__AUTH_TOKEN__ as string | undefined;
  const headers = token ? req.headers.set('Authorization', `Bearer ${token}`) : req.headers;

  const cloned = req.clone({ url, headers });

  return next(cloned).pipe(
    catchError((err: unknown) => {
      if (err instanceof HttpErrorResponse) {
        console.error('HTTP error', err.status, err.url, err.message);
      }
      return throwError(() => err);
    })
  );
};
