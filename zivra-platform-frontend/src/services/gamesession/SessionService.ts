import { config } from "@/configs/AppConfig";
import { SessionData } from "@/models/SessionData";
import { calculateSessionDuration } from "@/services/gamesession/sessionUtils";
import axios from "axios";
import { joinUrl } from "@/utils/compensationUtils";

export interface GameSession {
  id: number;
  patient: {
    id: string;
    firstName: string;
    lastName: string;
    isTreatmentPaused: boolean;
  };
  game: { name: string };
  sessionStart: string;
  duration: string;
  category: string;
  device: string;
  exercises: [];
}

export const fetchGameSessions = async (
  page = 1,
  limit = 5,
): Promise<{ data: GameSession[]; total: number }> => {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("Log in to continue.");

  const url = `${config.apiUrl}${config.endpoints.session.getAllSessions}?page=${page}&limit=${limit}`;

  const response = await fetch(url, {
    method: "GET",
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
  });

  if (!response.ok) {
    throw new Error(`Error: ${response.statusText}`);
  }

  const data = await response.json();
  console.log(`Page ${page} (limit ${limit}) - received:`, data.data.length);
  return { data: data.data, total: data.total };
};

export const fetchPatientSessions = async (
  patientId: string,
): Promise<{ data: GameSession[]; total: number }> => {
  //if (!patientId) throw new Error("Patient ID is required");

  const token = localStorage.getItem("token");
  if (!token) throw new Error("Log in to continue.");

  const url = `${config.apiUrl}${config.endpoints.session.getAllSessionsFromPatient}?patientId=${patientId}`;
  console.log(url);

  const response = await fetch(url, {
    method: "GET",
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
  });

  if (!response.ok) {
    throw new Error(`Error: ${response.statusText}`);
  }

  const data = await response.json();
  console.log(`Fetched ${data.length} sessions for patient ${patientId}`);

  return { data, total: data.length };
};

export const fetchSessionDetails = async (
  sessionId: string,
  patientId: string,
): Promise<SessionData | null> => {
  if (!patientId) throw new Error("Patient ID is required");

  const token = localStorage.getItem("token");
  if (!token) throw new Error("No access");

  const url = `${config.apiUrl}${config.endpoints.session.getSessionDetails}?patientId=${patientId}&sessionId=${sessionId}`;

  console.log(token);
  const response = await fetch(url, {
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
  });

  if (!response.ok) {
    throw new Error("Error retrieving session details");
  }

  return await response.json();
};

export const SendCompensatoinEventsForSession = async (
  compensationValues: object[], //TODO REPLACE WITH ACTUAL COMPENATION EVENT TYPE
) => {
  try {
    const token = localStorage.getItem("token");
    if (!token) throw new Error("No access");

    const url = `${config.apiUrl}${config.endpoints.session.sendCompensationEvents}`;

    const response = await axios.post(
      url,
      {
        compensationValues,
      },
      {
        headers: {
          Authorization: `Bearer ${token}`,
          "Content-Type": "application/json",
        },
      },
    );

    return await response.data;
  } catch (error) {
    console.error("Error sending compensation events:", error);
    throw error;
  }
};

export const fetchAndFormatSessions = async (
  pageNumber: number,
  pageSize: number,
): Promise<GameSession[]> => {
  const { data } = await fetchGameSessions(pageNumber, pageSize);
  return data.map((session) => ({
    ...session,
    duration: calculateSessionDuration(session.sessionStart, session.exercises),
  }));
};

export type CompensationMomentItem = {
  bodyPart: string;
  compensationType: string;
  startDateTime: string;
  endDateTime: string;
  note: string;
};

export const addCompensationMoment = async (
  sessionId: number,
  item: CompensationMomentItem,
): Promise<void> => {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("Log in to continue.");

  const base = joinUrl(
    config.apiUrl,
    config.endpoints.session.addCompensationValue,
  );
  const url = `${base}?sessionId=${encodeURIComponent(String(sessionId))}`;

  const response = await fetch(url, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
    body: JSON.stringify(item),
  });

  if (!response.ok) {
    const text = await response.text();
    throw new Error(text || `Error: ${response.statusText}`);
  }
};
export type UpdateCompensationValueDTO = {
  startDateTime?: string;
  endDateTime?: string;
  bodypart?: string;
  compensationType?: string;
  note?: string;
};

export const patchCompensationValue = async (
  compensationValueId: number,
  dto: UpdateCompensationValueDTO,
): Promise<void> => {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("Log in to continue.");

  const template = joinUrl(
    config.apiUrl,
    config.endpoints.session.updateCompensationValue,
  );
  const url = template.replace(
    "{compensationValueId}",
    encodeURIComponent(String(compensationValueId)),
  );

  try {
    await axios.patch(url, dto, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });
  } catch (error) {
    if (axios.isAxiosError(error) && error.response) {
      const errorData = error.response.data;
      const text =
        typeof errorData === "string" ? errorData : JSON.stringify(errorData);
      throw new Error(text || `Error: ${error.response.statusText}`);
    }
    throw error;
  }
};

export const fetchActiveSessionState = async (): Promise<
  "ONGOING" | "COMPLETED"
> => {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("Log in to continue.");

  const url = `${config.apiUrl}${config.endpoints.session.getActiveSessionState}`;

  const response = await axios.get(url, {
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
  });

  const sessionstate = response.data.sessionState;

  return sessionstate;
};
