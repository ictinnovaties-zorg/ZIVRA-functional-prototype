import {
  fetchPatientSessions,
  GameSession,
} from "@/services/gamesession/SessionService";
import { useEffect, useState } from "react";

export function usePatientSessions(patientId?: string) {
  const [sessions, setSessions] = useState<GameSession[]>([]);

  useEffect(() => {
    if (!patientId) return;

    const fetchSessions = async () => {
      const data = await fetchPatientSessions(patientId);
      setSessions(data.data);
    };

    fetchSessions();
  }, [patientId]);

  return sessions;
}
