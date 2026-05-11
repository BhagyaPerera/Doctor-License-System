import { DoctorStatus, normalizeStatus } from '@/lib/types';

export function StatusBadge({ status }: { status: DoctorStatus }) {
  const value = normalizeStatus(status);
  const styles: Record<string, string> = {
    Active: 'bg-green-100 text-green-700 ring-green-600/20',
    Expired: 'bg-red-100 text-red-700 ring-red-600/20',
    Suspended: 'bg-yellow-100 text-yellow-800 ring-yellow-600/20'
  };
  const styleClass = styles[value];

  return <span className={`rounded-full px-2.5 py-1 text-xs font-semibold ring-1 ${styles}`}>{value}</span>;
}
