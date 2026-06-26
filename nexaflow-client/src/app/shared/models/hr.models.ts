export interface EmployeeDto {
  id: string;
  fullName: string;
  firstName: string;
  lastName: string;
  email?: string;
  phone?: string;
  department: string;
  position: string;
  hireDate: string;
  baseSalary: number;
  status: 'Active' | 'OnLeave' | 'Terminated';
  createdAt: string;
}

export interface CreateEmployeeDto {
  firstName: string;
  lastName: string;
  email?: string;
  phone?: string;
  nationalId?: string;
  department: string;
  position: string;
  hireDate: string;
  baseSalary: number;
  allowances: number;
}
