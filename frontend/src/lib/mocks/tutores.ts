export type Tutor = {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
  telefono: string;
  email: string;
  parentescoId: number;
  parentesco: string;
};

export type Student = {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
  grado: string;
  grupo: string;
};

export const parentescos = [
  { id: 1, tipo: 'Padre' },
  { id: 2, tipo: 'Madre' },
  { id: 3, tipo: 'Tutor Legal' },
  { id: 4, tipo: 'Abuelo(a)' },
  { id: 5, tipo: 'Tío(a)' },
];

export const mockStudents: Student[] = [
  { curp: 'LORU080315HSRPRRA1', nombres: 'Uriel', apellidoPaterno: 'López', apellidoMaterno: 'Rodríguez', grado: '3', grupo: 'A' },
  { curp: 'DOPT090721MSRMDRA2', nombres: 'Teresa', apellidoPaterno: 'Padilla', apellidoMaterno: 'Domínguez', grado: '2', grupo: 'F' },
  { curp: 'PERR100214MSRRSSA3', nombres: 'Rosa María', apellidoPaterno: 'Pérez', apellidoMaterno: 'Ramírez', grado: '2', grupo: 'D' },
  { curp: 'TONE090508HSRRVRA4', nombres: 'Ernesto', apellidoPaterno: 'Torres', apellidoMaterno: 'Navarro', grado: '1', grupo: 'A' },
  { curp: 'MEYT181023MSRRETS2', nombres: 'Tulio Enrique', apellidoPaterno: 'Méndez', apellidoMaterno: 'Yaniguí', grado: '3', grupo: 'A' },
  { curp: 'CAPY091017MSRHRDA6', nombres: 'Yadira', apellidoPaterno: 'Chávez', apellidoMaterno: 'Parra', grado: '2', grupo: 'C' },
  { curp: 'GORF080930HSRNLNA7', nombres: 'Fernando Ignacio', apellidoPaterno: 'González', apellidoMaterno: 'Ramírez', grado: '2', grupo: 'B' },
  { curp: 'FEMP110412MSRRRLA8', nombres: 'Pamela', apellidoPaterno: 'Fernández', apellidoMaterno: 'Morales', grado: '1', grupo: 'E' },
];

export const mockTutors: Tutor[] = [
  { curp: 'MARA850101HDFRRL01', nombres: 'Raúl', apellidoPaterno: 'Martínez', apellidoMaterno: 'Rosas', telefono: '6181234567', email: 'raul@mail.com', parentescoId: 1, parentesco: 'Padre' },
  { curp: 'LOAJ850202MDFPRL02', nombres: 'Julia', apellidoPaterno: 'López', apellidoMaterno: 'Arriaga', telefono: '6187654321', email: 'julia@mail.com', parentescoId: 2, parentesco: 'Madre' },
  { curp: 'GAPE780303HDFRNN03', nombres: 'Enrique', apellidoPaterno: 'García', apellidoMaterno: 'Pineda', telefono: '6181112233', email: 'enrique@mail.com', parentescoId: 3, parentesco: 'Tutor Legal' },
];

export function delay(ms = 700 + Math.random() * 600) {
  return new Promise((r) => setTimeout(r, ms));
}

export async function mockFetchTutorsByStudent(curp: string): Promise<Tutor[]> {
  await delay();
  // Devuelve los 3 de mock para cualquier alumno
  return mockTutors;
}

export async function mockFetchStudents(filters: { grado?: string; grupo?: string; searchQuery?: string } = {}): Promise<Student[]> {
  await delay();
  return mockStudents.filter((s) => {
    if (filters.grado && s.grado !== filters.grado) return false;
    if (filters.grupo && s.grupo !== filters.grupo) return false;
    if (filters.searchQuery) {
      const q = filters.searchQuery.toLowerCase();
      const full = `${s.nombres} ${s.apellidoPaterno} ${s.apellidoMaterno}`.toLowerCase();
      if (!full.includes(q) && !s.curp.toLowerCase().includes(q)) return false;
    }
    return true;
  });
}

export async function mockSaveTutor(data: any): Promise<{ ok: true; message: string }> {
  await delay();
  // 80% éxito, 20% error
  if (Math.random() < 0.8) {
    return { ok: true, message: 'Tutor guardado exitosamente' };
  }
  throw new Error('No se pudo guardar el tutor. Intenta de nuevo.');
}