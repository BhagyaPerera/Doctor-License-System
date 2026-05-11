'use client';

import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { Pencil, Trash2 } from 'lucide-react';

import { deleteDoctor } from '@/lib/api';
import { Doctor, normalizeStatus } from '@/lib/types';
import { StatusBadge } from './StatusBadge';

export function DoctorTable({ doctors }: { doctors: Doctor[] }) {
  const router = useRouter();

  async function handleDelete(id: string) {
    console.log('Deleting doctor:', id);

    const confirmed = window.confirm('Are you sure you want to delete this doctor?');

    if (!confirmed) return;

    try {
      await deleteDoctor(id);
      router.refresh();
    } catch (error) {
      console.error(error);
      alert('Failed to delete doctor.');
    }
  }

  if (doctors.length === 0) {
    return (
      <div className="rounded-2xl bg-white p-10 text-center text-slate-500 shadow-sm ring-1 ring-slate-200">
        No doctors found.
      </div>
    );
  }

  return (
    <div className="overflow-hidden rounded-2xl bg-white shadow-sm ring-1 ring-slate-200">
      <table className="min-w-full divide-y divide-slate-200">
        <thead className="bg-slate-50 text-left text-xs uppercase tracking-wide text-slate-500">
          <tr>
            <th className="px-4 py-3">Doctor</th>
            <th className="px-4 py-3">Specialization</th>
            <th className="px-4 py-3">License</th>
            <th className="px-4 py-3">Expiry</th>
            <th className="px-4 py-3">Status</th>
            <th className="px-4 py-3 text-center">Actions</th>
          </tr>
        </thead>

        <tbody className="divide-y divide-slate-100">
          {doctors.map((doctor) => {
            const expired = normalizeStatus(doctor.status) === 'Expired';

            return (
              <tr key={doctor.id} className={expired ? 'bg-red-50/60' : 'bg-white'}>
                <td className="px-4 py-4">
                  <div className="font-semibold text-slate-900">{doctor.fullName}</div>
                  <div className="text-sm text-slate-500">{doctor.email}</div>
                </td>

                <td className="px-4 py-4 text-slate-700">{doctor.specialization}</td>
                <td className="px-4 py-4 font-mono text-sm text-slate-700">{doctor.licenseNumber}</td>
                <td className="px-4 py-4 text-slate-700">
                  {new Date(doctor.licenseExpiryDate).toLocaleDateString()}
                </td>
                <td className="px-4 py-4">
                  <StatusBadge status={doctor.status} />
                </td>

                <td className="px-4 py-4">
                  <div className="flex items-center justify-center gap-2">
                    <Link
                      href={`/doctors/${doctor.id}/edit`}
                      className="rounded-lg border border-blue-200 p-2 text-blue-600 hover:bg-blue-50"
                      title="Edit"
                    >
                      <Pencil size={18} />
                    </Link>

                    <button
                      type="button"
                      onClick={() => handleDelete(doctor.id)}
                      className="rounded-lg border border-red-200 p-2 text-red-600 hover:bg-red-50"
                      title="Delete"
                    >
                      <Trash2 size={18} />
                    </button>
                  </div>
                </td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}