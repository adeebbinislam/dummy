import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler } from '@angular/common/http';

@Injectable()
export class SslBypassInterceptor implements HttpInterceptor {
  intercept(req: HttpRequest<any>, next: HttpHandler) {
    // Clone the request and set withCredentials to false
    const secureReq = req.clone({
      withCredentials: false
    });
    return next.handle(secureReq);
  }
}
