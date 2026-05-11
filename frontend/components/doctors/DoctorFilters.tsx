'use client';

import { useRouter, useSearchParams } from 'next/navigation';
import { FormEvent } from 'react';

export function DoctorFilters() {
  const router = useRouter();
  const params = useSearchParams();

  function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const formData = new FormData(event.currentTarget);
    const search = String(formData.get('search') ?? '');
    const status = String(formData.get('status') ?? '');
    const next = new URLSearchParams();
    if (search) next.set('search', search);
    if (status) next.set('status', status);
    router.push(`/doctors?${next.toString()}`);
  }

  return (
    <form onSubmit={onSubmit} className="flex flex-col gap-3 rounded-2xl bg-white p-4 shadow-sm ring-1 ring-slate-200 md:flex-row">
      <input
        name="search"
        defaultValue={params.get('search') ?? ''}
        placeholder="Search name or license"
        className="flex-1 rounded-xl border border-slate-300 px-4 py-2 outline-none focus:ring-2 focus:ring-slate-400"
      />
      <select
        name="status"
        defaultValue={params.get('status') ?? ''}
        className="rounded-xl border border-slate-300 px-4 py-2 outline-none focus:ring-2 focus:ring-slate-400"
      >
        <option value="">All statuses</option>
        <option value="Active">Active</option>
        <option value="Expired">Expired</option>
        <option value="Suspended">Suspended</option>
      </select>
      <button className="rounded-xl bg-slate-900 px-5 py-2 font-semibold text-white hover:bg-slate-700">Apply</button>
    </form>
  );
}
