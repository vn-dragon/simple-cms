import { Component, OnInit, inject } from '@angular/core';
import { DynamicLayoutComponent } from '@abp/ng.core';
import { LoaderBarComponent } from '@abp/ng.theme.shared';
import { CmsNavigationService } from './cms/cms-navigation.service';

@Component({
  selector: 'app-root',
  template: `
    <abp-loader-bar />
    <abp-dynamic-layout />
  `,
  imports: [LoaderBarComponent, DynamicLayoutComponent],
})
export class AppComponent implements OnInit {
  private cmsNavigation = inject(CmsNavigationService);

  ngOnInit(): void {
    // Populates the per-page menu entries. Done here rather than in an app initializer:
    // by the time the root component runs, ABP has loaded its environment and the API
    // base URL is available.
    this.cmsNavigation.refresh();
  }
}
