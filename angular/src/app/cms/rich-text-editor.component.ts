import {
  AfterViewInit,
  Component,
  ElementRef,
  OnDestroy,
  computed,
  forwardRef,
  inject,
  input,
  signal,
  viewChild,
} from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { ToasterService } from '@abp/ng.theme.shared';
import { EnvironmentService } from '@abp/ng.core';
import { firstValueFrom } from 'rxjs';
import Quill from 'quill';

/**
 * WYSIWYG editor for HTML content.
 *
 * Quill is used directly rather than through an Angular wrapper package: wrappers pin peer
 * ranges to specific Angular majors, and this app is on a version most of them do not list
 * yet (the ngx-datatable install already showed what that costs).
 *
 * Implements ControlValueAccessor so it behaves like any other reactive-form control.
 */
@Component({
  selector: 'app-rich-text-editor',
  standalone: true,
  template: `
    <div class="rich-text-editor" [class.uploading]="uploading()">
      <div #host></div>
      @if (uploading()) {
        <small class="text-muted d-block mt-1">Uploading image…</small>
      }
    </div>
  `,
  styles: [
    `
      /* Quill builds its DOM at runtime, so the editor node is not part of this
         component's template and needs ::ng-deep to be reachable by scoped styles. */
      .rich-text-editor ::ng-deep .ql-editor {
        min-height: 260px;
      }
    `,
  ],
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => RichTextEditorComponent),
      multi: true,
    },
  ],
})
export class RichTextEditorComponent implements AfterViewInit, OnDestroy, ControlValueAccessor {
  readonly placeholder = input<string>('Write the page content…');

  private readonly host = viewChild.required<ElementRef<HTMLDivElement>>('host');
  private readonly toaster = inject(ToasterService);
  private readonly environment = inject(EnvironmentService);
  private readonly http = inject(HttpClient);

  readonly uploading = signal(false);

  private quill?: Quill;
  private pendingValue = '';
  private onChange: (value: string) => void = () => {};
  private onTouched: () => void = () => {};

  private readonly apiUrl = computed(
    () => this.environment.getEnvironment().apis.default.url ?? '',
  );

  ngAfterViewInit(): void {
    this.quill = new Quill(this.host().nativeElement, {
      theme: 'snow',
      placeholder: this.placeholder(),
      modules: {
        toolbar: {
          container: [
            [{ header: [1, 2, 3, false] }],
            ['bold', 'italic', 'underline', 'strike'],
            [{ list: 'ordered' }, { list: 'bullet' }],
            ['blockquote', 'code-block'],
            ['link', 'image'],
            ['clean'],
          ],
          handlers: {
            image: () => this.selectAndUploadImage(),
          },
        },
      },
    });

    if (this.pendingValue) {
      this.quill.clipboard.dangerouslyPasteHTML(this.pendingValue);
    }

    this.quill.on('text-change', () => {
      const html = this.quill!.getSemanticHTML();
      // Quill reports an empty document as "<p><br></p>"; treat that as empty so the
      // required validator on the form control actually fires.
      this.onChange(this.quill!.getText().trim().length === 0 ? '' : html);
    });

    this.quill.root.addEventListener('blur', () => this.onTouched());
  }

  ngOnDestroy(): void {
    this.quill = undefined;
  }

  writeValue(value: string): void {
    this.pendingValue = value ?? '';

    if (this.quill) {
      this.quill.setContents([]);
      if (this.pendingValue) {
        this.quill.clipboard.dangerouslyPasteHTML(this.pendingValue);
      }
    }
  }

  registerOnChange(fn: (value: string) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.quill?.enable(!isDisabled);
  }

  /**
   * Replaces Quill's default base64 image embed: files go to the CMS blob endpoint and
   * only the returned URL is stored, so page content stays small.
   */
  private selectAndUploadImage(): void {
    const input = document.createElement('input');
    input.type = 'file';
    input.accept = 'image/png,image/jpeg,image/gif,image/webp';

    input.onchange = async () => {
      const file = input.files?.[0];
      if (!file) {
        return;
      }

      const body = new FormData();
      body.append('file', file);

      this.uploading.set(true);

      try {
        // HttpClient rather than fetch: ABP's interceptor attaches the bearer token, so
        // this component never touches token storage.
        const { url } = await firstValueFrom(
          this.http.post<{ url: string }>(`${this.apiUrl()}/api/cms/image`, body),
        );

        const range = this.quill!.getSelection(true);
        this.quill!.insertEmbed(range.index, 'image', `${this.apiUrl()}${url}`, 'user');
        this.quill!.setSelection(range.index + 1, 0);
      } catch (error: any) {
        this.toaster.error(error?.error?.error?.message ?? 'Image upload failed.', 'Image upload');
      } finally {
        this.uploading.set(false);
      }
    };

    input.click();
  }
}
