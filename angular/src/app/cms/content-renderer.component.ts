import { Component, computed, inject, input } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { marked } from 'marked';
import DOMPurify from 'dompurify';

/**
 * Renders a page body that is either raw HTML or Markdown.
 *
 * Everything is passed through DOMPurify before it reaches the DOM. Authors are trusted
 * (they need Cms.Pages.Create/Edit) but the content is still user input rendered on our
 * own origin, so a stored-XSS payload would run with the visitor's session.
 */
@Component({
  selector: 'app-content-renderer',
  standalone: true,
  template: `<div class="cms-content" [innerHTML]="safeHtml()"></div>`,
  styles: [
    `
      .cms-content img {
        max-width: 100%;
        height: auto;
      }
      .cms-content table {
        width: 100%;
      }
    `,
  ],
})
export class ContentRendererComponent {
  readonly content = input<string>('');
  readonly isMarkdown = input<boolean>(false);

  private sanitizer = inject(DomSanitizer);

  readonly safeHtml = computed<SafeHtml>(() => {
    const raw = this.content() ?? '';
    const html = this.isMarkdown() ? (marked.parse(raw, { async: false }) as string) : raw;

    return this.sanitizer.bypassSecurityTrustHtml(DOMPurify.sanitize(html));
  });
}
