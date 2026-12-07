import {
  calculateSessionDurationInSeconds,
  ExerciseWithEnd,
} from "@/services/gamesession/sessionUtils";
import { Link } from "react-router-dom";
import { useState } from "react";
import { Button } from "@/components/ui/button";

interface Exercise {
  startedAt: string;
  endedAt: string;
}

interface Game {
  name: string;
}

interface Session {
  id: number;
  patientId: string;

  sessionStart: string;

  exercises: Exercise[];

  game: Game;
}

interface DiagramProps {
  sessions: Session[];
  compensationBySession: Record<number, "high" | "medium" | "low" | "none">;
}

// compensation colors
const COMPENSATION_COLORS = {
  high: { bg: "bg-traffic-red", hex: "#f18181" },
  medium: { bg: "bg-traffic-yellow", hex: "#ffca6f" },
  low: { bg: "bg-traffic-green", hex: "#8ade9b" },
  none: { bg: "bg-traffic-gray", hex: "#90a1b9" },
};

type CompensationSeverity = keyof typeof COMPENSATION_COLORS;

function severityToColor(severity: string) {
  if (severity in COMPENSATION_COLORS) {
    return COMPENSATION_COLORS[severity as CompensationSeverity];
  }
  return COMPENSATION_COLORS.none;
}

//format a date as "Feb 1"
function formatDayLabel(d: string | Date): string {
  const date = new Date(d);
  return date.toLocaleDateString("en-US", { month: "short", day: "numeric" });
}

function normalizeDate(d: string | Date): Date {
  const date = new Date(d);
  return new Date(date.getFullYear(), date.getMonth(), date.getDate());
}

function SessionTooltip({
  session,
}: {
  session: { sessionStart: string; game: string; duration: number };
}) {
  const start = new Date(session.sessionStart);
  const hh = start.getHours().toString().padStart(2, "0");
  const mm = start.getMinutes().toString().padStart(2, "0");
  const mins = Math.floor(session.duration / 60);
  const secs = (session.duration % 60).toString().padStart(2, "0");

  return (
    <div className="pointer-events-none fixed z-50 whitespace-nowrap rounded-lg bg-white px-3 py-2 text-xs  text-black shadow-lg border border-gray-100">
      {" "}
      <div className="font-semibold">{`${hh}:${mm}`}</div>
      <div>{session.game}</div>
      <div>{`${mins}m ${secs}s`}</div>
    </div>
  );
}

