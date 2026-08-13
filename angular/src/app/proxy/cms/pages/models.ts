import type { AuditedEntityDto, PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface CreateUpdatePageDto {
  title: string;
  slug: string;
  content: string;
  isMarkdown?: boolean;
}

export interface GetPagesInput extends PagedAndSortedResultRequestDto {
  filter?: string | null;
}

export interface PageDto extends AuditedEntityDto<string> {
  title?: string;
  slug?: string;
  content?: string;
  isMarkdown?: boolean;
  isHomePage?: boolean;
}

export interface PageListDto extends AuditedEntityDto<string> {
  title?: string;
  slug?: string;
  isMarkdown?: boolean;
  isHomePage?: boolean;
}

export interface PageNavigationDto {
  id?: string;
  title?: string;
  slug?: string;
  isHomePage?: boolean;
}

export interface PublicPageDto {
  id?: string;
  title?: string;
  slug?: string;
  content?: string;
  isMarkdown?: boolean;
}
