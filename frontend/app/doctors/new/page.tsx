import { DoctorForm } from '@/components/doctors/DoctorForm';
import Link from 'next/link';

export default function NewDoctorPage() {
  return (
    <main className="mx-auto max-w-2xl space-y-6 p-6">
      <Link href="/doctors" className="text-sm font-semibold text-slate-600 hover:text-slate-900">← Back to doctors</Link>
      <div>
        <h1 className="text-3xl font-bold text-slate-900">Add Doctor</h1>
        <p className="text-slate-500">Create a new doctor license record.</p>
      </div>
      <DoctorForm />
    </main>
  );
}
