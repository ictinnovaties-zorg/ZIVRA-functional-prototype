import React from "react";
import { CompensationInterval, deleteCompensationValue, fetchCompensationDefinitions } from "@/services/gamesession/CompensationService";
import {
  AlertTriangle,
  ChevronLeft,
  ChevronRight,
  Plus,
  ChevronDown,
} from "lucide-react";
import clsx from "clsx";
import { CompensationChapter } from "@/components/ui/Session/CompensationChapter";
import { addCompensationMoment, patchCompensationValue } from "@/services/gamesession/SessionService";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
  DialogFooter,
} from "@/components/ui/dialog";

interface CompensationChapterPanelProps {
  sessionId: number | undefined;
  sessionStart: string | undefined
  compensationSegments: CompensationInterval[];
  currentPlaybackTime: number;
  collapsed: boolean;
  height: number;
  setCollapsed: (collapsed: boolean) => void;
  onJumpToTime: (timeInSeconds: number) => void;
  onChangedMoment?: () => Promise<void> | void;
}

const parseTimeToSeconds = (value: string): number | null => {
  const v = value.trim();
  if (!v) return null;
  if (/^\d+(\.\d+)?$/.test(v)) return Math.floor(Number(v));
  const mmss = v.match(/^(\d+):([0-5]?\d)$/);
  if (mmss) return Number(mmss[1]) * 60 + Number(mmss[2]);
  return null;
};

const formatSecondsToMmSs = (seconds: number) => {
  const s = Math.max(0, Math.floor(seconds));
  const mm = Math.floor(s / 60);
  const ss = s % 60;
  return `${mm}:${String(ss).padStart(2, "0")}`;
};
const normalizeIsoToMs = (raw: string) => {
  const s = raw.trim();

  const m = s.match(
    /^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2})(?:\.(\d+))?(Z|[+-]\d{2}:\d{2})$/
  );

  if (!m) return s;

  const base = m[1];
  const fraction = (m[2] ?? "0").padEnd(3, "0").slice(0, 3);
  const tz = m[3];

  return `${base}.${fraction}${tz}`;
};

const toIsoFromOffsetSeconds = (sessionStartUtcIso: string, offsetSeconds: number) => {
  const normalized = normalizeIsoToMs(sessionStartUtcIso);
  const baseMs = Date.parse(normalized);

  if (Number.isNaN(baseMs)) {
    throw new Error(
      `Invalid sessionStartUtcIso: '${sessionStartUtcIso}' (normalized: '${normalized}')`
    );
  }

  return new Date(baseMs + offsetSeconds * 1000).toISOString();
};


