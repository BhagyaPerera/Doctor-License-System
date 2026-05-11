'use client';

import { createDoctor, updateDoctor } from '@/lib/api';
import { Doctor ,DoctorStatus} from '@/lib/types';

import { useRouter } from 'next/navigation';
import { FormEvent, useState } from 'react';

type DoctorFormProps = {
  doctor?: Doctor;
};

export function DoctorForm({
  doctor,
}: DoctorFormProps) {
  const router = useRouter();

  const [error, setError] = useState<string | null>(
    null
  );

  const [isSaving, setIsSaving] = useState(false);

  const isEditMode = !!doctor;

  async function onSubmit(
    event: FormEvent<HTMLFormElement>
  ) {
    event.preventDefault();

    setError(null);
    setIsSaving(true);

    const formData = new FormData(
      event.currentTarget
    );

   const payload = {
     fullName: String(formData.get('fullName')),
     email: String(formData.get('email')),
     specialization: String(formData.get('specialization')),
     licenseNumber: String(formData.get('licenseNumber')),
     licenseExpiryDate: String(formData.get('licenseExpiryDate')),
    status: String(formData.get('status')) as DoctorStatus,
   };

    try {
      if (isEditMode && doctor) {
        await updateDoctor(doctor.id, payload);
      } else {
        await createDoctor(payload);
      }

      router.push('/doctors');

      router.refresh();
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : 'Unable to save doctor'
      );
    } finally {
      setIsSaving(false);
    }
  }

  return (
    <form
      onSubmit={onSubmit}
      className="space-y-4 rounded-2xl bg-white p-6 shadow-sm ring-1 ring-slate-200"
    >
      {error && (
        <div className="rounded-xl bg-red-50 p-3 text-sm text-red-700">
          {error}
        </div>
      )}

      <input
        name="fullName"
        required
        placeholder="Full name"
        defaultValue={doctor?.fullName}
        className="w-full rounded-xl border px-4 py-2"
      />

      <input
        name="email"
        required
        type="email"
        placeholder="Email"
        defaultValue={doctor?.email}
        className="w-full rounded-xl border px-4 py-2"
      />

      <input
        name="specialization"
        required
        placeholder="Specialization"
        defaultValue={doctor?.specialization}
        className="w-full rounded-xl border px-4 py-2"
      />

      <input
        name="licenseNumber"
        required
        placeholder="License number"
        defaultValue={doctor?.licenseNumber}
        className="w-full rounded-xl border px-4 py-2"
      />

      <input
        name="licenseExpiryDate"
        required
        type="date"
        defaultValue={
          doctor?.licenseExpiryDate
            ?.split('T')[0]
        }
        className="w-full rounded-xl border px-4 py-2"
      />

      <select
        name="status"
        defaultValue={doctor?.status ?? 'Active'}
        className="w-full rounded-xl border px-4 py-2"
      >
        <option value="Active">Active</option>

        <option value="Suspended">
          Suspended
        </option>

        <option value="Expired">
          Expired
        </option>
      </select>

      <button
        disabled={isSaving}
        className="rounded-xl bg-slate-900 px-5 py-2 font-semibold text-white disabled:opacity-50"
      >
        {isSaving
          ? 'Saving...'
          : isEditMode
          ? 'Update Doctor'
          : 'Save Doctor'}
      </button>
    </form>
  );
}