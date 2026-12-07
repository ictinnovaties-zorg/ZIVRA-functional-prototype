import React from "react";
import { CompensationInterval } from "@/services/gamesession/CompensationService";
import clsx from "clsx";
import { formatTimeInSecondsToMinutesString } from "@/utils/timeUtils";
import { capitalizeFirstLetter } from "@/utils/stringUtils";
import { faTrashCan, faPlus, faComment, faPen } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

interface CompensationChapterProps {
    compensationSegment: CompensationInterval;
    isActive: boolean;
    onJumpToChapter: (timeInSeconds: number) => void;
    onDelete: (id: number) => void;
    onSaveNote: (id: number, note: string) => Promise<void>;
}

/**
 * Represents a compensation event inside the chapter list of the viewer.
 * Clicking the chapter jumps the viewer to the start of the compensation segment.
 */
export const CompensationChapter = ({
    compensationSegment: segment,
    isActive,
    onJumpToChapter: jumpToChapter,
    onDelete,
    onSaveNote,
}: CompensationChapterProps) => {
    const duration = segment.endTimeInSeconds - segment.startTimeInSeconds;
    const formattedDuration = formatTimeInSecondsToMinutesString(duration);

    const accessibilityLabel = `${segment.bodypart} at ${formatTimeInSecondsToMinutesString(
        segment.startTimeInSeconds,
    )}, ${formattedDuration} duration`;

    const dateTimeRange = `PT${Math.floor(segment.startTimeInSeconds)}S/PT${Math.floor(
        segment.endTimeInSeconds,
    )}S`;

    const formattedStartTime = formatTimeInSecondsToMinutesString(segment.startTimeInSeconds);
    const formattedEndTime = formatTimeInSecondsToMinutesString(segment.endTimeInSeconds);
    const noteValue = (segment.note ?? "").trim();
    const [draftNote, setDraftNote] = React.useState(noteValue);
    const hasNote = noteValue.length > 0;
    const isChanged = draftNote.trim() !== noteValue;
    const [noteOpen, setNoteOpen] = React.useState(false);
    const [isSavingNote, setIsSavingNote] = React.useState(false);
    const [isEditingNote, setIsEditingNote] = React.useState(false);
    const [noteError, setNoteError] = React.useState<string | null>(null);

    React.useEffect(() => {
        setDraftNote(noteValue);
        setIsEditingNote(false);
    }, [noteValue]);

    const toggleNote = (e: React.MouseEvent) => {
        e.preventDefault();
        e.stopPropagation();
        setNoteError(null);
        setNoteOpen((v) => {
            const next = !v;
            if (!next) setIsEditingNote(false); // reset when closing
            return next;
        });
    };

    const saveNote = async (e: React.MouseEvent) => {
        e.preventDefault();
        e.stopPropagation();

        try {
            setIsSavingNote(true);
            setNoteError(null);

            await onSaveNote(segment.id, draftNote);

            setNoteOpen(true);
            setIsEditingNote(false);
        } catch (err) {
            setNoteError(err instanceof Error ? err.message : "Failed to save note.");
        } finally {
            setIsSavingNote(false);
        }
    };

    return (
        <div
            onClick={() => jumpToChapter(segment.startTimeInSeconds)}
            role="listitem"
            aria-current={isActive ? "step" : undefined}
            aria-label={accessibilityLabel}
            tabIndex={0}
            className={clsx(
                "group relative flex w-full cursor-pointer border transition-all duration-200 rounded-r-xl rounded-l-none",
                "outline-none focus:outline-none",
                isActive
                    ? "bg-red-50 border-red-200 shadow-sm"
                    : "bg-white border-gray-100 hover:shadow-md hover:border-gray-200",
                "overflow-hidden",
                noteOpen ? (isEditingNote || !hasNote ? "h-75" : "h-60") : "h-28",
            )}
        >
            {/* Delete */}
            <button
                type="button"
                aria-label="Delete compensation"
                title="Delete"
                onClick={(e) => {
                    e.preventDefault();
                    e.stopPropagation();
                    onDelete(segment.id);
                }}
                className={clsx(
                    "absolute right-2 top-2 z-10",
                    "rounded-md p-0.5",
                    "text-red-200 hover:text-red-500 hover:bg-red-50",
                    "focus:outline-none focus:ring-2 focus:ring-red-300 w-8 h-8",
                )}
            >
                <FontAwesomeIcon icon={faTrashCan} style={{ fontSize: "15px", width: "15px", height: "15px" }} />
            </button>

            {/* Note button*/}
            <button
                type="button"
                aria-label={hasNote ? "View note" : "Add note"}
                title={hasNote ? "View note" : "Add note"}
                onClick={toggleNote}
                className={clsx(
                    "absolute right-2 bottom-2 z-10",
                    "rounded-md",
                    "text-gray-400 hover:text-gray-700 hover:bg-gray-50",
                    "focus:outline-none focus:ring-2 focus:ring-indigo-200",
                    "w-8 h-8 flex items-center justify-center",
                )}
            >
                <span className="relative inline-flex items-center justify-center">
                    <FontAwesomeIcon icon={faComment} style={{ fontSize: "16px", width: "16px", height: "16px" }} />
                    {!hasNote && (
                        <span className="absolute inset-0 flex items-center justify-center pb-[2px]">
                            <FontAwesomeIcon icon={faPlus} className="text-white " style={{ fontSize: "8px", width: "8px", height: "8px" }} />
                        </span>
                    )}
                </span>

            </button>

            {hasNote && noteOpen && (
                <button
                    type="button"
                    aria-label={isEditingNote ? "Cancel editing note" : "Edit note"}
                    title={isEditingNote ? "Cancel edit" : "Edit"}
                    onClick={(e) => {
                        e.preventDefault();
                        e.stopPropagation();

                        if (isEditingNote) {
                            // cancel
                            setIsEditingNote(false);
                            setDraftNote(noteValue);
                            setNoteError(null);
                        } else {
                            // start editing
                            setIsEditingNote(true);
                            setDraftNote(noteValue);
                            setNoteError(null);
                        }
                    }}
                    className={clsx(
                        "absolute right-12 bottom-2 z-10",
                        "rounded-md",
                        "text-gray-400 hover:text-gray-700 hover:bg-gray-50",
                        "focus:outline-none focus:ring-2 focus:ring-indigo-200",
                        "w-8 h-8 flex items-center justify-center",
                    )}
                >
                    <span className="relative inline-flex items-center justify-center">
                        <FontAwesomeIcon icon={faPen} style={{ fontSize: "14px", width: "14px", height: "14px" }} />
                        {isEditingNote && (
                            <span className="absolute -right-0.5 -top-0.5 transform rotate-45  text-red-600/90">
                                <FontAwesomeIcon
                                    icon={faPlus}
                                    style={{ fontSize: "10px", width: "10px", height: "10px" }}
                                />
                            </span>
                        )}
                    </span>
                </button>
            )}

            {/* Left Accent Bar */}
            <div
                className={clsx(
                    "w-1 shrink-0 transition-colors",
                    isActive ? "bg-red-500" : "bg-transparent group-hover:bg-red-300",
                )}
            />

            {/* Content */}
            <div className="flex-1 p-4 text-left">
                <div className="flex justify-between items-center mb-1">
                    <div className="flex items-center gap-2">
                        <span
                            aria-hidden="true"
                            className={clsx(
                                "w-2 h-2 rounded-full shrink-0 transition-transform duration-300",
                                isActive ? "bg-red-500" : "bg-gray-300 group-hover:bg-red-300",
                            )}
                        />
                        <time
                            dateTime={dateTimeRange}
                            className={clsx(
                                "text-sm font-medium",
                                isActive ? "text-red-600" : "text-gray-500 group-hover:text-red-400",
                            )}
                        >
                            {formattedStartTime} → {formattedEndTime}
                        </time>
                    </div>
                </div>

                <div className="flex flex-row items-center gap-2">
                    <div className={clsx("font-semibold", isActive ? "text-gray-900" : "text-gray-800")}>
                        {capitalizeFirstLetter(segment.compensationType)}
                    </div>

                    {isActive && (
                        <span className="text-xs px-2 py-0.5 rounded-full font-medium bg-red-100 text-red-600">
                            NOW
                        </span>
                    )}
                </div>

                <div className="text-sm text-gray-500 mt-1">
                    {capitalizeFirstLetter(segment.bodypart)} • {formattedDuration} duration
                </div>

                {/* Note area */}
                {noteOpen && (
                    <div
                        onClick={(e) => {
                            e.preventDefault();
                            e.stopPropagation();
                        }}
                        className="mt-3"
                    >
                        {!hasNote ? (
                            <div className="rounded-xl border border-gray-200 bg-white p-3 space-y-2">
                                <textarea
                                    value={draftNote}
                                    onChange={(e) => setDraftNote(e.target.value)}
                                    placeholder="Write your note..."
                                    rows={3}
                                    className="w-full px-3 py-2 rounded-lg border border-gray-200 bg-white text-sm text-gray-900 placeholder:text-gray-400 resize-none"
                                />

                                {noteError && <div className="text-sm text-red-600">{noteError}</div>}

                                <div className="flex justify-end">
                                    <button
                                        type="button"
                                        disabled={isSavingNote || !isChanged}
                                        onClick={saveNote}
                                        className="w-full h-9 px-4 rounded-xl bg-[#4C45FC] text-white text-sm font-semibold hover:bg-[#4C45FC]/90 disabled:opacity-60"
                                    >
                                        {isSavingNote ? "Adding..." : "Add"}
                                    </button>
                                </div>
                            </div>
                        ) : isEditingNote ? (
                            <div className="rounded-xl border border-gray-200 bg-white p-3 space-y-2">
                                <textarea
                                    value={draftNote}
                                    onChange={(e) => setDraftNote(e.target.value)}
                                    placeholder="Write your note..."
                                    rows={3}
                                    className="w-full px-3 py-2 rounded-lg border border-gray-200 bg-white text-sm text-gray-900 placeholder:text-gray-400 resize-none"
                                />

                                {noteError && <div className="text-sm text-red-600">{noteError}</div>}

                                <div className="flex gap-2 justify-end">
                                    <button
                                        type="button"
                                        disabled={isSavingNote || !isChanged}
                                        onClick={saveNote}
                                        className="w-full h-9 px-4 rounded-xl bg-[#4C45FC] text-white text-sm font-semibold hover:bg-[#4C45FC]/90 disabled:opacity-60"
                                    >
                                        {isSavingNote ? "Saving..." : "Save"}
                                    </button>
                                </div>
                            </div>
                        ) : (
                            <div className="rounded-xl border border-gray-200 bg-white p-3 text-sm text-gray-700">
                                <div className="pr-10 whitespace-pre-wrap overflow-y-auto h-15 max-h-15">
                                    {noteValue}
                                </div>
                            </div>
                        )}
                    </div>
                )}
            </div>
        </div>
    );
};