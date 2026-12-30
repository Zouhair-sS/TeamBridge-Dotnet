import { Directive, ElementRef, HostBinding, HostListener, OnDestroy, inject, input, output } from '@angular/core';

@Directive({
  selector: '[appHoverIntent]',
  standalone: true,
})
export class HoverIntent implements OnDestroy {
  readonly openDelay = input(280);
  readonly closeDelay = input(160);
  readonly popHeight = input(300);

  readonly hoverOpen = output<void>();
  readonly hoverClose = output<void>();

  private readonly el = inject(ElementRef<HTMLElement>);
  private openTimer: ReturnType<typeof setTimeout> | null = null;
  private closeTimer: ReturnType<typeof setTimeout> | null = null;

  @HostBinding('class.is-hovered') isOpen = false;
  @HostBinding('class.pop-up') placeAbove = false;
  @HostBinding('attr.tabindex') tabindex = 0;

  @HostListener('mouseenter')
  @HostListener('focusin')
  onEnter(): void {
    this.clear('close');
    if (this.isOpen || this.openTimer) return;
    this.openTimer = setTimeout(() => {
      this.openTimer = null;
      this.placeAbove = this.shouldPlaceAbove(this.popHeight());
      this.isOpen = true;
      this.hoverOpen.emit();
      requestAnimationFrame(() => {
        const pop = this.el.nativeElement.querySelector(':scope .hover-pop') as HTMLElement | null;
        if (this.isOpen && pop) this.placeAbove = this.shouldPlaceAbove(pop.offsetHeight + 16);
      });
    }, this.openDelay());
  }

  @HostListener('mouseleave')
  @HostListener('focusout', ['$event'])
  onLeave(event?: FocusEvent): void {
    if (event?.relatedTarget && this.el.nativeElement.contains(event.relatedTarget as Node)) return;
    this.clear('open');
    if (!this.isOpen) return;
    this.closeTimer = setTimeout(() => this.close(), this.closeDelay());
  }

  @HostListener('keydown.escape')
  close(): void {
    this.clear('open');
    this.clear('close');
    if (!this.isOpen) return;
    this.isOpen = false;
    this.hoverClose.emit();
  }

  ngOnDestroy(): void {
    this.clear('open');
    this.clear('close');
  }

  private shouldPlaceAbove(height: number): boolean {
    const host = this.el.nativeElement as HTMLElement;
    const rect = host.getBoundingClientRect();
    const scroller = host.closest('.page-content') as HTMLElement | null;
    const top = scroller ? scroller.getBoundingClientRect().top : 0;
    const bottom = scroller ? scroller.getBoundingClientRect().bottom : window.innerHeight;
    const spaceBelow = bottom - rect.bottom;
    const spaceAbove = rect.top - top;
    return spaceBelow < height && spaceAbove >= height;
  }

  private clear(which: 'open' | 'close'): void {
    if (which === 'open' && this.openTimer) { clearTimeout(this.openTimer); this.openTimer = null; }
    if (which === 'close' && this.closeTimer) { clearTimeout(this.closeTimer); this.closeTimer = null; }
  }
}
