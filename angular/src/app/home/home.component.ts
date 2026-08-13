import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { AuthService, LocalizationPipe } from '@abp/ng.core';
import { catchError, of } from 'rxjs';
import { PageService } from '../proxy/cms/pages';
import { ContentRendererComponent } from '../cms/content-renderer.component';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  imports: [LocalizationPipe, ContentRendererComponent]
})
export class HomeComponent {
  private authService = inject(AuthService);
  private pageService = inject(PageService);

  /**
   * When an entry is flagged as home page it replaces the default landing content.
   * The endpoint answers 204 (no content) when nothing is flagged, which arrives here
   * as null and falls through to the stock welcome screen.
   */
  readonly homePage = toSignal(
    this.pageService.getHomePage().pipe(catchError(() => of(null))),
    { initialValue: null },
  );

  get hasLoggedIn(): boolean {
    return this.authService.isAuthenticated
  }

  login() {
    this.authService.navigateToLogin();
  }
}
