import { ApiResult, Doctor, DoctorStatus } from './types';

const API_BASE_URL =
  process.env.NEXT_PUBLIC_API_URL ?? 'http://127.0.0.1:5001/api';

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const url = `${API_BASE_URL}${path}`;

  const response = await fetch(url, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...(init?.headers ?? {}),
    },
    cache: 'no-store',
  });

  let payload: ApiResult<T> | null = null;

  try {
    payload = (await response.json()) as ApiResult<T>;
  } catch {
    throw new Error(`Invalid API response from ${url}`);
  }

  if (!response.ok || !payload.success) {
    throw new Error(payload.message || `API request failed: ${response.status}`);
  }

  return payload.data;
}

export async function getDoctors(search?: string, status?: string) {
  const params = new URLSearchParams();

  if (search) {
    params.set('search', search);
  }

  if (status) {
    params.set('status', status);
  }

  const query = params.toString();

  return request<Doctor[]>(`/doctors${query ? `?${query}` : ''}`);
}

export async function getDoctorById(id: string) {
  return request<Doctor>(`/doctors/${id}`);
}

export type CreateDoctorInput = {
  fullName: string;
  email: string;
  specialization: string;
  licenseNumber: string;
  licenseExpiryDate: string;
};

export type UpdateDoctorInput = Partial<CreateDoctorInput> & {
  status?: DoctorStatus;
};

export async function createDoctor(input: CreateDoctorInput) {
  return request<Doctor>('/doctors', {
    method: 'POST',
    body: JSON.stringify(input),
  });
}

export async function updateDoctor(id: string, input: UpdateDoctorInput) {
  return request<Doctor>(`/doctors/${id}`, {
    method: 'PUT',
    body: JSON.stringify(input),
  });
}

export async function updateDoctorStatus(id: string, status: DoctorStatus) {
  return request<Doctor>(`/doctors/${id}/status`, {
    method: 'PATCH',
    body: JSON.stringify({ status }),
  });
}

export async function deleteDoctor(id: string) {
  return request<{ id: string }>(`/doctors/${id}`, {
    method: 'DELETE',
  });
}