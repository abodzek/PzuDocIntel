import { Component } from '@angular/core';

@Component({
  selector: 'app-review-queue',
  standalone: true,
  template: `
    <section class="page">
      <header class="page-header">
        <div>
          <p class="eyebrow">Weryfikacja</p>
          <h1>Kolejka manualna</h1>
          <p class="lede">
            Human-in-the-loop pojawi się po silniku przetwarzania — split-screen z bounding boxami i
            polami o niskiej pewności.
          </p>
        </div>
      </header>
      <div class="empty">
        <h2>Moduł w przygotowaniu</h2>
        <p>Obieg produkcyjny dokumentów jest izolowany od trybu projektanta schematów.</p>
      </div>
    </section>
  `,
  styles: [
    `
      .empty {
        margin-top: 1.5rem;
        padding: 2rem;
        border: 1px dashed var(--line);
        background: rgba(255, 255, 255, 0.55);
        max-width: 40rem;
      }
      .empty h2 {
        margin: 0 0 0.5rem;
        font-family: var(--font-display);
      }
      .empty p {
        margin: 0;
        color: var(--muted);
      }
    `,
  ],
})
export class ReviewQueueComponent {}