export default function Diagram({
  sessions,
  compensationBySession,
}: DiagramProps) {
  const [referenceDate, setReferenceDate] = useState(normalizeDate(new Date()));

  function getSessionsFromLastWeek(sessions: Session[]) {
    const sevenDaysBefore = new Date(referenceDate);
    sevenDaysBefore.setDate(referenceDate.getDate() - 6);
    return (sessions ?? [])
      .slice()
      .sort(
        (a, b) =>
          new Date(a.sessionStart).getTime() -
          new Date(b.sessionStart).getTime(),
      )
      .filter((s) => {
        const d = normalizeDate(s.sessionStart);
        return d >= sevenDaysBefore && d <= referenceDate;
      });
  }

  function groupByDay(sessions: Session[]): Record<string, Session[]> {
    const result: Record<string, Session[]> = {};
    sessions.forEach((s) => {
      const key = formatDayLabel(s.sessionStart);
      if (!result[key]) result[key] = [];
      result[key].push(s);
    });
    return result;
  }

  function getDays(): string[] {
    const days: string[] = [];
    for (let i = 6; i >= 0; i--) {
      const d = new Date(referenceDate);
      d.setDate(referenceDate.getDate() - i);
      days.push(formatDayLabel(d.toISOString()));
    }
    return days;
  }

  const filtered = getSessionsFromLastWeek(sessions ?? []);
  const grouped = groupByDay(filtered);
  const days = getDays();

  const totals = days.map((day) => {
    const sessionsToday = grouped[day] ?? [];
    return sessionsToday.reduce(
      (acc, s) =>
        acc +
        calculateSessionDurationInSeconds(
          s.sessionStart,
          (s.exercises as unknown as ExerciseWithEnd[]) ?? [],
        ),
      0,
    );
  });

  const maxTotal = Math.max(...totals, 1);
  const maxMinutes = Math.round(maxTotal / 60);
  const maxScale = maxMinutes * 60;

  const ySteps = [1, 0.75, 0.5, 0.25, 0].map((p) => Math.round(maxMinutes * p));

  let globalSessionIndex = 1;

  const barData = days.map((label) => {
    const sessionsToday = (grouped[label] ?? [])
      .slice()
      .sort(
        (a, b) =>
          new Date(a.sessionStart).getTime() -
          new Date(b.sessionStart).getTime(),
      );

    const blocks = sessionsToday
      .map((s) => {
        const sec = calculateSessionDurationInSeconds(
          s.sessionStart,
          (s.exercises as unknown as ExerciseWithEnd[]) ?? [],
        );
        const heightPct = (sec / maxScale) * 100;
        if (heightPct < 1) return null;
        const severity = compensationBySession[s.id];
        const color = severityToColor(severity);
        return {
          id: s.id,
          patientId: s.patientId,
          sessionStart: s.sessionStart,
          game: s.game.name,
          duration: sec,
          heightPct,
          color,
          weekIndex: globalSessionIndex++,
        };
      })
      .filter(Boolean) as {
      id: number;
      patientId: string;
      sessionStart: string;
      game: string;
      duration: number;
      heightPct: number;
      color: { bg: string; hex: string };
      weekIndex: number;
    }[];

    //reverse so the first session is at the bottom of the stacked bar
    return { label, blocks: blocks.reverse() };
  });

  function shiftWeek(amount: number) {
    const d = new Date(referenceDate);
    d.setDate(d.getDate() + amount);
    setReferenceDate(d);
  }

  //bar dimensions
  const BAR_HEIGHT = 322;

  const firstDate = new Date(referenceDate);
  firstDate.setDate(referenceDate.getDate() - 6);
  const firstYear = firstDate.getFullYear();
  const lastYear = referenceDate.getFullYear();
  const yearLabel =
    firstYear === lastYear ? `${firstYear}` : `${firstYear} – ${lastYear}`;

  return (
    <div className="select-none flex flex-col items-center gap-5">
      <div className="text-lg font-bold tracking-widest text-[#808a97]">
        {yearLabel}
      </div>

      {/* chart area */}
      <div className="flex items-end">
        <div>
          <div className="flex flex-col gap-4 ">
            <svg
              className="[writing-mode:vertical-rl] rotate-270 w-6 h-6 text-[#929292] self-center"
              aria-hidden="true"
              xmlns="http://www.w3.org/2000/svg"
              fill="none"
              viewBox="0 0 18 10"
            >
              <path
                stroke="#929292"
                stroke-linecap="round"
                stroke-linejoin="round"
                stroke-width="1"
                d="M0 5h16m0 0L12 1m4 4L12 9"
              />
            </svg>

            <p className=" [writing-mode:vertical-rl] rotate-180 text-md text-[#929292]">
              Total session time
            </p>
          </div>
        </div>
        <div className="flex gap-5 items-end pr-20 relative">
          {/* y axis labels */}
          <div
            className=" mb-7 relative flex-shrink-0 w-10"
            style={{ height: BAR_HEIGHT }}
          >
            {ySteps.map((v, i) => {
              const pct = 1 - v / ySteps[0];
              return (
                <div
                  key={i}
                  className="absolute right-0 text-sm font-semibold text-[#4a5565]"
                  style={{
                    top: `${pct * 100}%`,
                    transform: "translateY(-50%)",
                  }}
                >
                  {v}m
                </div>
              );
            })}
          </div>

          {/* bars + horizontal grid lines */}
          <div className="flex items-end gap-6">
            {barData.map((bar) => (
              <div key={bar.label} className="flex flex-col items-center">
                {/* bar area with grid lines + blocks */}
                <div
                  className="relative w-[62px] rounded-sm overflow-hidden bg-[#f3f4f6]"
                  style={{ height: BAR_HEIGHT }}
                >
                  {/* grid lines */}
                  <div className="absolute inset-0 pointer-events-none">
                    {ySteps.map((v, i) => {
                      const pct = 1 - v / ySteps[0];
                      return (
                        <div
                          key={i}
                          className="absolute w-full border-t border-dashed border-gray-300"
                          style={{ top: `${pct * 100}%` }}
                        />
                      );
                    })}
                  </div>

                  {/* stacked bar on top of grid, interactive */}
                  <div className="relative z-10 flex flex-col justify-end h-full">
                    {bar.blocks.map((block, blockIdx) => (
                      <StackedBlock
                        key={block.id}
                        block={block}
                        isBottom={blockIdx === bar.blocks.length - 1}
                        barHeight={BAR_HEIGHT}
                      />
                    ))}
                  </div>
                </div>

                {/* x axis label */}
                <span className="mt-2 text-sm font-semibold text-[#4a5565]">
                  {bar.label}
                </span>
              </div>
            ))}
          </div>
        </div>
      </div>
      {/*x axis big label*/}
      <div className="flex flex-row-reverse gap-4 pr-120">
        <svg
          className="  w-6 h-6 text-[#929292] self-center"
          aria-hidden="true"
          xmlns="http://www.w3.org/2000/svg"
          fill="none"
          viewBox="0 0 18 10"
        >
          <path
            stroke="#929292"
            stroke-linecap="round"
            stroke-linejoin="round"
            stroke-width="1"
            d="M0 5h16m0 0L12 1m4 4L12 9"
          />
        </svg>
        <p className="text-md text-[#929292]">Date</p>
      </div>

      {/* date span */}
      <div className="flex flex-col items-center gap-1">
        <span className="text-gray-500">
          {formatDayLabel(days[0])} - {formatDayLabel(days[6])}
        </span>
      </div>

      {/* navigation */}
      <div className="flex items-center gap-2 mb-4">
        <Button
            className="bg-[#5e3bee] text-white px-4 py-2 rounded-md hover:bg-[#4c32cb] transition"
            onClick={() => shiftWeek(-7)}
        >
          {"<"}
        </Button>

        <Button
            className="bg-[#5e3bee] text-white px-4 py-2 rounded-md hover:bg-[#4c32cb] transition"
            onClick={() => setReferenceDate(normalizeDate(new Date()))}
        >
          Today
        </Button>

        <Button
            className="bg-[#5e3bee] text-white px-4 py-2 rounded-md hover:bg-[#4c32cb] transition"
            onClick={() => shiftWeek(+7)}
        >
          {">"}
        </Button>
      </div>
    </div>
  );
}

