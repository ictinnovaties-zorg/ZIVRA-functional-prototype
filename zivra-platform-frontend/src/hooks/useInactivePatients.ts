import type { GameSession } from "@/services/gamesession/SessionService";
import { getInitials } from "@/components/ui/Avatar";
import { useEffect, useState } from "react";
import { fetchGameSessions } from "@/services/gamesession/SessionService";
import { PatientService } from "@/services/patient/PatientService";

export interface InactivePatientEntry {
  patientId: string;
  patientName: string;
  initials: string;
  lastSessionDate: string;
  daysInactive: number;
  isTreatmentPaused: boolean;
}

const DAY_MS = 24 * 60 * 60 * 1000;
export const SEVEN_DAYS_MS = 7 * DAY_MS;

export function daysBetween(nowMs: number, pastMs: number) {
  return Math.floor((nowMs - pastMs) / DAY_MS);
}

export function computeInactivePatients(
  sessions: GameSession[],
  therapistPatientIds: Set<string>,
  nowMs: number,
  topN: number,
): InactivePatientEntry[] {
  const cutoffMs = nowMs - SEVEN_DAYS_MS;

  const latestByPatient: Record<string, GameSession> = {};

  for (const s of sessions) {
    if (!therapistPatientIds.has(s.patient.id)) {
      continue;
    }

    const patientId = s.patient.id;
    const cur = latestByPatient[patientId];
    if (!cur) {
      latestByPatient[patientId] = s;
      continue;
    }
    if (
      new Date(s.sessionStart).getTime() > new Date(cur.sessionStart).getTime()
    ) {
      latestByPatient[patientId] = s;
    }
  }

  const inactive: InactivePatientEntry[] = [];

  for (const patientId of Object.keys(latestByPatient)) {
    const latest = latestByPatient[patientId];
    const lastMs = new Date(latest.sessionStart).getTime();

    if (lastMs <= cutoffMs) {
      const { firstName, lastName } = latest.patient;
      inactive.push({
        patientId,
        patientName: `${firstName} ${lastName}`,
        initials: getInitials(firstName, lastName),
        lastSessionDate: latest.sessionStart,
        daysInactive: daysBetween(nowMs, lastMs),
        isTreatmentPaused: latest.patient.isTreatmentPaused,
      });
    }
  }

  inactive.sort((a, b) => b.daysInactive - a.daysInactive);
  return inactive.slice(0, topN);
}

export function useInactivePatients(topN = 4) {
  const [entries, setEntries] = useState<InactivePatientEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    async function load() {
      try {
        setLoading(true);
        setError(null);

        const therapistPatients = await PatientService.fetchPatients();
        const therapistPatientIds = new Set(therapistPatients.map((p) => p.id));

        const { data: sessions } = await fetchGameSessions(1, 5000);
        const nowMs = Date.now();

        const top = computeInactivePatients(
          sessions,
          therapistPatientIds,
          nowMs,
          topN,
        );
        if (!cancelled) setEntries(top);
      } catch (e: unknown) {
        if (!cancelled)
          setError(e instanceof Error ? e.message : "Unknown error");
      } finally {
        if (!cancelled) setLoading(false);
      }
    }

    load();
    return () => {
      cancelled = true;
    };
  }, [topN]);

  return { entries, loading, error };
}