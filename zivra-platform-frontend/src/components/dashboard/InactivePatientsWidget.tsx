import React from "react";
import { UserX } from "lucide-react";
import { DashboardWidgetCard } from "@/components/dashboard/DashboardWidgetCard";
import { PatientCard } from "@/components/dashboard/PatientCard";
import { cn } from "@/lib/utils";
import {
  InactivePatientEntry,
  useInactivePatients,
} from "@/hooks/useInactivePatients";

const SkeletonRow: React.FC = () => (
  <div className="w-full rounded-2xl border border-gray-100 bg-white p-4">
    <div className="flex items-center gap-3">
      <div className="h-10 w-10 rounded-full bg-gray-100 animate-pulse" />
      <div className="flex-1">
        <div className="h-4 w-40 rounded bg-gray-100 animate-pulse" />
        <div className="mt-2 h-3 w-56 rounded bg-gray-100 animate-pulse" />
      </div>
      <div className="h-7 w-20 rounded-full bg-gray-100 animate-pulse" />
    </div>
  </div>
);

const SummaryBanner: React.FC<{
  count: number;
  longestGapDays: number;
}> = ({ count, longestGapDays }) => {
  if (count <= 0) return null;

  return (
    <div
      className={cn(
        "w-full rounded-2xl border bg-[#FFF7ED] border-[#FED7AA]",
        "px-4 py-3",
      )}
    >
      <div className="flex items-center gap-3">
        <div
          className={cn(
            "h-9 w-9 rounded-full flex items-center justify-center",
            "bg-[#FF6900] text-white font-inter font-semibold text-sm",
          )}
        >
          {count}
        </div>

        <div className="flex flex-col leading-tight">
          <span className="font-inter font-semibold text-sm text-[#C2410C]">
            {count} inactive patient{count === 1 ? "" : "s"}
          </span>
          <span className="font-inter text-xs text-[#EA580C]">
            Longest gap: {longestGapDays} day{longestGapDays === 1 ? "" : "s"}
          </span>
        </div>
      </div>
    </div>
  );
};

const InactiveCardContent: React.FC<{ entry: InactivePatientEntry }> = ({
  entry,
}) => {
  const label = `${entry.daysInactive}d ago`;

  return (
    <div className="flex items-center justify-end pr-3 w-full">
      <span
        className={cn(
          "rounded-full px-3 py-1",
          "bg-[#FEE2E2] text-[#B42318]",
          "font-inter font-semibold text-xs",
        )}
      >
        {label}
      </span>
    </div>
  );
};

interface Props {
  topN?: number;
}

export const InactivePatientsWidget: React.FC<Props> = ({ topN = 100 }) => {
  const { entries, loading, error } = useInactivePatients(topN);
  const unpausedEntries = entries?.filter((e) => !e.isTreatmentPaused) ?? [];
  const count = unpausedEntries.length;
  const longestGapDays =
    unpausedEntries.reduce((max, e) => Math.max(max, e.daysInactive), 0);

  return (
    <DashboardWidgetCard>
      <div className="flex flex-row items-center gap-2">
        <UserX size={22} color="#ff6900" />
        <h4 className={"text-xl font-bold flex items-center gap-2"}>
          Inactive Patients
        </h4>
      </div>

      <p className="text-gray-500 text-sm mt-4 mb-2 whitespace-nowrap overflow-hidden text-ellipsis">
        Patients who have been inactive for 7 days or more
      </p>

      <div className="mt-3 flex flex-col gap-3 w-full">
        {loading ? (
          <>
            <div className="w-full rounded-2xl border border-gray-100 bg-[#FFF7ED] p-4">
              <div className="flex items-center gap-3">
                <div className="h-9 w-9 rounded-full bg-gray-100 animate-pulse" />
                <div className="flex-1">
                  <div className="h-4 w-44 rounded bg-gray-100 animate-pulse" />
                  <div className="mt-2 h-3 w-52 rounded bg-gray-100 animate-pulse" />
                </div>
              </div>
            </div>

            {Array.from({ length: Math.min(topN, 3) }).map((_, i) => (
              <SkeletonRow key={i} />
            ))}
          </>
        ) : error ? (
          <p className="font-inter text-sm text-[#FB2C36]">
            Failed to load inactive patient data.
          </p>
        ) : entries.length === 0 ? (
          <p className="font-inter text-sm text-[#4A5565]">
            No inactive patients in the last 7 days.
          </p>
        ) : (
          <>
            <SummaryBanner count={count} longestGapDays={longestGapDays} />

            <div className="flex flex-col gap-3 w-full">
              {entries
                .filter((e) => !e.isTreatmentPaused)
                .map((entry) => (
                  <div
                    key={entry.patientId}
                    className={cn("w-full rounded-2xl p-0")}
                  >
                    <PatientCard
                      entry={{
                        patientId: entry.patientId,
                        patientName: entry.patientName,
                        initials: entry.initials,
                        sessionCount: 0,
                      }}
                      bgColor="var(--traffic-red)"
                      borderColor="var(--traffic-bright-red)"
                    >
                      <InactiveCardContent entry={entry} />
                    </PatientCard>
                  </div>
                ))}
            </div>
          </>
        )}
      </div>
    </DashboardWidgetCard>
  );
};
