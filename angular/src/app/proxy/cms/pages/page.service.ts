import type { CreateUpdatePageDto, GetPagesInput, PageDto, PageListDto, PageNavigationDto, PublicPageDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedResultDto } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class PageService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  create = (input: CreateUpdatePageDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PageDto>({
      method: 'POST',
      url: '/api/cms/page',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/cms/page/${id}`,
    },
    { apiName: this.apiName,...config });
  

  get = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PageDto>({
      method: 'GET',
      url: `/api/cms/page/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getBySlug = (slug: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicPageDto>({
      method: 'GET',
      url: '/api/cms/page/by-slug',
      params: { slug },
    },
    { apiName: this.apiName,...config });
  

  getHomePage = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, PublicPageDto>({
      method: 'GET',
      url: '/api/cms/page/home-page',
    },
    { apiName: this.apiName,...config });
  

  getList = (input: GetPagesInput, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<PageListDto>>({
      method: 'GET',
      url: '/api/cms/page',
      params: { filter: input.filter, sorting: input.sorting, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  getNavigation = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, PageNavigationDto[]>({
      method: 'GET',
      url: '/api/cms/page/navigation',
    },
    { apiName: this.apiName,...config });
  

  setAsHomePage = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: `/api/cms/page/${id}/set-as-home-page`,
    },
    { apiName: this.apiName,...config });
  

  update = (id: string, input: CreateUpdatePageDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PageDto>({
      method: 'PUT',
      url: `/api/cms/page/${id}`,
      body: input,
    },
    { apiName: this.apiName,...config });
}