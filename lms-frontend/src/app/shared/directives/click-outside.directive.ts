import { Directive, ElementRef, HostListener, inject } from '@angular/core';

@Directive({
  selector: '[clickOutside]',
  standalone: true
})
export class ClickOutsideDirective {
  private element = inject(ElementRef);

  @HostListener('document:click', ['$event.target'])
  onClickOutside(target: EventTarget | null): void {
    if (!target) return;
    const clickedInside = target instanceof HTMLElement && this.element.nativeElement.contains(target);
    if (!clickedInside) {
      // Emit a custom event or use an output
      this.element.nativeElement.dispatchEvent(new CustomEvent('clickOutside'));
    }
  }
}
