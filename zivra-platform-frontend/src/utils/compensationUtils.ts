import { CompensationInterval } from "@/services/gamesession/CompensationService";
import { GameSession } from "@/services/gamesession/SessionService";
import {calculateSessionDurationInSeconds} from "@/services/gamesession/sessionUtils";
import {Exercise} from "@/models/SessionData.ts";

export type CompensationSeverity = "none" | "low" | "medium" | "high";
export type TrafficLightState = "red" | "yellow" | "green" | "gray";

export interface CompensationThresholds {
  lowMax: number;
  mediumMax: number;
}

export const DEFAULT_COMPENSATION_THRESHOLDS: CompensationThresholds = {
  lowMax: 10, // 10%
  mediumMax: 45, // 45%
};

const SEVERITY_TO_TRAFFIC_LIGHT: Record<
    CompensationSeverity | string,
    TrafficLightState
> = {
  none: "gray",
  low: "green",
  medium: "yellow",
  high: "red",
};

/**
 * Calculates the duration of a given compensation interval.
 */
export function calculateCompensationDuration(
    intervals: CompensationInterval[],
): number {
  return intervals.reduce((total, { startTimeInSeconds, endTimeInSeconds }) => {
    return total + Math.max(0, endTimeInSeconds - startTimeInSeconds);
  }, 0);
}

export function calculateMergedCompensationDuration(
    segments: CompensationInterval[]
): number {
  const mergedSegments = mergeCompensationSegments(segments, 0);
  return calculateCompensationDuration(mergedSegments);
}

/**
 * Checks weather the game used for a session object supports the collection of compensation metrics.
 */
export function sessionGameSupportsCompensation(session: GameSession): boolean {
  const game = session?.game as { metricDefinitions?: { name?: string }[] } | undefined;

  return game?.metricDefinitions?.some(
      (metric) => metric?.name === "Compensation",
  ) ?? false;
}
/**
 * returns the severity for a specific duration of session.
 */
export function getCompensationSeverityForExercise(
    durationInSeconds: number,
    totalSessionDurationInSeconds: number,
    thresholds: CompensationThresholds = DEFAULT_COMPENSATION_THRESHOLDS
): CompensationSeverity {
  if (durationInSeconds === undefined || isNaN(durationInSeconds))
    return "none";
  if (durationInSeconds === 0) return "low";

  // fallback: duration is missing/0, fallback to the old absolute seconds logic to prevent "gray"
  if (!totalSessionDurationInSeconds || totalSessionDurationInSeconds === 0) {
    console.warn("Session duration missing or 0, falling back to absolute thresholds.");
    if (durationInSeconds < 30) return "low";
    if (durationInSeconds < 90) return "medium";
    return "high";
  }

  const percentage = (durationInSeconds / totalSessionDurationInSeconds) * 100;

  if (percentage < thresholds.lowMax) return "low";
  if (percentage < thresholds.mediumMax) return "medium";
  return "high";
}
/**
 * returns the status used for the traffic light status used for the TrafficLight component.
 */
export function mapSeverityToTrafficLight(
    severity: CompensationSeverity,
): TrafficLightState {
  if (!severity) return "gray";
  return SEVERITY_TO_TRAFFIC_LIGHT[severity] ?? "gray";
}

// matching the matrix of the compensation data
export interface CompensationSegment {
  type: 'left shoulder' | 'right shoulder';
  startTimeInSeconds: number;
  endTimeInSeconds: number;
}

// 2. Merging (Rule: Merge if gap <= 2 seconds or overlapping)
export const mergeCompensationSegments = (
    segments: CompensationInterval[],
    gapThresholdInSeconds: number = 2
): CompensationInterval[] => {
  if (!segments || segments.length === 0) return [];

  // Sort by start time, timeline from left to right
  const sorted = [...segments].sort((a, b) => a.startTimeInSeconds - b.startTimeInSeconds);

  const merged: CompensationInterval[] = [];
  let current = { ...sorted[0] };

  for (let i = 1; i < sorted.length; i++) {
    const next = sorted[i];

    // Calculate the gap between the end of current and start of next
    const gap = next.startTimeInSeconds - current.endTimeInSeconds;

    if (gap <= gapThresholdInSeconds) {
      // MERGE
      current.endTimeInSeconds = Math.max(current.endTimeInSeconds, next.endTimeInSeconds);
    } else {
      // PUSH & RESET
      merged.push(current);
      current = { ...next };
    }
  }

  merged.push(current);

  return merged;
};

// 3. Playhead State Checker (Returns true if playhead is inside a red zone)
export const isTimeInCompensation = (
    currentTime: number,
    mergedSegments: CompensationInterval[]
): boolean => {
  return mergedSegments.some(
      (seg) => currentTime >= seg.startTimeInSeconds && currentTime <= seg.endTimeInSeconds
  );
};

export function getSessionCompensationSeverity(
    session: GameSession,
    compensationMap: Record<number, CompensationInterval[]>,
    thresholds: CompensationThresholds = DEFAULT_COMPENSATION_THRESHOLDS
): CompensationSeverity {
  if (!(session.id in compensationMap)) {
    return "none"; // show gray while loading or if missing
  }

  const allIntervals = compensationMap[session.id] ?? [];
  const total = calculateCompensationDuration(allIntervals);

  const totalSessionDuration = getSessionDurationInSeconds(session);

  return getCompensationSeverityForExercise(total, totalSessionDuration, thresholds);
}

export function getAverageCompensationSeverity(
    sessions: GameSession[],
    compensationMap: Record<number, CompensationInterval[]>,
    lastN: number = 10,
    thresholds: CompensationThresholds = DEFAULT_COMPENSATION_THRESHOLDS
): CompensationSeverity {
  const recentSessions = [...sessions].sort((a, b) => new Date(b.sessionStart).getTime() - new Date(a.sessionStart).getTime(),).slice(0, lastN);

  if (recentSessions.length === 0) return "none";

  const SEVERITY_SCORE: Record<CompensationSeverity, number> = {
    none: 0,
    low: 1,
    medium: 2,
    high: 3,
  };

  const scores = recentSessions.map((session) => SEVERITY_SCORE[getSessionCompensationSeverity(session, compensationMap, thresholds)],);

  const average = scores.reduce((sum, s) => sum + s, 0) / scores.length;
  if (average === 0) return "none";
  if (average < 1.5) return "low";
  if (average < 2.5) return "medium";
  return "high";
}

export function joinUrl(base: string, path: string) {
  return `${base.replace(/\/+$/, "")}/${path.replace(/^\/+/, "")}`;
}

export function parseDurationToSeconds(durationStr: string | undefined | null): number {
  if (!durationStr) return 0;

  const parts = durationStr.split(":").map(Number);

  if (parts.length === 3) {
    return (parts[0] * 3600) + (parts[1] * 60) + (parts[2] || 0);
  } else if (parts.length === 2) {
    return (parts[0] * 60) + (parts[1] || 0);
  }

  const parsed = parseFloat(durationStr);
  return isNaN(parsed) ? 0 : parsed;
}

export function getSessionDurationInSeconds(session: {
  sessionStart?: string;
  duration?: string;
  exercises?: Exercise[];
}): number {
  if (session.sessionStart && session.exercises && session.exercises.length > 0) {
    return calculateSessionDurationInSeconds(session.sessionStart, session.exercises);
  }
  //fallback:parse string duration
  if (session.duration) {
    return parseDurationToSeconds(session.duration);
  }
  return 0;
}