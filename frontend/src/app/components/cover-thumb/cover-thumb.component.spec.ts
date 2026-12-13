import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CoverThumbComponent, COVER_PLACEHOLDER } from './cover-thumb.component';

describe('CoverThumbComponent', () => {
  let fixture: ComponentFixture<CoverThumbComponent>;

  const render = (url: string | null | undefined, alt = 'Capa de Dom Casmurro') => {
    fixture.componentRef.setInput('url', url);
    fixture.componentRef.setInput('alt', alt);
    fixture.detectChanges();
    return fixture.nativeElement.querySelector('img') as HTMLImageElement;
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [CoverThumbComponent] }).compileComponents();
    fixture = TestBed.createComponent(CoverThumbComponent);
  });

  it('should show the cover when there is a url', () => {
    const img = render('https://example.com/capa.jpg');
    expect(img.getAttribute('src')).toBe('https://example.com/capa.jpg');
    expect(img.getAttribute('alt')).toBe('Capa de Dom Casmurro');
    expect(img.getAttribute('loading')).toBe('lazy');
    expect(img.classList).toContain('cover-thumb');
  });

  it('should show the placeholder when there is no url', () => {
    expect(render(null).getAttribute('src')).toBe(COVER_PLACEHOLDER);
    expect(render(undefined).getAttribute('src')).toBe(COVER_PLACEHOLDER);
    expect(render('   ').getAttribute('src')).toBe(COVER_PLACEHOLDER);
  });

  it('should fall back to the placeholder when the cover fails to load', () => {
    const img = render('https://example.com/quebrada.jpg');
    img.dispatchEvent(new Event('error'));
    fixture.detectChanges();
    expect(img.getAttribute('src')).toBe(COVER_PLACEHOLDER);
  });

  it('should try the new cover again after a failure when the url changes', () => {
    const img = render('https://example.com/quebrada.jpg');
    img.dispatchEvent(new Event('error'));
    fixture.detectChanges();

    expect(render('https://example.com/nova.jpg').getAttribute('src')).toBe('https://example.com/nova.jpg');
  });
});