export const CompensationChapterPanel = React.memo(
  ({
    sessionId,
    sessionStart,
    compensationSegments: segments,
    currentPlaybackTime,
    height,
    collapsed,
    setCollapsed,
    onJumpToTime,
    onChangedMoment,
  }: CompensationChapterPanelProps) => {
    const [isAddOpen, setIsAddOpen] = React.useState(false);

    const [startTime, setStartTime] = React.useState("");
    const [endTime, setEndTime] = React.useState("");
    const [bodyPart, setBodyPart] = React.useState("");
    const [compensationType, setCompensationType] = React.useState("");
    const [note, setNote] = React.useState("");
    const [isSaving, setIsSaving] = React.useState(false);
    const [saveError, setSaveError] = React.useState<string | null>(null);
    type SelectOption = { label: string; value: string };

    const [bodyPartOptions, setBodyPartOptions] = React.useState<SelectOption[]>([]);
    const [compTypeOptions, setCompTypeOptions] = React.useState<SelectOption[]>([]);
    const [defsLoading, setDefsLoading] = React.useState(false);
    const [defsError, setDefsError] = React.useState<string | null>(null);
    const [confirmOpen, setConfirmOpen] = React.useState(false);
    const [pendingDeleteId, setPendingDeleteId] = React.useState<number | null>(null);
    const [isDeleting, setIsDeleting] = React.useState(false);
    const [deleteError, setDeleteError] = React.useState<string | null>(null);

    React.useEffect(() => {
      let cancelled = false;

      (async () => {
        try {
          setDefsLoading(true);
          setDefsError(null);

          const defs = await fetchCompensationDefinitions();

          const bodyparts = (defs.bodyparts ?? []).map((x: string) => ({ label: x, value: x }));
          const compTypes = (defs.compensationTypes ?? []).map((x: string) => ({ label: x, value: x }));

          if (!cancelled) {
            setBodyPartOptions(bodyparts);
            setCompTypeOptions(compTypes);
          }
        } catch (e) {
          if (!cancelled) {
            setDefsError(e instanceof Error ? e.message : "Failed to load definitions.");
          }
        } finally {
          if (!cancelled) setDefsLoading(false);
        }
      })();

      return () => {
        cancelled = true;
      };
    }, []);

    React.useEffect(() => {
      if (collapsed) setIsAddOpen(false);
    }, [collapsed]);

    const isSegmentActive = (segment: CompensationInterval) =>
      currentPlaybackTime >= segment.startTimeInSeconds &&
      currentPlaybackTime < segment.endTimeInSeconds;

    const A11Y = {
      panelLabel: "Compensation moments list",
      chapterListLabel: "Chapter list",
      expandButtonLabel: "Expand compensation moments",
      collapseButtonLabel: "Collapse compensation moments",
      addMomentLabel: "Add new moment",
      chapterJumpLabel: (index: number, isActive: boolean) =>
        `Jump to compensation moment ${index + 1}${isActive ? " (Currently playing)" : ""}`,
    } as const;

    const noCompensationSegmenets = segments.length === 0;

    const submitMoment = async (e: React.FormEvent) => {
      e.preventDefault();
      setSaveError(null);

      if (!sessionId) {
        setSaveError("Missing session id; cannot save compensation moment.");
        return;
      }

      const start = parseTimeToSeconds(startTime);
      const end = parseTimeToSeconds(endTime);

      if (start == null) return setSaveError("Start time is invalid (use seconds or mm:ss).");
      if (end == null) return setSaveError("End time is invalid (use seconds or mm:ss).");
      if (end <= start) return setSaveError("End time must be after start time.");
      if (!bodyPart.trim()) return setSaveError("Please select a body part.");
      if (!compensationType.trim()) return setSaveError("Please select a compensation type.");

      try {
        setIsSaving(true);

        if (!sessionStart) {
          setSaveError("Missing session start time; cannot convert mm:ss to DateTime.");
          return;
        }

        const startSeconds = parseTimeToSeconds(startTime);
        const endSeconds = parseTimeToSeconds(endTime);

        await addCompensationMoment(sessionId, {
          bodyPart: bodyPart,
          compensationType: compensationType,
          startDateTime: toIsoFromOffsetSeconds(sessionStart, startSeconds!),
          endDateTime: toIsoFromOffsetSeconds(sessionStart, endSeconds!),
          note: note,
        });

        setStartTime("");
        setEndTime("");
        setBodyPart("");
        setCompensationType("");
        setNote("")
        setIsAddOpen(false);

        await onChangedMoment?.();
      } catch (err) {
        console.error("addCompensationMoment failed:", err);
        setSaveError(err instanceof Error ? err.message : "Failed to save moment.");
      } finally {
        setIsSaving(false);
      }
    };

    const requestDelete = (id: number) => {
      setDeleteError(null);
      setPendingDeleteId(id);
      setConfirmOpen(true);
    };

    const confirmDelete = async () => {
      if (pendingDeleteId == null) return;

      try {
        setIsDeleting(true);
        setDeleteError(null);

        await deleteCompensationValue(pendingDeleteId);

        setConfirmOpen(false);
        setPendingDeleteId(null);

        await onChangedMoment?.();
      } catch (err: unknown) {
        console.error(err);
        setDeleteError(err instanceof Error ? err.message : "Delete failed. Please try again.");
      } finally {
        setIsDeleting(false);
      }
    };

    return (
      <>
        <aside
          style={{ height }}
          aria-label={A11Y.panelLabel}
          className={clsx(
            "flex flex-col border border-gray-200 rounded-xl shadow-sm bg-white transition-all duration-300 ease-in-out overflow-hidden",
            collapsed ? "w-20" : "w-[360px]",
          )}
        >
          <div className="flex items-center gap-2 pt-4 px-4 pb-4 border-b border-gray-100 shrink-0">
            <button
              onClick={() => setCollapsed(!collapsed)}
              aria-expanded={!collapsed}
              aria-label={collapsed ? A11Y.expandButtonLabel : A11Y.collapseButtonLabel}
              className="p-1 rounded hover:bg-gray-100 transition"
            >
              {collapsed ? (
                <ChevronLeft className="w-5 h-5 text-gray-500" />
              ) : (
                <ChevronRight className="w-5 h-5 text-gray-500" />
              )}
            </button>

            {!collapsed && (
              <div className="flex items-center gap-2" aria-hidden="true">
                <AlertTriangle className="w-5 h-5 text-red-500" />
                <h3 className="text-lg font-semibold text-gray-900">Compensation moments</h3>
              </div>
            )}
          </div>

          <nav className="flex-1 overflow-hidden" aria-label={A11Y.chapterListLabel}>
            {collapsed ? (
              <div
                role="list"
                className="flex flex-col items-center gap-4 mt-4 overflow-y-auto h-full pb-4"
              >
                <button
                  type="button"
                  aria-label={A11Y.addMomentLabel}
                  onClick={() => {
                    setCollapsed(false);
                    setIsAddOpen(true);
                  }}
                  className="w-9 h-9 rounded-xl flex items-center justify-center transition-all border shadow-sm shrink-0 bg-white border-gray-200 text-gray-600 hover:bg-gray-50"
                >
                  <Plus className="w-4 h-4" />
                </button>

                {segments.map((segment, index) => {
                  const isActive = isSegmentActive(segment);
                  return (
                    <button
                      role="listitem"
                      aria-label={A11Y.chapterJumpLabel(index, isActive)}
                      aria-current={isActive ? "step" : undefined}
                      key={`${segment.startTimeInSeconds}-${segment.endTimeInSeconds}`}
                      onClick={() => onJumpToTime(segment.startTimeInSeconds)}
                      className={clsx(
                        "w-9 h-9 rounded-xl text-sm font-bold flex items-center justify-center transition-all border shadow-sm shrink-0",
                        isActive
                          ? "bg-[#EF4444] border-[#EF4444] text-white scale-110"
                          : "bg-white border-red-200 text-[#EF4444] hover:bg-red-50",
                      )}
                    >
                      {index + 1}
                    </button>
                  );
                })}
              </div>
            ) : (
              <div role="list" className="h-full overflow-y-auto px-4 py-4 space-y-3">
                <button
                  type="button"
                  onClick={() => setIsAddOpen((v) => !v)}
                  aria-expanded={isAddOpen}
                  className="w-full flex items-center justify-between text-sm text-red-500 hover:text-red-600"
                >
                  <span className="flex items-center gap-2">
                    <span className="inline-flex items-center justify-center w-6 h-6 rounded-full bg-red-50 border border-red-100">
                      <Plus className="w-4 h-4" />
                    </span>
                    Add new moment
                  </span>

                  <ChevronDown className={clsx("w-4 h-4 transition-transform", isAddOpen && "rotate-180")} />
                </button>

                {isAddOpen && (
                  <form
                    onSubmit={submitMoment}
                    className="rounded-xl border border-gray-200 bg-white p-4 space-y-4"
                  >
                    <div className="space-y-1">
                      <div className="text-sm font-medium text-gray-700">Start Time <span className="text-red-600">*</span></div>

                      <div className="grid grid-rows gap-2 items-center">
                        <input
                          value={startTime}
                          onChange={(e) => setStartTime(e.target.value)}
                          placeholder="e.g., 3:45"
                          className="min-w-0 h-10 px-4 rounded-xl border border-gray-200 bg-white text-sm text-gray-900 placeholder:text-gray-400"
                        />

                        <button
                          type="button"
                          onClick={() => setStartTime(formatSecondsToMmSs(currentPlaybackTime))}
                          className="w-full h-10 rounded-xl  bg-[#4C45FC] text-white p-3 hover:bg-[#4C45FC]/90 transition flex items-center justify-center gap-2"
                        >
                          <svg
                            width="16"
                            height="16"
                            viewBox="0 0 24 24"
                            fill="none"
                            aria-hidden="true"
                          >
                            <path
                              d="M12 8v5l3 2"
                              stroke="currentColor"
                              strokeWidth="2"
                              strokeLinecap="round"
                              strokeLinejoin="round"
                            />
                            <path
                              d="M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z"
                              stroke="currentColor"
                              strokeWidth="2"
                            />
                          </svg>
                          Use current time
                        </button>
                      </div>

                      <div className="text-xs text-gray-400 truncate">
                        Current time: {formatSecondsToMmSs(currentPlaybackTime)}
                      </div>
                    </div>

                    <div className="space-y-1">
                      <div className="text-sm font-medium text-gray-700">End Time <span className="text-red-600">*</span></div>

                      <div className="grid grid-rows gap-2 items-center">
                        <input
                          value={endTime}
                          onChange={(e) => setEndTime(e.target.value)}
                          placeholder="e.g., 4:10"
                          className="min-w-0 h-10 px-4 rounded-xl border border-gray-200 bg-white text-sm text-gray-900 placeholder:text-gray-400"
                        />

                        <button
                          type="button"
                          onClick={() => setEndTime(formatSecondsToMmSs(currentPlaybackTime))}
                          className="w-full h-10 rounded-xl bg-[#4C45FC] text-white p-3 hover:bg-[#4C45FC]/90 transition flex items-center justify-center gap-2"
                        >
                          <svg
                            width="16"
                            height="16"
                            viewBox="0 0 24 24"
                            fill="none"
                            aria-hidden="true"
                          >
                            <path
                              d="M12 8v5l3 2"
                              stroke="currentColor"
                              strokeWidth="2"
                              strokeLinecap="round"
                              strokeLinejoin="round"
                            />
                            <path
                              d="M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0Z"
                              stroke="currentColor"
                              strokeWidth="2"
                            />
                          </svg>
                          Use current time
                        </button>
                      </div>

                      <div className="text-xs text-gray-400 truncate">
                        Current time: {formatSecondsToMmSs(currentPlaybackTime)}
                      </div>
                    </div>

                    <div className="space-y-1">
                      <div className="text-sm font-medium text-gray-700">Compensation Type <span className="text-red-600">*</span></div>
                      <select
                        value={compensationType}
                        onChange={(e) => setCompensationType(e.target.value)}
                        disabled={defsLoading || !!defsError}
                        className="w-full h-10 px-4 rounded-xl border border-gray-200 bg-white text-sm text-gray-900 focus:outline-none focus:ring-2 focus:ring-indigo-200"
                      >
                        <option value="">
                          {defsLoading ? "Loading..." : "Select compensation type"}
                        </option>
                        {compTypeOptions.map((p) => (
                          <option key={p.value} value={p.value}>
                            {p.label}
                          </option>
                        ))}
                      </select>
                    </div>

                    <div className="space-y-1">
                      <div className="text-sm font-medium text-gray-700">
                        Body Part <span className="text-red-600">*</span>
                      </div>
                      <select
                        value={bodyPart}
                        onChange={(e) => setBodyPart(e.target.value)}
                        disabled={defsLoading || !!defsError}
                        className="w-full h-10 px-4 rounded-xl border border-gray-200 bg-white text-sm text-gray-900 focus:outline-none focus:ring-2 focus:ring-indigo-200"
                      >
                        <option value="">
                          {defsLoading ? "Loading..." : "Select body part"}
                        </option>
                        {bodyPartOptions.map((p) => (
                          <option key={p.value} value={p.value}>
                            {p.label}
                          </option>
                        ))}
                      </select>
                    </div>


                    <div className="space-y-1">
                      <div className="text-sm font-medium text-gray-700">Note</div>

                      <textarea
                        value={note}
                        onChange={(e) => setNote(e.target.value)}
                        placeholder="Write your note"
                        rows={3}
                        className="w-full px-4 py-2 rounded-xl border border-gray-200 bg-white text-sm text-gray-900 placeholder:text-gray-400 resize-none"
                      />

                    </div>

                    {defsError && <div className="text-sm text-red-600">{defsError}</div>}
                    {saveError && <div className="text-sm text-red-600">{saveError}</div>}

                    <div className="text-xs text-red-600 truncate">
                      * Indicates a required field
                    </div>

                    <button
                      type="submit"
                      disabled={isSaving}
                      className="w-full h-10 rounded-xl bg-red-500 text-white text-sm font-semibold hover:bg-red-600 disabled:opacity-60 disabled:cursor-not-allowed transition"
                    >
                      {isSaving ? "Saving..." : "Add Moment"}
                    </button>
                  </form>
                )}

                {noCompensationSegmenets ? (
                  <div className="flex flex-col items-center justify-center text-gray-400 italic text-sm px-4 py-10">
                    No compensation moments detected.
                  </div>
                ) : (
                  segments.map((segment) => (
                    <CompensationChapter
                      key={`${segment.startTimeInSeconds}-${segment.endTimeInSeconds}`}
                      compensationSegment={segment}
                      isActive={isSegmentActive(segment)}
                      onJumpToChapter={onJumpToTime}
                      onDelete={requestDelete}
                      onSaveNote={async (id, note) => {
                        await patchCompensationValue(id, { note });
                        await onChangedMoment?.();
                      }}
                    />
                  ))
                )}
              </div>
            )}
          </nav>

          {
            !noCompensationSegmenets && !collapsed && (
              <div className="shrink-0 border-t py-5 bg-white border-gray-200">
                <p className="px-6 text-[11px] text-gray-400 italic leading-snug text-center">
                  Click a moment to jump to that position in the session
                </p>
              </div>
            )
          }
        </aside >

        <Dialog
          open={confirmOpen}
          onOpenChange={(open) => {
            setConfirmOpen(open);
            if (!open) {
              setPendingDeleteId(null);
              setDeleteError(null);
            }
          }}
        >
          <DialogContent>
            <DialogHeader>
              <DialogTitle>Delete compensation moment?</DialogTitle>
              <DialogDescription>This action can’t be undone.</DialogDescription>
            </DialogHeader>

            {deleteError && <div className="text-sm text-red-600">{deleteError}</div>}

            <DialogFooter>
              <button
                type="button"
                disabled={isDeleting}
                className="h-10 px-4 rounded-xl border border-gray-200 bg-white text-sm font-semibold hover:bg-gray-50 disabled:opacity-60"
                onClick={() => setConfirmOpen(false)}
              >
                Cancel
              </button>

              <button
                type="button"
                disabled={isDeleting}
                className="h-10 px-4 rounded-xl bg-red-500 text-white text-sm font-semibold hover:bg-red-600 disabled:opacity-60"
                onClick={confirmDelete}
              >
                {isDeleting ? "Deleting..." : "Delete"}
              </button>
            </DialogFooter>
          </DialogContent>
        </Dialog>
      </>

    );
  },
);