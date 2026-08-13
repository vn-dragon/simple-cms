import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { PageService } from '../proxy/cms/pages';
import type { PageDto } from '../proxy/cms/pages';
import { RichTextEditorComponent } from './rich-text-editor.component';

/**
 * Create/edit form. Validation mirrors the server's DTO annotations so the user gets
 * immediate feedback; the server still re-validates and its errors surface as toasts.
 */
@Component({
  selector: 'app-page-form',
  standalone: true,
  imports: [ReactiveFormsModule, RichTextEditorComponent],
  templateUrl: './page-form.component.html',
})
export class PageFormComponent {
  readonly page = input<PageDto | null>(null);
  readonly saved = output<void>();
  readonly cancelled = output<void>();

  private fb = inject(FormBuilder);
  private pageService = inject(PageService);
  private toaster = inject(ToasterService);

  readonly saving = signal(false);
  readonly isEdit = computed(() => !!this.page());

  readonly form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(128)]],
    slug: [
      '',
      [Validators.required, Validators.maxLength(128), Validators.pattern(/^[a-z0-9]+(?:-[a-z0-9]+)*$/)],
    ],
    isMarkdown: [false],
    content: ['', [Validators.required]],
  });

  constructor() {
    effect(() => {
      const page = this.page();

      this.form.reset({
        title: page?.title ?? '',
        slug: page?.slug ?? '',
        isMarkdown: page?.isMarkdown ?? false,
        content: page?.content ?? '',
      });
    });
  }

  get f() {
    return this.form.controls;
  }

  submit(): void {
    if (this.form.invalid) {
      // Surfaces the per-field messages for controls the user has not touched yet.
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);

    const value = this.form.getRawValue();
    const existing = this.page();

    const request$ = existing
      ? this.pageService.update(existing.id, value)
      : this.pageService.create(value);

    request$.subscribe({
      next: () => {
        this.toaster.success(existing ? 'Page updated.' : 'Page created.', 'CMS');
        this.saving.set(false);
        this.saved.emit();
      },
      // ABP's global error handler already toasts the server message (validation,
      // duplicate slug, ...); this only needs to release the button.
      error: () => this.saving.set(false),
    });
  }
}
