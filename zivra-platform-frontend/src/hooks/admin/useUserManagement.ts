import { useState, useEffect, useCallback } from "react";
import {
  UserManagementService,
  UserDTO,
  UpdateUserData,
  ServiceResponse,
} from "@/services/admin/UserManagementService";

export type UserTab = "all" | "therapist" | "patient";

export interface TaggedUser extends UserDTO {
  role: "Therapist" | "Patient";
}

export const useUserManagement = () => {
  const [tab, setTab] = useState<UserTab>("all");
  const [therapists, setTherapists] = useState<TaggedUser[]>([]);
  const [patients, setPatients] = useState<TaggedUser[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchUsers = useCallback(async () => {
    setLoading(true);
    setError(null);
    const [therapistResult, patientResult] = await Promise.all([
      UserManagementService.getAll("therapist"),
      UserManagementService.getAll("patient"),
    ]);
    if (!therapistResult.success || !patientResult.success) {
      setError(therapistResult.message || patientResult.message);
    } else {
      setTherapists(therapistResult.data!.map((u) => ({ ...u, role: "Therapist" as const })));
      setPatients(patientResult.data!.map((u) => ({ ...u, role: "Patient" as const })));
    }
    setLoading(false);
  }, []);

  useEffect(() => {
    fetchUsers();
  }, [fetchUsers]);

  const users: TaggedUser[] =
    tab === "all"
      ? [...therapists, ...patients]
      : tab === "therapist"
      ? therapists
      : patients;

  const handleDelete = async (id: string): Promise<ServiceResponse> => {
    const result = await UserManagementService.deleteUser(id);
    if (result.success) {
      setTherapists((prev) => prev.filter((u) => u.id !== id));
      setPatients((prev) => prev.filter((u) => u.id !== id));
    }
    return result;
  };

  const handleUpdate = async (id: string, data: UpdateUserData): Promise<ServiceResponse<UserDTO>> => {
    const result = await UserManagementService.updateUser(id, data);
    if (result.success && result.data) {
      const patch = (list: TaggedUser[]) =>
        list.map((u) => (u.id === id ? { ...u, ...result.data } : u));
      setTherapists(patch);
      setPatients(patch);
    }
    return result;
  };

  return {
    tab,
    setTab,
    users,
    loading,
    error,
    refreshUsers: fetchUsers,
    handleDelete,
    handleUpdate,
  };
};
