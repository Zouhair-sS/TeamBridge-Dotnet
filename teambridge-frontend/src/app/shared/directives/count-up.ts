import { Directive, ElementRef, OnChanges, OnDestroy, PLATFORM_ID, inject, input } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';

@Directive({
  selector: '[appCountUp]',
  standalone: true,
})
export class CountUp implements OnChanges, OnDestroy {
  readonly appCountUp = input<number | null | undefined>(0);
  readonly countUpDuration = input(900);

  private readonly el = inject(ElementRef<HTMLElement>);
  private readonly isBrowser = isPlatformBrowser(inject(PLATFORM_ID));
  private frameId: number | null = null;
  private current = 0;

  ngOnChanges(): void {
    const target = Number(this.appCountUp() ?? 0);
    const reduceMotion =
      this.isBrowser && window.matchMedia?.('(prefers-reduced-motion: reduce)').matches;

    if (!this.isBrowser || reduceMotion || !Number.isFinite(target)) {
      this.render(target);
      return;
    }
    this.animate(this.current, target);
  }

  ngOnDestroy(): void {
    if (this.frameId !== null) cancelAnimationFrame(this.frameId);
  }

  private animate(from: number, to: number): void {
    if (this.frameId !== null) cancelAnimationFrame(this.frameId);
    const duration = this.countUpDuration();
    const start = performance.now();

    const step = (now: number) => {
      const t = Math.min((now - start) / duration, 1);
      const eased = 1 - Math.pow(1 - t, 3);
      this.render(Math.round(from + (to - from) * eased));
      this.frameId = t < 1 ? requestAnimationFrame(step) : null;
    };
    this.frameId = requestAnimationFrame(step);
  }

  private render(value: number): void {
    this.current = value;
    this.el.nativeElement.textContent = value.toLocaleString('fr-FR');
  }
}