function StackedBlock({
  block,
  isBottom,
  barHeight,
}: {
  block: {
    id: number;
    patientId: string;
    sessionStart: string;
    game: string;
    duration: number;
    heightPct: number;
    color: { bg: string; hex: string };
    weekIndex: number;
  };
  isBottom: boolean;
  barHeight: number;
}) {
  const [hovered, setHovered] = useState(false);

  const blockHeightPx = (block.heightPct / 100) * barHeight;
  const showLabel = blockHeightPx >= 20;

  return (
    <Link
      to={`/session/${block.id}`}
      state={{ patientId: block.patientId }}
      className={[
        "flex w-full items-center justify-center",
        "transition-opacity hover:opacity-80",
        block.color.bg,
        //white bottom border for all blocks except the very bottom one
        !isBottom ? "border-b-3 border-white" : "",
      ]
        .filter(Boolean)
        .join(" ")}
      style={{ height: `${block.heightPct}%` }}
      onMouseEnter={() => setHovered(true)}
      onMouseLeave={() => setHovered(false)}
    >
      {showLabel && (
        <span className="text-white text-[15px] font-semibold leading-none">
          S{block.weekIndex}
        </span>
      )}
      {hovered && (
        <SessionTooltip
          session={{
            sessionStart: block.sessionStart,
            game: block.game,
            duration: block.duration,
          }}
        />
      )}
    </Link>
  );
}
