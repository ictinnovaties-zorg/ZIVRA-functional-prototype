import axios, { AxiosError } from "axios";
import { config } from "@/configs/AppConfig";

export interface RegisterData {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

export interface RegisterResponse {
  success: boolean;
  message: string;
}

const handleRegistrationError = (error: unknown): RegisterResponse => {
  if (axios.isAxiosError(error)) {
    const axiosError = error as AxiosError<
      { message?: string; Message?: string; errors?: Record<string, string[]> }
    >;
    if (!axiosError.response) {
      return { success: false, message: "Network error. Please check your connection and try again." };
    }
    const data = axiosError.response.data;
    if (data) {
      if (typeof data === "string") {
        return { success: false, message: data };
      }
      if (data.errors) {
        const errorMessages = Object.values(data.errors).flat();
        return { success: false, message: errorMessages.join(" ") };
      }
      const message = data.message ?? data.Message ?? "Registration failed.";
      return { success: false, message };
    }
  }
  return { success: false, message: "An unexpected error occurred. Please try again." };
};

const authHeader = () => ({
  Authorization: `Bearer ${localStorage.getItem("token")}`,
});

export const RegisterService = {
  async registerPatient(data: RegisterData): Promise<RegisterResponse> {
    try {
      const response = await axios.post(
        `${config.apiUrl}${config.endpoints.auth.registerPatient}`,
        data,
        { headers: authHeader() }
      );
      return {
        success: true,
        message: response.data?.Message ?? "Registration successful!",
      };
    } catch (error) {
      return handleRegistrationError(error);
    }
  },

  async registerTherapist(data: RegisterData): Promise<RegisterResponse> {
    try {
      const response = await axios.post(
        `${config.apiUrl}${config.endpoints.auth.registerTherapist}`,
        data,
        { headers: authHeader() }
      );
      return {
        success: true,
        message: response.data?.Message ?? "Registration successful!",
      };
    } catch (error) {
      return handleRegistrationError(error);
    }
  },

  async registerAdministrator(data: RegisterData): Promise<RegisterResponse> {
    try {
      const response = await axios.post(
        `${config.apiUrl}${config.endpoints.auth.registerAdministrator}`,
        data,
        { headers: authHeader() }
      );
      return {
        success: true,
        message: response.data?.Message ?? "Registration successful!",
      };
    } catch (error) {
      return handleRegistrationError(error);
    }
  },
};
