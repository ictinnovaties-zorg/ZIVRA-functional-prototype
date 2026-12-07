import { expect, test, describe } from "vitest";
import {
    severityToColor,
    computeSlope,
    computeTrend,
    trendMeta,
    scoreTrend,
} from "@/hooks/useWorstTrendPatients";
import { SessionSeverityPoint } from "@/hooks/useWorstTrendPatients";

//helpers

function pts(severities: ("green" | "yellow" | "red")[]): SessionSeverityPoint[] {
    return severities.map((severity, i) => ({
        sessionId: i,
        date: `2026-02-${10 + i}T00:00:00Z`,
        severity,
    }));
}

describe("severityToColor", () => {
    test("low → green", () => expect(severityToColor("low")).toBe("green"));
    test("medium → yellow", () => expect(severityToColor("medium")).toBe("yellow"));
    test("high → red", () => expect(severityToColor("high")).toBe("red"));
    test("unknown → red (fallback)", () => expect(severityToColor("unknown")).toBe("red"));
});


describe("computeSlope", () => {
    test("returns 0 for fewer than 2 points", () => {
        expect(computeSlope(pts(["green"]))).toBe(0);
        expect(computeSlope(pts([]))).toBe(0);
    });

    test("returns 0 for a flat line (all same severity)", () => {
        expect(computeSlope(pts(["green", "green", "green"]))).toBe(0);
        expect(computeSlope(pts(["red", "red", "red"]))).toBe(0);
    });

    test("returns a positive slope for a rising trend", () => {
        const slope = computeSlope(pts(["green", "yellow", "red"]));
        expect(slope).toBeGreaterThan(0);
    });

    test("returns a negative slope for a falling trend", () => {
        const slope = computeSlope(pts(["red", "yellow", "green"]));
        expect(slope).toBeLessThan(0);
    });
});

describe("computeTrend", () => {
    test("returns Stable when fewer than 3 points (guard)", () => {
        expect(computeTrend(pts([]))).toBe("Stable");
        expect(computeTrend(pts(["red"]))).toBe("Stable");
        expect(computeTrend(pts(["green", "red"]))).toBe("Stable");
    });

    test("returns Stable for a flat all-green trend", () => {
        expect(computeTrend(pts(["green", "green", "green", "green"]))).toBe("Stable");
    });

    test("returns Stable for a flat all-red trend (bad but not worsening)", () => {
        expect(computeTrend(pts(["red", "red", "red", "red"]))).toBe("Stable");
    });

    test("returns Worse for a steep rise (slope ≥ 0.2)", () => {
        // green>yellow>yellow>red gives slope +/-0.9
        expect(computeTrend(pts(["green", "yellow", "yellow", "red"]))).toBe("Worse");
    });

    test("returns Declining for a gradual rise (0.1 ≤ slope < 0.2)", () => {
        // 6 pts: 5x green, 1x yellow gives slope +/- 0.143
        expect(computeTrend(pts(["green", "green", "green", "green", "green", "yellow"]))).toBe("Declining");
    });

    test("returns Stable for an improving trend (slope < 0)", () => {
        expect(computeTrend(pts(["red", "yellow", "green", "green"]))).toBe("Stable");
    });
});


describe("trendMeta", () => {
    test("Worse returns red color and downward label", () => {
        const meta = trendMeta("Worse");
        expect(meta.color).toBe("var(--traffic-bright-red)");
        expect(meta.label).toBe("↓ Worse");
    });

    test("Declining returns amber color and diagonal label", () => {
        const meta = trendMeta("Declining");
        expect(meta.color).toBe("var(--traffic-bright-yellow)");
        expect(meta.label).toBe("↘ Declining");
    });

    test("Stable returns gray color and arrow label", () => {
        const meta = trendMeta("Stable");
        expect(meta.color).toBe("var(--traffic-bright-gray)");
        expect(meta.label).toBe("→ Stable");
    });
});

describe("scoreTrend", () => {
    test("Worse scores highest", () => expect(scoreTrend("Worse")).toBe(2));
    test("Declining scores middle", () => expect(scoreTrend("Declining")).toBe(1));
    test("Stable scores lowest", () => expect(scoreTrend("Stable")).toBe(0));
    test("Worse scores higher than Declining", () => {
        expect(scoreTrend("Worse")).toBeGreaterThan(scoreTrend("Declining"));
    });
    test("Declining scores higher than Stable", () => {
        expect(scoreTrend("Declining")).toBeGreaterThan(scoreTrend("Stable"));
    });
});