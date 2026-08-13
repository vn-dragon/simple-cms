import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PermissionDirective } from '@abp/ng.core';
import { ConfirmationService, Confirmation, ToasterService } from '@abp/ng.theme.shared';
import { Subject, debounceTime, distinctUntilChanged } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { PageService } from '../proxy/cms/pages';
import type { PageDto, PageListDto } from '../proxy/cms/pages';
import { PageFormComponent } from './page-form.component';
import { CmsNavigationService } from './cms-navigation.service';

@Component({
  selector: 'app-page-list',
  standalone: true,
  imports: [FormsModule, PermissionDirective, PageFormComponent],
  templateUrl: './page-list.component.html',
})
export class PageListComponent {
  private pageService = inject(PageService);
  private confirmation = inject(ConfirmationService);
  private toaster = inject(ToasterService);
  private navigation = inject(CmsNavigationService);

  readonly items = signal<PageListDto[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly filter = signal('');
  readonly skipCount = signal(0);
  readonly maxResultCount = signal(10);

  readonly formVisible = signal(false);
  readonly editing = signal<PageDto | null>(null);

  private filterChanged = new Subject<string>();

  constructor() {
    // Debounced so typing in the filter box does not fire a request per keystroke.
    this.filterChanged
      .pipe(debounceTime(300), distinctUntilChanged(), takeUntilDestroyed())
      .subscribe(value => {
        this.filter.set(value);
        this.skipCount.set(0);
        this.load();
      });

    this.load();
  }

  onFilterInput(value: string): void {
    this.filterChanged.next(value);
  }

  load(): void {
    this.loading.set(true);

    this.pageService
      .getList({
        filter: this.filter(),
        skipCount: this.skipCount(),
        maxResultCount: this.maxResultCount(),
        sorting: 'title',
      })
      .subscribe({
        next: result => {
          this.items.set(result.items ?? []);
          this.totalCount.set(result.totalCount ?? 0);
          this.loading.set(false);
        },
        error: () => this.loading.set(false),
      });
  }

  nextPage(): void {
    if (this.skipCount() + this.maxResultCount() >= this.totalCount()) {
      return;
    }
    this.skipCount.update(v => v + this.maxResultCount());
    this.load();
  }

  previousPage(): void {
    if (this.skipCount() === 0) {
      return;
    }
    this.skipCount.update(v => Math.max(0, v - this.maxResultCount()));
    this.load();
  }

  startCreate(): void {
    this.editing.set(null);
    this.formVisible.set(true);
  }

  startEdit(item: PageListDto): void {
    // The list projection has no Content, so the full entity is fetched for editing.
    this.pageService.get(item.id).subscribe(page => {
      this.editing.set(page);
      this.formVisible.set(true);
    });
  }

  onSaved(): void {
    this.formVisible.set(false);
    this.editing.set(null);
    this.load();
    this.navigation.refresh();
  }

  setAsHome(item: PageListDto): void {
    this.pageService.setAsHomePage(item.id).subscribe(() => {
      this.toaster.success(`"${item.title}" is now the home page.`, 'CMS');
      this.load();
      this.navigation.refresh();
    });
  }

  delete(item: PageListDto): void {
    this.confirmation
      .warn(`Delete "${item.title}"? It will no longer appear on the site.`, 'Are you sure?')
      .subscribe(status => {
        if (status !== Confirmation.Status.confirm) {
          return;
        }

        this.pageService.delete(item.id).subscribe(() => {
          this.toaster.success('Page deleted.', 'CMS');
          this.load();
          this.navigation.refresh();
        });
      });
  }
}
