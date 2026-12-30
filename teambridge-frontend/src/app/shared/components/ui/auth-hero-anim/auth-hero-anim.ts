import { Component } from '@angular/core';

interface AvatarNode {
  x: number;
  y: number;
  src: string;
  size: number;
  tint: string;
  filter?: string;
}

interface FloatingPill {
  x: number;
  y: number;
  label: string;
  icon: 'check' | 'sprint' | 'chart';
}

interface DottedCurve {
  d: string;
  color: string;
}

const NODES: AvatarNode[] = [
  { x: 18, y: 15, src: '/images/avatars/pfp1.jpg', size: 1.06, tint: '#D5DDEC' },
  { x: 9,  y: 44, src: '/images/avatars/pfp2.jpg', size: 0.96, tint: '#E2E7F2' },
  { x: 26, y: 54, src: '/images/avatars/pfp9.jpg', size: 0.98, tint: '#E6E9F0' },
  { x: 15, y: 76, src: '/images/avatars/pfp8.jpg', size: 0.96, tint: '#FCF1D0' },
  { x: 47, y: 26, src: '/images/avatars/pfp4.jpg', size: 1.02, tint: '#D5DDEC' },
  { x: 35, y: 86, src: '/images/avatars/pfp6.jpg', size: 0.9,  tint: '#E2E7F2' },
  { x: 50, y: 57, src: '/images/avatars/pfp3.jpg', size: 1.04, tint: '#FCF1D0', filter: 'saturate(0.62) contrast(0.98)' },
  { x: 67, y: 31, src: '/images/avatars/pfp5.jpg', size: 1.02, tint: '#FCF1D0' },
  { x: 85, y: 19, src: '/images/avatars/pfp7.jpg', size: 0.98, tint: '#D5DDEC' },
];

const PILLS: FloatingPill[] = [
  { x: 28, y: 34, label: 'Design validé',       icon: 'check' },
  { x: 78, y: 53, label: 'Sprint Q2 · En cours', icon: 'sprint' },
  { x: 54, y: 77, label: 'Objectifs équipe',     icon: 'chart' },
];

const CURVES: DottedCurve[] = [
  // Trailing in from left edge
  { d: 'M -2 62 Q 6 66 15 76', color: '#9BA9C4' },
  // Left-to-center slate-blue arc
  { d: 'M 18 15 Q 34 29 47 26', color: '#6E83AF' },
  { d: 'M 9 44 Q 18 32 28 34',  color: '#8C9EC0' },
  { d: 'M 28 34 Q 36 46 26 54', color: '#97A8C8' },
  { d: 'M 26 54 Q 33 70 35 86', color: '#8C9EC0' },
  { d: 'M 15 76 Q 24 85 35 86', color: '#A5B4CF' },
  // Center warm cream-gold arc connecting collaboration hub to Sprint pill
  { d: 'M 50 57 Q 58 40 67 31', color: '#DEC990' },
  { d: 'M 50 57 Q 64 51 78 53', color: '#DEC990' },
  { d: 'M 50 57 Q 52 67 54 77', color: '#6E83AF' },
  // Right navy-blue arc trailing out to right edge
  { d: 'M 67 31 Q 75 20 85 19', color: '#5F74A1' },
  { d: 'M 85 19 Q 94 31 102 36', color: '#5F74A1' },
  { d: 'M 78 53 Q 89 47 102 44', color: '#8C9EC0' },
  { d: 'M 54 77 Q 69 71 78 53', color: '#7C90B8' },
];

