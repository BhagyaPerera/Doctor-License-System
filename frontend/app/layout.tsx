import './globals.css';
import type { Metadata } from 'next';

export const metadata: Metadata = {
  title: 'Doctor License Management',
  description: 'Medical SaaS doctor license module'
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
