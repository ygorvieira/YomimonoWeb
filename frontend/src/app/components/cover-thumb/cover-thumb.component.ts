import { Component, Input } from '@angular/core';

/** Imagem padrão para livros e HQs sem capa (servida de `public/`). */
export const COVER_PLACEHOLDER = 'cover-placeholder.svg';

/** Miniatura da capa usada nas listas; sem capa, ou com capa que não carrega, mostra a imagem padrão. */
@Component({
  selector: 'app-cover-thumb',
  standalone: true,
  template: `<img class="cover-thumb" [src]="src" [alt]="alt" loading="lazy" (error)="onError()" />`
})
export class CoverThumbComponent {
  private _url: string | null | undefined;
  private failed = false;

  @Input() alt = '';

  @Input()
  set url(value: string | null | undefined) {
    this._url = value;
    this.failed = false;
  }

  get src(): string {
    return this.failed || !this._url?.trim() ? COVER_PLACEHOLDER : this._url;
  }

  onError(): void {
    this.failed = true;
  }
}