@Component({
  selector: 'app-auth-hero-anim',
  standalone: true,
  template: `
    <div class="collab-canvas" aria-hidden="true">
      <svg class="dotted-net" viewBox="0 0 100 100" preserveAspectRatio="none">
        @for (c of curves; track $index) {
          <path
            class="dot-line"
            [attr.d]="c.d"
            [attr.stroke]="c.color"
            [style.--i]="$index"
            vector-effect="non-scaling-stroke"
          />
        }
      </svg>

      @for (n of nodes; track n.src) {
        <div
          class="avatar-node"
          [style.left.%]="n.x"
          [style.top.%]="n.y"
          [style.--i]="$index"
          [style.--scale]="n.size"
          [style.--tint]="n.tint"
        >
          <img
            [src]="n.src"
            alt=""
            width="256"
            height="256"
            [style.filter]="n.filter || null"
            decoding="async"
            draggable="false"
          />
        </div>
      }

      @for (p of pills; track p.label) {
        <div
          class="collab-pill"
          [style.left.%]="p.x"
          [style.top.%]="p.y"
          [style.--i]="$index"
        >
          <span class="pill-label">{{ p.label }}</span>
          @switch (p.icon) {
            @case ('check') {
              <span class="pill-badge badge-lime">
                <svg viewBox="0 0 16 16" fill="none">
                  <path d="M3.5 8.2L6.6 11.2L12.5 5" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
                </svg>
              </span>
            }
            @case ('sprint') {
              <span class="pill-dots">
                <i class="dot-forest"></i>
                <i class="dot-lime"></i>
                <i class="dot-amber"></i>
              </span>
            }
            @case ('chart') {
              <span class="pill-bars">
                <i class="b1"></i>
                <i class="b2"></i>
                <i class="b3"></i>
              </span>
            }
          }
        </div>
      }
    </div>
  `,
  styles: [`
    :host {
      display: block;
      position: relative;
      width: 100%;
      flex: 1 1 auto;
      min-height: 360px;
      pointer-events: none;
      user-select: none;
    }

    .collab-canvas {
      position: relative;
      width: 100%;
      height: 100%;
    }

    .dotted-net {
      position: absolute;
      inset: 0;
      width: 100%;
      height: 100%;
      overflow: visible;
    }

    .dot-line {
      fill: none;
      stroke-width: 3.2;
      stroke-linecap: round;
      stroke-dasharray: 0.01 9.5;
      opacity: 0;
      animation: line-in 0.6s cubic-bezier(0.22, 1, 0.36, 1) forwards;
      animation-delay: calc(0.12s + var(--i) * 0.03s);
    }

    .avatar-node {
      --base: clamp(44px, 4vw, 60px);
      --size: calc(var(--base) * var(--scale));
      position: absolute;
      width: var(--size);
      height: var(--size);
      border-radius: 50%;
      padding: 3px;
      background: var(--tint);
      border: 2.5px solid #ffffff;
      box-shadow:
        0 10px 24px -10px rgba(1, 7, 54, 0.24),
        0 2px 6px rgba(1, 7, 54, 0.06);
      transform: translate3d(-50%, -50%, 0);
      opacity: 0;
      animation: node-in 0.55s cubic-bezier(0.22, 1, 0.36, 1) forwards;
      animation-delay: calc(0.08s + var(--i) * 0.045s);

      img {
        display: block;
        width: 100%;
        height: 100%;
        border-radius: 50%;
        object-fit: cover;
        object-position: center;
      }
    }

    .collab-pill {
      position: absolute;
      display: inline-flex;
      align-items: center;
      gap: 0.55rem;
      padding: clamp(0.45rem, 0.7vw, 0.62rem) clamp(0.8rem, 1.1vw, 1.05rem);
      border-radius: 9999px;
      background: #ffffff;
      border: 1px solid rgba(1, 7, 54, 0.07);
      box-shadow:
        0 14px 32px -12px rgba(1, 7, 54, 0.16),
        0 2px 6px rgba(1, 7, 54, 0.04);
      white-space: nowrap;
      transform: translate3d(-50%, -50%, 0);
      opacity: 0;
      animation: pill-in 0.6s cubic-bezier(0.22, 1, 0.36, 1) forwards;
      animation-delay: calc(0.32s + var(--i) * 0.09s);
    }

    .pill-label {
      font-size: clamp(0.76rem, 0.92vw, 0.88rem);
      font-weight: 600;
      letter-spacing: -0.015em;
      color: #0B1126;
    }

    .pill-badge {
      width: 20px;
      height: 20px;
      border-radius: 50%;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;

      svg { width: 12px; height: 12px; }
    }

    .badge-lime {
      background: #0D1C42;
      color: #FCF1D0;
    }

    .pill-dots {
      display: inline-flex;
      align-items: center;
      gap: 3px;

      i {
        display: block;
        width: 7px;
        height: 7px;
        border-radius: 50%;
      }

      .dot-forest { background: #010736; }
      .dot-lime   { background: #22396F; }
      .dot-amber  { background: #E3CE92; }
    }

    .pill-bars {
      display: inline-flex;
      align-items: flex-end;
      gap: 2.5px;
      height: 14px;

      i {
        display: block;
        width: 4px;
        border-radius: 2px;
      }

      .b1 { height: 6px;  background: #B6C2D9; }
      .b2 { height: 10px; background: #22396F; }
      .b3 { height: 14px; background: #0D1C42; }
    }

    @keyframes line-in {
      from { opacity: 0; }
      to   { opacity: 0.72; }
    }

    @keyframes node-in {
      from {
        opacity: 0;
        transform: translate3d(-50%, calc(-50% + 10px), 0) scale(0.92);
      }
      to {
        opacity: 1;
        transform: translate3d(-50%, -50%, 0) scale(1);
      }
    }

    @keyframes pill-in {
      from {
        opacity: 0;
        transform: translate3d(-50%, calc(-50% + 8px), 0) scale(0.95);
      }
      to {
        opacity: 1;
        transform: translate3d(-50%, -50%, 0) scale(1);
      }
    }

    @media (prefers-reduced-motion: reduce) {
      .dot-line { opacity: 0.72; animation: none; }
      .avatar-node, .collab-pill { opacity: 1; animation: none; }
    }
  `],
})
export class AuthHeroAnim {
  readonly nodes = NODES;
  readonly pills = PILLS;
  readonly curves = CURVES;
}
