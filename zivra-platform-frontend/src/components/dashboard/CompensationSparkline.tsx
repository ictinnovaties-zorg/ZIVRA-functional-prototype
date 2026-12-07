import React from "react";
import { SessionSeverityPoint } from "@/hooks/useWorstTrendPatients";

const COLOR_MAP: Record<"green" | "yellow" | "red", string> = {
    green: "var(--traffic-bright-green)",
    yellow: "var(--traffic-bright-yellow)",
    red: "var(--traffic-bright-red)",
};

const LINE_COLOR_MAP: Record<"green" | "yellow" | "red", string> = {
    green: "var(--traffic-green)",
    yellow: "var(--traffic-yellow)",
    red: "var(--traffic-red)",
};

interface Props {
    points: SessionSeverityPoint[];
    width?: number;
    height?: number;
}

export const CompensationSparkline: React.FC<Props> = ({points, width = 80, height = 28,}) => {
    if (points.length === 0) return null;

    const padding = { x: width * 0.05, y: height * 0.14 };
    const innerW = width - padding.x * 2;
    const innerH = height - padding.y * 2;

    //score: green=0, yellow=1, red=2  → map to y (0=top, 2=bottom)
    const scoreOf = (s: "green" | "yellow" | "red") =>
        s === "green" ? 0 : s === "yellow" ? 1 : 2;

    const xOf = (i: number) =>
        points.length === 1
            ? padding.x + innerW / 2
            : padding.x + (i / (points.length - 1)) * innerW;

    const yOf = (severity: "green" | "yellow" | "red") =>
        padding.y + (scoreOf(severity) / 2) * innerH;

    const polylinePoints = points
        .map((p, i) => `${xOf(i)},${yOf(p.severity)}`)
        .join(" ");

    //dominant color for the trend line
    const lastSeverity = points[points.length - 1].severity;
    const lineColor = LINE_COLOR_MAP[lastSeverity];

    const DOT_RADIUS = 3.5;
    const BORDER = 1.5;

    return (
        <svg
            width={width}
            height={height}
            viewBox={`0 0 ${width} ${height}`}
            fill="none"
            xmlns="http://www.w3.org/2000/svg"
            aria-label="Compensation trend sparkline"
        >
            {/*baseline*/}
            <line
                x1={padding.x}
                y1={height / 2}
                x2={width - padding.x}
                y2={height / 2}
                stroke="#E5E7EB"
                strokeWidth={1.5}
            />

            {/*trend polyline*/}
            {points.length > 1 && (
                <polyline
                    points={polylinePoints}
                    stroke={lineColor}
                    strokeWidth={2}
                    strokeOpacity={0.7}
                    fill="none"
                    strokeLinejoin="round"
                    strokeLinecap="round"
                />
            )}

            {/*dots*/}
            {points.map((p, i) => (
                <circle
                    key={i}
                    cx={xOf(i)}
                    cy={yOf(p.severity)}
                    r={DOT_RADIUS}
                    fill={COLOR_MAP[p.severity]}
                    stroke="#FFFFFF"
                    strokeWidth={BORDER}
                />
            ))}
        </svg>
    );
};