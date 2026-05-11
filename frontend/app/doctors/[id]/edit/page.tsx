import { getDoctorById } from '@/lib/api';
import { DoctorForm } from '@/components/doctors/DoctorForm';
import Link from 'next/link';

type EditDoctorPageProps = {
  params: Promise<{
    id: string;
  }>;
};

export default async function EditDoctorPage({
  params,
}: EditDoctorPageProps) {
  const { id } = await params;

  const doctor = await getDoctorById(id);

  return (
    <main className="mx-auto max-w-2xl space-y-6 p-6">
      <Link
        href="/doctors"
        className="text-sm font-semibold text-slate-600 hover:text-slate-900"
      >
        ← Back to doctors
      </Link>

      <div>
        <h1 className="text-3xl font-bold text-slate-900">
          Edit Doctor
        </h1>
        <p className="text-slate-500">
          Update doctor license information.
        </p>
      </div>

      <DoctorForm doctor={doctor} />
    </main>
  );
}