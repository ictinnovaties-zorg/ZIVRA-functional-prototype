import {
    faEnvelope,
    faCog,
    faPlay,
    faPause,
} from "@fortawesome/free-solid-svg-icons";
import React, {useState} from "react";
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {Link} from "react-router-dom";
import {Button} from "@/components/ui/button";
import {Avatar} from "@/components/ui/Avatar";
import {
    getAverageCompensationSeverity,
    mapSeverityToTrafficLight,
    getSessionCompensationSeverity,
} from "@/utils/compensationUtils";
import TrafficLight from "@/components/ui/TrafficLight.tsx";
import {
    Tooltip,
    TooltipContent,
    TooltipTrigger,
} from "@radix-ui/react-tooltip";
import {usePatientSearch} from "@/hooks/patient/usePatientSearch.ts";
import AssignPatientForm from "@/components/AssignPatientForm.tsx";
import {useLocalStorage} from "@/hooks/useLocalStorage";
import {toast} from "@/hooks/use-toast";
import {Patient, PatientService} from "@/services/patient/PatientService";
import {
    Dialog,
    DialogContent,
    DialogHeader,
    DialogTitle,
    DialogDescription,
} from "@/components/ui/dialog";
import {patientThresholdsAtom} from "@/states/patient/thresholdsAtom";
import {useAtom} from "jotai";
import PatientSettingsEditor from "@/components/ui/Settings/PatientSettingsEditor.tsx";

type ColumnVisibilitySettings = {
    contactInformation: boolean;
    recentScores: boolean;
    scoreAverage: boolean;
    pauseTreatment: boolean;
    patientSettings: boolean;
};

const matchesSearch = (
    searchQuery: string,
    firstName: string,
    lastName: string,
    email: string,
): boolean => {
    if (!searchQuery.trim()) return true;

    const query = searchQuery.toLowerCase().trim();
    const fullName = `${firstName.toLowerCase()} ${lastName.toLowerCase()}`;

    return (
        firstName.toLowerCase().includes(query) ||
        lastName.toLowerCase().includes(query) ||
        fullName.includes(query) ||
        email.toLowerCase().includes(query)
    );
};

