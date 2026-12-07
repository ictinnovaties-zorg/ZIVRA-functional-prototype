import { getUserRoleFromToken } from "@/services/auth/AuthService";
import { jwtDecode } from "jwt-decode";

export const getUserIdFromToken = (token: string): string | null => {
  try {
    const decodedToken = jwtDecode<Record<string, unknown>>(token);
    return (
      (decodedToken["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] as string) ||
      (decodedToken.sub as string) ||
      (decodedToken.nameid as string) ||
      null
    );
  } catch (error) {
    console.error("Failed to decode token:", error);
    return null;
  }
};

export const getUserRole = (): string | null => {
  const token = localStorage.getItem("token");
  if (token) {
    return getUserRoleFromToken(token);
  }
  return null;
};

export const getUserId = (): string | null => {
  const token = localStorage.getItem("token");
  if (token) {
    return getUserIdFromToken(token);
  }
  return null;
};
