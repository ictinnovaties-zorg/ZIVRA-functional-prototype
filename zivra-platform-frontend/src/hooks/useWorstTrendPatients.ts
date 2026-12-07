import { useEffect, useState } from "react";
import {
  fetchGameSessions,
  GameSession,
} from "@/services/gamesession/SessionService";
import { fetchCompensationSeverityForSession } from "@/services/gamesession/CompensationService";
import { getInitials } from "@/components/ui/Avatar.tsx";
import { getPatientCompensationThresholds } from "@/services/settings/PatientSettingsService";

export type TrendLabel = "Worse" | "Declining" | "Stable";

export interface SessionSeverityPoint {
  sessionId: number;
  date: string;
  severity: "green" | "yellow" | "red";
}

export interface PatientTrendEntry {
  patientId: string;
  patientName: string;
  initials: string;
  sessionCount: number;
  trend: TrendLabel;
  trendColor: string;
  sparkPoints: SessionSeverityPoint[];
}

export function severityToColor(severity: string): "green" | "yellow" | "red" {
  if (severity === "low") return "green";
  if (severity === "medium") return "yellow";
  return "red";
}

export function computeSlope(points: SessionSeverityPoint[]): number {
  //OLS
  const n = points.length;
  if (n < 2) return 0;

  const scoreOf = (s: "green" | "yellow" | "red") =>
    s === "green" ? 0 : s === "yellow" ? 1 : 2;

  let sumX = 0,
    sumY = 0,
    sumXY = 0,
    sumX2 = 0;
  points.forEach((p, i) => {
    const y = scoreOf(p.severity);
    sumX += i;
    sumY += y;
    sumXY += i * y;
    sumX2 += i * i;
  });

  const denominator = n * sumX2 - sumX * sumX;
  if (denominator === 0) return 0;
  return (n * sumXY - sumX * sumY) / denominator;
}

export function computeTrend(points: SessionSeverityPoint[]): TrendLabel {
  if (points.length < 3) return "Stable"; // insufficient data guard
  const slope = computeSlope(points);
  if (slope >= 0.45) return "Worse";
  if (slope >= 0.1) return "Declining";
  return "Stable";
}

//↘→↗↓

export function trendMeta(trend: TrendLabel): { label: string; color: string } {
  switch (trend) {
    case "Worse":
      return { label: "↓ Worse", color: "var(--traffic-bright-red)" };
    case "Declining":
      return { label: "↘ Declining", color: "var(--traffic-bright-yellow)" };
    default:
      return { label: "→ Stable", color: "var(--traffic-bright-gray)" };
  }
}

export function scoreTrend(trend: TrendLabel): number {
  if (trend === "Worse") return 2;
  if (trend === "Declining") return 1;
  return 0;
}

const SEVEN_DAYS_MS = 50 * 24 * 60 * 60 * 1000; //testing with older data
//const SEVEN_DAYS_MS = 50 * 24 * 60 * 60 * 1000;

export function useWorstTrendPatients(topN = 4) {
  const [entries, setEntries] = useState<PatientTrendEntry[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;

    async function load() {
      try {
        setLoading(true);
        setError(null);

        const { data: allSessions } = await fetchGameSessions(1, 100);

        const cutoff = Date.now() - SEVEN_DAYS_MS;
        const recentSessions = allSessions.filter((s) => {
          const isRecent = new Date(s.sessionStart).getTime() >= cutoff;
          const isNotPaused = !s.patient.isTreatmentPaused;

          return isRecent && isNotPaused;
        });

        const byPatient = new Map<string, GameSession[]>();
        for (const session of recentSessions) {
          const id = session.patient.id;
          if (!byPatient.has(id)) byPatient.set(id, []);
          byPatient.get(id)!.push(session);
        }

        const patientEntries: PatientTrendEntry[] = []; //severity per patient per sesssion

        await Promise.all(
          Array.from(byPatient.entries()).map(async ([patientId, sessions]) => {
            const thresholds = await getPatientCompensationThresholds(patientId);
            //s sessions chronologically
            const sorted = [...sessions].sort(
              (a, b) =>
                new Date(a.sessionStart).getTime() -
                new Date(b.sessionStart).getTime(),
            );

            const sparkPoints: SessionSeverityPoint[] = await Promise.all(
              sorted.map(async (session) => {
                const severity =
                  await fetchCompensationSeverityForSession(session, thresholds);
                return {
                  sessionId: session.id,
                  date: session.sessionStart,
                  severity: severityToColor(severity),
                };
              }),
            );

            const trend = computeTrend(sparkPoints);
            const meta = trendMeta(trend);
            const { firstName, lastName } = sorted[0].patient;

            patientEntries.push({
              patientId,
              patientName: `${firstName} ${lastName}`,
              initials: getInitials(firstName, lastName),
              sessionCount: sessions.length,
              trend,
              trendColor: meta.color,
              sparkPoints,
            });
          }),
        );

        if (cancelled) return;

        const sorted = patientEntries
          .filter((e) => e.trend !== "Stable")
          .sort((a, b) => scoreTrend(b.trend) - scoreTrend(a.trend))
          .slice(0, topN);

        setEntries(sorted);
      } catch (e: unknown) {
        if (!cancelled) {
          setError(e instanceof Error ? e.message : "Unknown error");
        }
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
