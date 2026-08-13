import { Injectable, inject } from '@angular/core';
import { RoutesService, eLayoutType } from '@abp/ng.core';
import { PageService } from '../proxy/cms/pages';

export const CMS_CONTENT_PARENT = 'Content';

/**
 * Publishes one side-menu entry per content entry.
 *
 * The menu is data-driven, so it has to be rebuilt whenever pages change — the admin
 * screen calls refresh() after every create/update/delete/set-home.
 */
@Injectable({ providedIn: 'root' })
export class CmsNavigationService {
  private routes = inject(RoutesService);
  private pageService = inject(PageService);

  /**
   * Adds the parent group the dynamic entries hang under.
   *
   * Synchronous on purpose. This runs from an app initializer that Angular executes before
   * provideAbpCore's own initializer, so the API base URL is not in the environment store
   * yet — any HTTP call made from here fails with "Cannot read properties of undefined".
   * Loading the entries is left to refresh(), called once the app is bootstrapped.
   */
  initialize(): void {
    this.routes.add([
      {
        path: '/p',
        name: CMS_CONTENT_PARENT,
        iconClass: 'fas fa-file-lines',
        order: 2,
        layout: eLayoutType.application,
      },
    ]);
  }

  refresh(): void {
    // Anonymous endpoint, so the menu is populated for visitors too, not only admins.
    this.pageService.getNavigation().subscribe(items => {
      // Drop the previous generation before adding the current one, otherwise renamed or
      // deleted pages would linger in the menu.
      this.routes.removeByParam({ parentName: CMS_CONTENT_PARENT });

      this.routes.add(
        items.map((item, index) => ({
          path: `/p/${item.slug}`,
          // ABP uses `name` as both the label and the node identifier, so two pages with
          // the exact same title would collide here.
          name: item.title ?? item.slug ?? '',
          parentName: CMS_CONTENT_PARENT,
          order: index + 1,
          layout: eLayoutType.application,
        })),
      );
    });
  }
}
