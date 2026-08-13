import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { map, switchMap, catchError, of } from 'rxjs';
import { PageService } from '../proxy/cms/pages';
import type { PublicPageDto } from '../proxy/cms/pages';
import { ContentRendererComponent } from './content-renderer.component';

/**
 * Renders a published page for anyone visiting /p/:slug. Reads the anonymous, cached
 * endpoint, so no sign-in is required.
 */
@Component({
  selector: 'app-public-page',
  standalone: true,
  imports: [ContentRendererComponent],
  template: `
    @if (page(); as p) {
      <article class="container py-4">
        <h1 class="mb-4">{{ p.title }}</h1>
        <app-content-renderer [content]="p.content ?? ''" [isMarkdown]="!!p.isMarkdown" />
      </article>
    } @else if (notFound()) {
      <div class="container py-5 text-center">
        <h2>Page not found</h2>
        <p class="text-muted">There is no published page at this address.</p>
      </div>
    }
  `,
})
export class PublicPageComponent {
  private route = inject(ActivatedRoute);
  private pageService = inject(PageService);

  readonly notFound = signal(false);

  readonly page = toSignal<PublicPageDto | null>(
    this.route.paramMap.pipe(
      map(params => params.get('slug') ?? ''),
      switchMap(slug => {
        this.notFound.set(false);

        return this.pageService.getBySlug(slug).pipe(
          catchError(() => {
            this.notFound.set(true);
            return of(null);
          }),
        );
      }),
    ),
    { initialValue: null },
  );
}
