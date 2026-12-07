import axios, { AxiosError } from "axios";
import { config } from "@/configs/AppConfig";

export interface UserDTO {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
}

export interface UpdateUserData {
  firstName: string;
  lastName: string;
  email: string;
}

export interface ServiceResponse<T = void> {
  success: boolean;
  message: string;
  data?: T;
}

const authHeader = () => ({
  Authorization: `Bearer ${localStorage.getItem("token")}`,
});

const parseError = (error: unknown, fallback: string): string => {
  if (axios.isAxiosError(error)) {
    const axiosError = error as AxiosError<{ message?: string; Message?: string; errors?: Record<string, string[]> }>;
    if (!axiosError.response) {
      return "Network error. Please check your connection and try again.";
    }
    const data = axiosError.response.data;
    if (data) {
      if (typeof data === "string") return data;
      if (data.errors) return Object.values(data.errors).flat().join(" ");
      return data.message ?? data.Message ?? fallback;
    }
  }
  return fallback;
};

export const UserManagementService = {
  async getAll(role: "patient" | "therapist"): Promise<ServiceResponse<UserDTO[]>> {
    const endpoint =
      role === "patient"
        ? config.endpoints.user.getAllPatients
        : config.endpoints.user.getAllTherapists;
    try {
      const response = await axios.get<UserDTO[]>(config.apiUrl + endpoint, {
        headers: authHeader(),
      });
      return { success: true, message: "", data: response.data };
    } catch (error) {
      return { success: false, message: parseError(error, "Failed to load users.") };
    }
  },

  async updateUser(id: string, data: UpdateUserData): Promise<ServiceResponse<UserDTO>> {
    try {
      const response = await axios.put<UserDTO>(
        config.apiUrl + config.endpoints.user.updateUser(id),
        data,
        { headers: authHeader() }
      );
      return { success: true, message: "User updated successfully.", data: response.data };
    } catch (error) {
      return { success: false, message: parseError(error, "Failed to save changes.") };
    }
  },

  async deleteUser(id: string): Promise<ServiceResponse> {
    try {
      await axios.delete(config.apiUrl + config.endpoints.user.deleteUser(id), {
        headers: authHeader(),
      });
      return { success: true, message: "User deleted successfully." };
    } catch (error) {
      return { success: false, message: parseError(error, "Failed to delete user.") };
    }
  },
};
