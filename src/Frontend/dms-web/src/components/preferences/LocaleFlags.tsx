import type { ReactNode } from 'react';
import type { AppLocale } from '../../stores/preferencesStore';

type FlagProps = {
  size?: number;
  title?: string;
};

export function VietnamFlag({ size = 22, title = 'Tiếng Việt' }: FlagProps) {
  return (
    <BoxFlag size={size} title={title}>
      <svg viewBox="0 0 30 20" width={size} height={(size * 2) / 3} aria-hidden>
        <rect width="30" height="20" fill="#da251d" />
        <polygon
          fill="#ff0"
          points="15,3.2 16.7,8.4 22.2,8.4 17.8,11.6 19.5,16.8 15,13.6 10.5,16.8 12.2,11.6 7.8,8.4 13.3,8.4"
        />
      </svg>
    </BoxFlag>
  );
}

export function UnitedKingdomFlag({ size = 22, title = 'English' }: FlagProps) {
  return (
    <BoxFlag size={size} title={title}>
      <svg viewBox="0 0 60 30" width={size} height={size / 2} aria-hidden>
        <rect width="60" height="30" fill="#012169" />
        <path d="M0,0 L60,30 M60,0 L0,30" stroke="#fff" strokeWidth="6" />
        <path d="M0,0 L60,30 M60,0 L0,30" stroke="#C8102E" strokeWidth="2" />
        <path d="M30,0 V30 M0,15 H60" stroke="#fff" strokeWidth="10" />
        <path d="M30,0 V30 M0,15 H60" stroke="#C8102E" strokeWidth="6" />
      </svg>
    </BoxFlag>
  );
}

function BoxFlag({
  size = 22,
  title,
  children,
}: FlagProps & { children: ReactNode }) {
  return (
    <span
      title={title}
      style={{
        display: 'inline-flex',
        width: size,
        height: Math.round((size * 2) / 3),
        overflow: 'hidden',
        borderRadius: 2,
        boxShadow: '0 0 0 1px rgba(0,0,0,0.12)',
        lineHeight: 0,
      }}
    >
      {children}
    </span>
  );
}

export function LocaleFlag({
  locale,
  size = 22,
}: {
  locale: AppLocale;
  size?: number;
}) {
  return locale === 'vi' ? (
    <VietnamFlag size={size} />
  ) : (
    <UnitedKingdomFlag size={size} />
  );
}
