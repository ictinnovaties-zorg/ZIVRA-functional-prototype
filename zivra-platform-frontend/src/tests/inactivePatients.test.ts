import { describe, test, expect, vi } from "vitest";
import { computeInactivePatients } from "@/hooks/useInactivePatients";
import { GameSession } from "@/services/gamesession/SessionService";

vi.mock("@/components/ui/Avatar", () => ({
  getInitials: (first: string, last: string) =>
    `${first[0]}${last[0]}`.toUpperCase(),
}));

function session(
  patientId: string,
  first: string,
  last: string,
  start: string,
) {
  return {
    sessionStart: start,
    patient: { id: patientId, firstName: first, lastName: last },
  };
}

describe("computeInactivePatients", () => {
  test("filters <= 7 days cutoff, uses latest session per patient, sorts desc, slices topN", () => {
    const nowMs = new Date("2026-03-18T12:00:00.000Z").getTime();

    const sessions = [
      session("A", "Alice", "Able", "2026-03-10T12:00:00.000Z"), // 8 days => inactive
      session("B", "Bob", "Baker", "2026-03-01T12:00:00.000Z"), // 17 days => inactive
      session("C", "Cara", "Cane", "2026-03-17T12:00:00.000Z"), // 1 day => active

      session("D", "Dan", "Dove", "2026-02-01T12:00:00.000Z"),
      session("D", "Dan", "Dove", "2026-03-09T12:00:00.000Z"), // 9 days => inactive
    ];

    const therapistPatientIds = new Set(["A", "B", "C", "D"]);

    const top2 = computeInactivePatients(
      sessions as GameSession[],
      therapistPatientIds,
      nowMs,
      2,
    );

    expect(top2).toEqual([
      {
        patientId: "B",
        patientName: "Bob Baker",
        initials: "BB",
        lastSessionDate: "2026-03-01T12:00:00.000Z",
        daysInactive: 17,
        isTreatmentPaused: undefined,
      },
      {
        patientId: "D",
        patientName: "Dan Dove",
        initials: "DD",
        lastSessionDate: "2026-03-09T12:00:00.000Z",
        daysInactive: 9,
        isTreatmentPaused: undefined,
      },
    ]);
  });

  test("only includes patients assigned to the therapist", () => {
    const nowMs = new Date("2026-03-18T12:00:00.000Z").getTime();

    const sessions = [
      session("A", "Alice", "Able", "2026-03-10T12:00:00.000Z"), // 8 days
      session("B", "Bob", "Baker", "2026-03-01T12:00:00.000Z"), // 17 days
      session("C", "Cara", "Cane", "2026-03-17T12:00:00.000Z"), // 1 day
    ];

    const therapistPatientIds = new Set(["A", "B"]);

    const result = computeInactivePatients(
      sessions as GameSession[],
      therapistPatientIds,
      nowMs,
      10,
    );

    // Should only contain A and B, not C
    expect(result.map((e) => e.patientId)).toEqual(["B", "A"]);
  });
});