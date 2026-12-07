import { Patient, PatientService } from "@/services/patient/PatientService";
import { useEffect, useState } from "react";

export function usePatient(id?: string) {
  const [patient, setPatient] = useState<Patient | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;

    const fetchPatient = async () => {
      try {
        const patients = await PatientService.fetchPatients();
        const selected = patients.find((p) => p.id === id);

        if (!selected) {
          setError("Patient not found");
          return;
        }

        setPatient(selected);
      } catch {
        setError("Failed to load patient");
      } finally {
        setLoading(false);
      }
    };

    fetchPatient();
  }, [id]);

  return { patient, loading, error };
}
