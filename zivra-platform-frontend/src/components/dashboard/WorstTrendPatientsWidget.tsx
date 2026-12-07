import React from "react";
import { TrendingDown } from "lucide-react";
import { useWorstTrendPatients, PatientTrendEntry } from "@/hooks/useWorstTrendPatients";
import { CompensationSparkline } from "./CompensationSparkline";
import { DashboardWidgetCard } from "@/components/dashboard/DashboardWidgetCard.tsx";
import { cn } from "@/lib/utils.ts";
import { PatientCard } from "@/components/dashboard/PatientCard.tsx";

interface PatientCardContentProps {
    entry: PatientTrendEntry;
}

const PatientCardContent: React.FC<PatientCardContentProps> = ({ entry }) => {
    const trendLabel =
        entry.trend === "Worse"
            ? "↓ Worse"
            : entry.trend === "Declining"
                ? "↘ Declining"
                : "→ Stable";

    return (
        <div className="flex flex-row items-center justify-end gap-3 w-full h-10 relative">
            {/* sparkline */}
            <div className="shrink-0">
                <CompensationSparkline points={entry.sparkPoints} width={80} height={28} />
            </div>

            {/* trend label */}
            <span
                className={cn("font-inter font-semibold text-xs leading-4 whitespace-nowrap mr-4 shrink-0 min-w-[60px]",)}
                style={{ color: entry.trendColor }}
            >
                {trendLabel}
            </span>
        </div>
    );
};

function getTrendColorVars(trend: "Worse" | "Declining" | "Stable") {
    if (trend === "Worse")
        return { bg: "var(--traffic-red)", border: "var(--traffic-red)" };
    if (trend === "Declining")
        return { bg: "var(--traffic-yellow)", border: "var(--traffic-yellow)" };
    return { bg: "var(--traffic-green)", border: "var(--traffic-green)" };
}

const TrendPatientCard: React.FC<{ entry: PatientTrendEntry }> = ({ entry }) => {
    const { bg, border } = getTrendColorVars(entry.trend);

    return (
        <PatientCard bgColor={bg} borderColor={border} entry={entry} sessions={true}>
            <PatientCardContent entry={entry} />
        </PatientCard>
    );
};


const Legend: React.FC = () => (
    <div className="flex flex-row self-stretch p-2 gap-4 border border-gray-200 rounded-md">
        {[
            { color: "var(--traffic-bright-green)", label: "No compensation" },
            { color: "var(--traffic-bright-yellow)", label: "Some compensation" },
            { color: "var(--traffic-bright-red)", label: "High compensation" },
        ].map(({ color, label }) => (
            <span key={label} className="flex items-center gap-2">
                <span
                    className="inline-block w-[10px] h-[10px] rounded-full shrink-0"
                    style={{ background: color }}
                />
                <span className="text-[11px] leading-4 text-[#6A7282]">
                    {label}
                </span>
            </span>
        ))}
    </div>
);

const SkeletonCard: React.FC = () => (
    <div className="w-full h-[75px] rounded-[14px] bg-gray-100 animate-pulse" />
);


interface Props {
    topN?: number;
}

export const WorstTrendPatientsWidget: React.FC<Props> = ({ topN = 4 }) => {
    const { entries, loading, error } = useWorstTrendPatients(topN);

    return (
        <DashboardWidgetCard width={468} className="gap-5 h-full">

            {/* header row */}
            <div className="flex flex-row items-center gap-2">
                <TrendingDown size={22} color="#FB2C36" />
                <h4
                    className={"text-xl font-bold flex items-center gap-2"}
                >
                    Patients requiring attention
                </h4>
            </div>

            {/* description */}
            <p className={cn("m-0 font-inter font-normal text-sm leading-5 tracking-[-0.15px] text-[#4A5565] max-w-[394px]")}>
                Patients with the most declining compensation scores over the last 7 days.
            </p>

            <Legend />

            {/* patient cards */}
            <div className="flex flex-col items-center gap-3 w-full">
                {loading ? (
                    Array.from({ length: topN }).map((_, i) => <SkeletonCard key={i} />)
                ) : error ? (
                    <p className="font-inter text-sm text-[#FB2C36]">
                        Failed to load patient data.
                    </p>
                ) : entries.length === 0 ? (
                    <p className="font-inter text-sm text-[#4A5565]">
                        No patients with declining trends in the last 7 days.
                    </p>
                ) : (
                    entries.map((entry) => (
                        <TrendPatientCard key={entry.patientId} entry={entry} />
                    ))
                )}
            </div>
        </DashboardWidgetCard>
    );
};