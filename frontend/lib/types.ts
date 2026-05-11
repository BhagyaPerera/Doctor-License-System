export type DoctorStatus = 'Active' | 'Expired' | 'Suspended' | 1 | 2 | 3;

export type Doctor = {
  id: string;
  fullName: string;
  email: string;
  specialization: string;
  licenseNumber: string;
  licenseExpiryDate: string;
  status: DoctorStatus;
  createdDate: string;
};

export type ApiResult<T> = {
  success: boolean;
  data: T;
  message: string;
};

export function normalizeStatus(status: DoctorStatus): 'Active' | 'Expired' | 'Suspended' {
  if (status === 1) return 'Active';
  if (status === 2) return 'Expired';
  if (status === 3) return 'Suspended';
  return status;
}
