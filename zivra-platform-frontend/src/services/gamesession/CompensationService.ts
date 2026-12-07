import axios from "axios";
import {
  calculateCompensationDuration,
  getCompensationSeverityForExercise,
  CompensationThresholds,
  DEFAULT_COMPENSATION_THRESHOLDS
} from "@/utils/compensationUtils";
import { config } from "@/configs/AppConfig";
import { getSessionDurationInSeconds } from "@/utils/compensationUtils";
import {Exercise} from "@/models/SessionData.ts";


export type CompensationType = "left shoulder" | "right shoulder";

export interface CompensationInterval {
  startTimeInSeconds: number;
  endTimeInSeconds: number;
  bodypart: string;
  id: number;
  compensationType: string;
  note: string;
}

export interface BackendCompensationValue {
  id: number;
  startDateTime: string;
  endDateTime: string;
  bodypart: {
    id: number;
    name: string;
  };
  compensationType: {
    id: number;
    type: string;
  };
  note: string;
}

const parseDateSafely = (dateStr: string | undefined | null): number => {
  if (!dateStr) return NaN;
  const isoStr = dateStr.replace(" ", "T");
  return new Date(isoStr).getTime() / 1000;
};

export const fetchCompensationIntervalsForSession = async (session: {
  id: number;
  sessionStart: string;
}): Promise<CompensationInterval[]> => {
  if (!session?.id) return [];
  return await fetchSessionCompensationValues(session.id, session.sessionStart);
};


export async function fetchCompensationSeverityForSession(session: {
    id: number;
    sessionStart: string;
    duration?: string;
    exercises?: Exercise[];
}, thresholds: CompensationThresholds = DEFAULT_COMPENSATION_THRESHOLDS) {
    const intervals = await fetchCompensationIntervalsForSession(session);
    const totalDuration = calculateCompensationDuration(intervals);

    const totalSessionDuration = getSessionDurationInSeconds(session);

    return getCompensationSeverityForExercise(totalDuration, totalSessionDuration, thresholds);
}

export async function fetchSessionCompensationValues(
  sessionId: number,
  sessionStartDateTime: string
): Promise<CompensationInterval[]> {
  try {
    const token = localStorage.getItem("token");
    if (!token) throw new Error("No access");

    const baseUrl = config.apiUrl.replace(/\/+$/, "");

    const response = await axios.get<BackendCompensationValue[]>(
      `${baseUrl}/api/GameSession/GetCompensationBySessionId/${sessionId}`,
      {
        headers: { Authorization: `Bearer ${token}` },
      },
    );

    const sessionStartUnix = parseDateSafely(sessionStartDateTime);

    return response.data
      .map((item) => {
        const startUnix = parseDateSafely(item.startDateTime);
        const endUnix = parseDateSafely(item.endDateTime);

        const duration =
          isNaN(startUnix) || isNaN(endUnix) ? 0 : Math.max(0, endUnix - startUnix);

        let relativeStart = 0;
        if (!isNaN(startUnix) && !isNaN(sessionStartUnix)) {
          relativeStart = Math.max(0, startUnix - sessionStartUnix);
        } else if (!isNaN(startUnix)) {
          relativeStart = startUnix;
        }

        return {
          startTimeInSeconds: relativeStart,
          endTimeInSeconds: relativeStart + duration,
          bodypart: (item.bodypart?.name?.toLowerCase() as CompensationType) || "left shoulder",
          id: item.id,
          compensationType: (item.compensationType?.type?.toLowerCase()) || "shoulder elevation",
          note: item.note,
        };
      })
      .sort((a, b) => {
        if (a.startTimeInSeconds !== b.startTimeInSeconds) {
          return a.startTimeInSeconds - b.startTimeInSeconds;
        }
        return a.endTimeInSeconds - b.endTimeInSeconds;
      });
  } catch (error) {
    console.error(`Failed to fetch compensation intervals for session ${sessionId}:`, error);
    return [];
  }
}

export type CompensationDefinitionsDTO = {
  bodyparts: string[];
  compensationTypes: string[];
};

export const fetchCompensationDefinitions =
  async (): Promise<CompensationDefinitionsDTO> => {
    const token = localStorage.getItem("token");
    if (!token) throw new Error("No access");

    const url = `${config.apiUrl}${config.endpoints.session.getCompensationDefinitions}`;
        try {
    const response = await axios.get<CompensationDefinitionsDTO[]>(url, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    });

    const arr = response.data;
    const first = arr?.[0];
    if (!first) throw new Error("Compensation definitions response was empty");

    return first;
  } catch (error) {
            if (axios.isAxiosError(error) && error.response) {
                const text = JSON.stringify(error.response.data).slice(0, 300);
                throw new Error(
                    `Error retrieving compensation definitions (${error.response.status}): ${text}`
                );
            }
            throw error;
        }
    };

export async function deleteCompensationValue(compensationValueId: number): Promise<void> {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("No access");

  const baseUrl = config.apiUrl.replace(/\/+$/, "");
  const template = config.endpoints.session.deleteCompensationValue;

  const path = template.replace(
    "{compensationValueId}",
    encodeURIComponent(String(compensationValueId)),
  );

  await axios.delete(`${baseUrl}/${path.replace(/^\/+/, "")}`, {
    headers: { Authorization: `Bearer ${token}` },
  });
}