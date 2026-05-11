import { getDoctors } from '@/lib/api';
import { DoctorFilters } from '@/components/doctors/DoctorFilters';
import { DoctorTable } from '@/components/doctors/DoctorTable';
import Link from 'next/link';

type DoctorsPageProps = {
  searchParams: Promise<{
    search?: string;
    status?: string;
  }>;
};

export default async function DoctorsPage({
  searchParams,
}: DoctorsPageProps) {
  const params = await searchParams;

  const doctors = await getDoctors(
    params.search,
    params.status
  );

  return (
    <main className="mx-auto max-w-6xl space-y-6 p-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold text-slate-900">
            Doctor Licenses
          </h1>
          <p className="text-slate-500">
            Manage medical licenses, expiry status, and suspension state.
          </p>
        </div>

        <Link
          href="/doctors/new"
          className="rounded-xl bg-slate-900 px-5 py-2 font-semibold text-white hover:bg-slate-700"
        >
          Add Doctor
        </Link>
      </div>

      <DoctorFilters />

      <DoctorTable doctors={doctors} />
    </main>
  );
}