export default function Patients() {
    const {patients, sessionDataMap, loading, error} = usePatientSearch();
    const [showColumnSettings, setShowColumnSettings] = useState(false);
    const [patientSettingsPatient, setPatientSettingsPatient] =
        useState<Patient | null>(null);
    const [searchQuery, setSearchQuery] = useState("");
    const [thresholdsMap] = useAtom(patientThresholdsAtom);

    const [sortBy, setSortBy] = useState({
        sortBy: "name" as "name" | "score",
        sortOrder: "asc" as "asc" | "desc",
    });
    const [columnVisibility, setColumnVisibility] =
        useLocalStorage<ColumnVisibilitySettings>("patients_column_visibility", {
            contactInformation: true,
            recentScores: true,
            scoreAverage: true,
            pauseTreatment: true,
            patientSettings: true,
        });

    const severityOrder: Record<string, number> = {
        red: 3,
        yellow: 2,
        green: 1,
        gray: 0,
    };

    const lastNSessions: number = 7;
    const displayLastNSessions: number = 7;

    const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setSearchQuery(e.target.value);
    };

    function RecentScoresIndicator({patientId}: { patientId: string }) {
        const thresholds = thresholdsMap[patientId];
        const data = sessionDataMap[patientId];
        if (!data)
            return (
                <div className="flex gap-1">
                    <div className="w-3 h-3 rounded-full bg-gray-300"/>
                </div>
            );

        const recentSessions = [...data.sessions]
            .sort(
                (a, b) =>
                    new Date(a.sessionStart).getTime() -
                    new Date(b.sessionStart).getTime(),
            )
            .slice(-displayLastNSessions);

        const paddedSessions = Array(displayLastNSessions - recentSessions.length)
            .fill(null)
            .concat(recentSessions);

        const colorClasses: Record<string, string> = {
            red: "bg-traffic-red",
            yellow: "bg-traffic-yellow",
            green: "bg-traffic-green",
            gray: "bg-traffic-gray",
        };

        return (
            <div className="flex gap-1.5">
                {paddedSessions.map((session, index) => {
                    if (!session) {
                        return (
                            <div
                                key={index}
                                className="w-3 h-3 rounded-full bg-gray-200"
                                title="No session"
                            />
                        );
                    }

                    const status = mapSeverityToTrafficLight(
                        getSessionCompensationSeverity(session, data.compensationMap, thresholds),
                    );
                    const colorClass = colorClasses[status] || "bg-gray-300";

                    return (
                        <Link
                            key={index}
                            to={`/session/${session.id}`}
                            state={{patientId}}
                            className="cursor-pointer hover:opacity-75 transition-opacity"
                            title={`Session: ${new Date(session.sessionStart).toLocaleDateString()}`}
                        >
                            <div className={`w-3 h-3 rounded-full ${colorClass}`}/>
                        </Link>
                    );
                })}
            </div>
        );
    }

    function AverageScore({patientId}: { patientId: string }) {
        const thresholds = thresholdsMap[patientId];
        const data = sessionDataMap[patientId];
        if (!data)
            return (
                <span
                    className="inline-block w-4 h-4 rounded-full bg-gray-200"
                    title="loading"
                />
            );

        const severity = getAverageCompensationSeverity(
            data.sessions,
            data.compensationMap,
            lastNSessions,
            thresholds
        );
        const status = mapSeverityToTrafficLight(severity);
        return <TrafficLight active={status} innerOnly={true}></TrafficLight>;
    }

    function PauseTreatmentToggle({patient}: { patient: Patient }) {
        const [isPaused, setIsPaused] = useState(
            patient?.isTreatmentPaused ?? false,
        );
        const [loading, setLoading] = useState(false);
        const [showDialog, setShowDialog] = useState(false);

        const handleToggle = async () => {
            setLoading(true);
            try {
                await PatientService.setPatientTreatmentStatus(patient.id, !isPaused);
                setShowDialog(false);
                setIsPaused((prev: boolean) => !prev);
            } catch {
                toast({
                    title: "Error",
                    description: "Failed to update treatment status.",
                    variant: "destructive",
                });
            } finally {
                setLoading(false);
            }
        };

        const label = isPaused ? "Resume Treatment" : "Pause Treatment";

        return (
            <>
                <Dialog open={showDialog} onOpenChange={setShowDialog}>
                    <DialogContent>
                        <DialogHeader>
                            <DialogTitle>Change Treatment Status</DialogTitle>
                            <DialogDescription>
                                Are you sure you want to {isPaused ? "resume" : "pause"}{" "}
                                treatment for {patient.firstName} {patient.lastName}?{" "}
                                {isPaused
                                    ? "resuming treatment lets the patient show up in activity data."
                                    : "pausing treatment will remove the patient from activity data."}
                            </DialogDescription>
                        </DialogHeader>
                        <div className="flex gap-3 mt-2">
                            <button
                                onClick={() => setShowDialog(false)}
                                className="flex-1 border border-gray-200 text-sm font-medium py-2 rounded-xl hover:bg-gray-50 transition"
                            >
                                Cancel
                            </button>
                            <button
                                onClick={handleToggle}
                                disabled={loading}
                                className={`flex-1 ${isPaused ? "bg-[#4C45FC]" : "bg-red-500 hover:bg-red-600"} text-white text-sm font-medium py-2 rounded-xl transition disabled:opacity-50`}
                            >
                                {isPaused ? "Resume" : "Pause"} Treatment
                            </button>
                        </div>
                    </DialogContent>
                </Dialog>

                <div className="w-10 h-10 rounded-full bg-[#c8c5cb] flex items-center justify-center">
                    <div
                        onClick={() => setShowDialog(true)}
                        role="button"
                        aria-label={label}
                        aria-pressed={isPaused}
                        title={label}
                        className={`
          w-7 h-7 rounded-full flex items-center justify-center transition-all shadow-sm
          bg-white text-[#4B5563] hover:bg-gray-50 active:scale-95
          ${loading ? "opacity-50 cursor-wait" : "cursor-pointer"}
        `}
                    >
                        <FontAwesomeIcon
                            icon={isPaused ? faPlay : faPause}
                            className={`scale-125 ${isPaused ? "translate-x-[1px]" : ""}`}
                        />
                    </div>
                </div>
            </>
        );
    }

    function getPatientSortScore(patientId: string): number {
        const data = sessionDataMap[patientId];
        if (!data) return -1;
        const severity = getAverageCompensationSeverity(
            data.sessions,
            data.compensationMap,
            lastNSessions,
            thresholdsMap[patientId]
        );
        const status = mapSeverityToTrafficLight(severity);

        return severityOrder[status] ?? -1;
    }

    const filteredPatients = patients.filter((patient) =>
        matchesSearch(
            searchQuery,
            patient.firstName,
            patient.lastName,
            patient.email,
        ),
    );

    const sortedPatients = [...filteredPatients].sort((a, b) => {
        if (sortBy.sortBy === "name") {
            const nameA = `${a.firstName} ${a.lastName}`.toLowerCase();
            const nameB = `${b.firstName} ${b.lastName}`.toLowerCase();

            const compareResult = nameA.localeCompare(nameB);
            return sortBy.sortOrder === "asc" ? compareResult : -compareResult;
        }

        if (sortBy.sortBy === "score") {
            const diff = getPatientSortScore(b.id) - getPatientSortScore(a.id);
            return sortBy.sortOrder === "desc" ? -diff : diff;
        }

        return 0;
    });
    const handleSort = (field: "name" | "score") => {
        setSortBy((prev) => ({
            ...prev,
            sortBy: field,
            sortOrder:
                prev.sortBy === field && prev.sortOrder === "asc" ? "desc" : "asc",
        }));
    };

    const toggleColumnVisibility = (column: keyof ColumnVisibilitySettings) => {
        setColumnVisibility((prev) => ({
            ...prev,
            [column]: !prev[column],
        }));
    };

    if (loading) {
        return (
            <div className="flex justify-center items-center h-64">
                Loading patients...
            </div>
        );
    }

    if (error) {
        return (
            <div className="text-center text-red-600 bg-red-100 px-4 py-2 rounded-md mb-4">
                {error}
            </div>
        );
    }

    return (
        <div className="p-6">
            <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center mb-6 gap-3">
                <div className="flex items-center gap-3">
                    <h1 className="text-2xl font-bold">Patients</h1>
                    <Tooltip>
                        <TooltipTrigger asChild>
                            <button
                                onClick={() => setShowColumnSettings(!showColumnSettings)}
                                className="p-2 hover:bg-gray-100 mt-1 pb-1 rounded-lg transition-colors"
                                aria-label="Column settings"
                            >
                                <FontAwesomeIcon
                                    icon={faCog}
                                    className="text-gray-600 text-lg"
                                />
                            </button>
                        </TooltipTrigger>
                        <TooltipContent side="right">Column settings</TooltipContent>
                    </Tooltip>
                </div>
                <div className="relative w-full sm:w-auto text-sm mr-2">
                    <input
                        type="text"
                        placeholder="Search patients..."
                        className="pl-10 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-[#4C45FC] w-full"
                        value={searchQuery}
                        onChange={handleSearchChange}
                    />
                    <span className="absolute left-3 text-gray-400 self-center">🔍</span>
                </div>
            </div>

            {/*column settings*/}
            {showColumnSettings && (
                <div className="mb-4 p-4 bg-white rounded-lg shadow border border-gray-200">
                    <div className="flex items-center justify-between mb-4">
                        <h3 className="text-md font-bold text-gray-700">Show columns:</h3>
                        <button
                            onClick={() => setShowColumnSettings(false)}
                            className="text-gray-500 hover:text-gray-700 text-lg"
                            aria-label="Close settings"
                        >
                            ×
                        </button>
                    </div>
                    <div className="flex flex-col gap-3">
                        <label className="flex items-center gap-2 cursor-pointer">
                            <input
                                type="checkbox"
                                checked={columnVisibility.contactInformation}
                                onChange={() => toggleColumnVisibility("contactInformation")}
                                className="w-4 h-4 rounded border-gray-300 text-[#4C45FC]"
                            />
                            <span className="text-sm text-gray-600">Contact Information</span>
                            <Tooltip>
                                <TooltipTrigger asChild>
                                    <button
                                        type="button"
                                        className="flex h-4 w-4 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500"
                                        aria-label="Contact information help"
                                        disabled
                                    >
                                        <p className="self-center">?</p>
                                    </button>
                                </TooltipTrigger>
                                <TooltipContent
                                    side="right"
                                    align="center"
                                    className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
                                >
                                    <div className="font-medium">Shows the patient's email</div>
                                </TooltipContent>
                            </Tooltip>
                        </label>
                        <label className="flex items-center gap-2 cursor-pointer">
                            <input
                                type="checkbox"
                                checked={columnVisibility.recentScores}
                                onChange={() => toggleColumnVisibility("recentScores")}
                                className="w-4 h-4 rounded border-gray-300 text-[#4C45FC]"
                            />
                            <span className="text-sm text-gray-600">Recent Scores</span>
                            <Tooltip>
                                <TooltipTrigger asChild>
                                    <button
                                        type="button"
                                        className="flex h-4 w-4 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500"
                                        aria-label="Recent scores help"
                                        disabled
                                    >
                                        <p className="self-center">?</p>
                                    </button>
                                </TooltipTrigger>
                                <TooltipContent
                                    side="right"
                                    align="center"
                                    className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
                                >
                                    <div className="font-medium">
                                        Shows the compensation scores of the patient's last{" "}
                                        {displayLastNSessions} sessions
                                    </div>
                                </TooltipContent>
                            </Tooltip>
                        </label>
                        <label className="flex items-center gap-2 cursor-pointer">
                            <input
                                type="checkbox"
                                checked={columnVisibility.scoreAverage}
                                onChange={() => toggleColumnVisibility("scoreAverage")}
                                className="w-4 h-4 rounded border-gray-300 text-[#4C45FC]"
                            />
                            <span className="text-sm text-gray-600">Score Average</span>
                            <Tooltip>
                                <TooltipTrigger asChild>
                                    <button
                                        type="button"
                                        className="flex h-4 w-4 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500"
                                        aria-label="Score average help"
                                        disabled
                                    >
                                        <p className="self-center">?</p>
                                    </button>
                                </TooltipTrigger>
                                <TooltipContent
                                    side="right"
                                    align="center"
                                    className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
                                >
                                    <div className="font-medium">
                                        Shows the average compensation score of the patient's last{" "}
                                        {lastNSessions} sessions
                                    </div>
                                </TooltipContent>
                            </Tooltip>
                        </label>

                        <label className="flex items-center gap-2 cursor-pointer">
                            <input
                                type="checkbox"
                                checked={columnVisibility.pauseTreatment}
                                onChange={() => toggleColumnVisibility("pauseTreatment")}
                                className="w-4 h-4 rounded border-gray-300 text-[#4C45FC]"
                            />
                            <span className="text-sm text-gray-600">Pause Treatment</span>
                            <Tooltip>
                                <TooltipTrigger asChild>
                                    <button
                                        type="button"
                                        className="flex h-4 w-4 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300"
                                        disabled
                                    >
                                        <p className="self-center">?</p>
                                    </button>
                                </TooltipTrigger>
                                <TooltipContent
                                    side="right"
                                    className="rounded-md bg-gray-900 px-3 py-2 text-xs text-white shadow-lg"
                                >
                                    <div className="font-medium">
                                        Shows the pause/resume treatment toggle for every patient.
                                        Pausing treatment prevents patients from showing up in
                                        activity data.
                                    </div>
                                </TooltipContent>
                            </Tooltip>
                        </label>

                        <label className="flex items-center gap-2 cursor-pointer">
                            <input
                                type="checkbox"
                                checked={columnVisibility.patientSettings}
                                onChange={() => toggleColumnVisibility("patientSettings")}
                                className="w-4 h-4  border-gray-300 text-[#4C45FC]"
                            />
                            <span className="text-sm text-gray-600">Patient Settings</span>
                            <Tooltip>
                                <TooltipTrigger asChild>
                                    <button
                                        type="button"
                                        className=" flex h-4 w-4 justify-center border pl-[1px] border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500"
                                        aria-label="Patient settings"
                                        disabled
                                    >
                                        <p className="self-center pt-0.5">?</p>
                                    </button>
                                </TooltipTrigger>

                                <TooltipContent
                                    side="top"
                                    align="center"
                                    className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
                                >
                                    <div className="font-medium">
                                        Allows you to configure patient-specific settings
                                    </div>
                                </TooltipContent>
                            </Tooltip>
                        </label>

                    </div>
                </div>
            )}

            <div className="bg-white rounded-lg shadow overflow-hidden">
                <div className="overflow-x-auto">
                    <table className="min-w-full divide-y divide-gray-200">
                        <thead className="bg-gray-50">
                        <tr>
                            <th
                                className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider cursor-pointer"
                                onClick={() => handleSort("name")}
                            >
                                <div className="flex items-center gap-1">
                                    {sortBy.sortBy === "name" && (
                                        <span className="ml-1">
                        {sortBy.sortOrder === "asc" ? "↓" : "↑"}
                      </span>
                                    )}
                                    Name
                                </div>
                            </th>
                            {columnVisibility.contactInformation && (
                                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider justify-items-center">
                                    Contact information
                                </th>
                            )}
                            {columnVisibility.recentScores && (
                                <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider justify-items-center">
                                    <div className="flex items-center gap-1">
                                        Recent scores
                                        <Tooltip>
                                            <TooltipTrigger asChild>
                                                <button
                                                    type="button"
                                                    className=" flex h-4 w-4 justify-center border pl-[1px] border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500"
                                                    aria-label="Average compensation level help"
                                                    disabled
                                                >
                                                    <p className="self-center pt-0.5">?</p>
                                                </button>
                                            </TooltipTrigger>

                                            <TooltipContent
                                                side="top"
                                                align="center"
                                                className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
                                            >
                                                <div className="font-medium">
                                                    Recent scores shows the compensation scores of the
                                                    last {displayLastNSessions} sessions
                                                </div>
                                                <div className="mt-1 text-white/80">
                                                    <ul className="space-y-1">
                                                        <li className="flex items-center">
                                <span
                                    aria-hidden="true"
                                    className="mr-2 inline-block h-3 w-3 bg-traffic-red rounded-sm"
                                />
                                                            High compensation
                                                        </li>
                                                        <li className="flex items-center">
                                <span
                                    aria-hidden="true"
                                    className="mr-2 inline-block h-3 w-3 bg-traffic-yellow rounded-sm"
                                />
                                                            Some compensation
                                                        </li>
                                                        <li className="flex items-center">
                                <span
                                    aria-hidden="true"
                                    className="mr-2 inline-block h-3 w-3 bg-traffic-green rounded-sm"
                                />
                                                            No compensation
                                                        </li>
                                                        <li className="flex items-center">
                                <span
                                    aria-hidden="true"
                                    className="mr-2 inline-block h-3 w-3 bg-traffic-gray rounded-sm"
                                />
                                                            No compensation data available
                                                        </li>
                                                    </ul>
                                                </div>
                                            </TooltipContent>
                                        </Tooltip>
                                    </div>
                                </th>
                            )}
                            {columnVisibility.scoreAverage && (
                                <th
                                    className="px-6 py-3 text-xs font-medium text-gray-500 uppercase tracking-wider cursor-pointer justify-items-center"
                                    onClick={() => handleSort("score")}
                                >
                                    <div className="flex items-center gap-1">
                                        {sortBy.sortBy === "score" && (
                                            <span className="ml-1">
                          {sortBy.sortOrder === "asc" ? "↓" : "↑"}
                        </span>
                                        )}
                                        Score average
                                        <Tooltip>
                                            <TooltipTrigger asChild>
                                                <button
                                                    type="button"
                                                    className=" flex h-4 w-4 justify-center border pl-[1px] border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500"
                                                    aria-label="Average compensation level help"
                                                    disabled
                                                >
                                                    <p className="self-center pt-0.5">?</p>
                                                </button>
                                            </TooltipTrigger>

                                            <TooltipContent
                                                side="top"
                                                align="center"
                                                className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
                                            >
                                                <div className="font-medium">
                                                    Average compensation score of the last{" "}
                                                    {lastNSessions} sessions
                                                </div>
                                                <div className="mt-1 text-white/80">
                                                    <ul className="space-y-1">
                                                        <li className="flex items-center">
                                <span
                                    aria-hidden="true"
                                    className="mr-2 inline-block h-3 w-3 bg-traffic-red rounded-sm"
                                />
                                                            High compensation
                                                        </li>
                                                        <li className="flex items-center">
                                <span
                                    aria-hidden="true"
                                    className="mr-2 inline-block h-3 w-3 bg-traffic-yellow rounded-sm"
                                />
                                                            Some compensation
                                                        </li>
                                                        <li className="flex items-center">
                                <span
                                    aria-hidden="true"
                                    className="mr-2 inline-block h-3 w-3 bg-traffic-green rounded-sm"
                                />
                                                            No compensation
                                                        </li>
                                                        <li className="flex items-center">
                                <span
                                    aria-hidden="true"
                                    className="mr-2 inline-block h-3 w-3 bg-traffic-gray rounded-sm"
                                />
                                                            No compensation data available
                                                        </li>
                                                    </ul>
                                                </div>
                                            </TooltipContent>
                                        </Tooltip>
                                    </div>
                                </th>
                            )}
                            {columnVisibility.pauseTreatment && (
                                <th className="px-6 py-3 text-xs font-medium text-gray-500 uppercase tracking-wider cursor-pointer justify-items-center">
                                    <div className="flex items-center gap-1">
                                        Pausing treatment
                                        <Tooltip>
                                            <TooltipTrigger asChild>
                                                <button
                                                    type="button"
                                                    className=" flex h-4 w-4 justify-center border pl-[1px] border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500"
                                                    aria-label="Pausing treatment help"
                                                    disabled
                                                >
                                                    <p className="self-center pt-0.5">?</p>
                                                </button>
                                            </TooltipTrigger>

                                            <TooltipContent
                                                side="top"
                                                align="center"
                                                className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
                                            >
                                                <div className="font-medium">
                                                    Toggle to pause or resume treatment for a patient.
                                                </div>
                                                <div className="mt-1 text-white/80">
                                                    <p className="text-left">
                                                        Pausing treatment prefents patients from showing
                                                        up in activity data.
                                                    </p>
                                                </div>
                                            </TooltipContent>
                                        </Tooltip>
                                    </div>
                                </th>
                            )}
                            {columnVisibility.patientSettings && (
                                <th className="px-6 py-3 text-xs font-medium text-gray-500 uppercase tracking-wider justify-items-center">
                                    <div className="flex items-center gap-1">

                                        Patient settings
                                        <Tooltip>
                                            <TooltipTrigger asChild>
                                                <button
                                                    type="button"
                                                    className=" flex h-4 w-4 justify-center border pl-[1px] border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500"
                                                    aria-label="Patient settings"
                                                    disabled
                                                >
                                                    <p className="self-center pt-0.5">?</p>
                                                </button>
                                            </TooltipTrigger>

                                            <TooltipContent
                                                side="top"
                                                align="center"
                                                className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
                                            >
                                                <div className="font-medium">
                                                    Allows you to configure patient-specific settings
                                                </div>
                                            </TooltipContent>
                                        </Tooltip>
                                    </div>
                                </th>
                            )}
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider w-48">
                            </th>
                        </tr>
                        </thead>

                        <tbody className="bg-white divide-y divide-gray-200">
                        {sortedPatients.map((patient) => (
                            <tr key={patient.id} className="hover:bg-gray-50">
                                <td className="px-6 py-4 whitespace-nowrap">
                                    <div className="flex items-center">
                                        <Avatar
                                            firstName={patient.firstName}
                                            lastName={patient.lastName}
                                            size="md"
                                        />
                                        <div className="ml-4">
                                            <div className="text-sm font-medium text-gray-900">
                                                {patient.firstName} {patient.lastName}
                                            </div>
                                        </div>
                                    </div>
                                </td>
                                {columnVisibility.contactInformation && (
                                    <td className="px-6 py-4 whitespace-nowrap">
                                        <div className="text-sm text-gray-900">
                                            <a
                                                href={`mailto:${patient.email}`}
                                                className="text-[#4C45FC] hover:text-[#4C45FC]/90"
                                            >
                                                <FontAwesomeIcon icon={faEnvelope} className="mr-2"/>
                                                {patient.email}
                                            </a>
                                        </div>
                                    </td>
                                )}
                                {columnVisibility.recentScores && (
                                    <td className="px-6 py-4 whitespace-nowrap justify-items-center pl-4">
                                        <RecentScoresIndicator patientId={patient.id}/>
                                    </td>
                                )}
                                {columnVisibility.scoreAverage && (
                                    <td className="px-6 py-4 whitespace-nowrap justify-items-center">
                                        <AverageScore patientId={patient.id}/>
                                    </td>
                                )}

                                {columnVisibility.pauseTreatment && (
                                    <td className="px-6 py-4 whitespace-nowrap justify-items-center">
                                        <PauseTreatmentToggle patient={patient}/>
                                    </td>
                                )}

                                {columnVisibility.patientSettings && (
                                    <td className="px-6 py-4 whitespace-nowrap justify-items-center">
                                        <button
                                            onClick={() => {
                                                import('@/services/settings/PatientSettingsService').then(({getPatientCompensationThresholds}) => {
                                                    getPatientCompensationThresholds(patient.id);
                                                });
                                                setPatientSettingsPatient(patient);
                                            }}
                                            className="w-10 h-10 rounded-full  flex items-center justify-center hover:bg-[#bdbac2] transition"
                                            aria-label={`Open settings for ${patient.firstName} ${patient.lastName}`}
                                            title="Patient settings"
                                        >
                                            <div
                                                className="w-7 h-7 rounded-full flex items-center justify-center bg-white text-gray-600 shadow-sm">
                                                <FontAwesomeIcon icon={faCog} className="scale-125"/>
                                            </div>
                                        </button>
                                    </td>
                                )}

                                <td className="px-2 whitespace-nowrap text-sm font-medium w-55">
                                    <Link
                                        to={`/patients/${patient.id}`}
                                        className="text-purple-600 hover:text-purple-900"
                                    >
                                        <Button className="w-full bg-[#4C45FC] text-white rounded-xl">
                                            View profile
                                        </Button>
                                    </Link>
                                </td>
                            </tr>
                        ))}
                        </tbody>
                    </table>
                </div>
            </div>
            <div className="mt-8">
                <AssignPatientForm/>
            </div>

            {patientSettingsPatient && (
                <PatientSettingsEditor
                    patient={patientSettingsPatient}
                    open={Boolean(patientSettingsPatient)}
                    onOpenChange={(isOpen) => {
                        if (!isOpen) {
                            setPatientSettingsPatient(null);
                        }
                    }}
                />
            )}
        </div>
    );
}