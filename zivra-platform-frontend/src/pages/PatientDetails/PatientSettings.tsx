import React, {useState, useEffect} from "react";
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {faTimes} from "@fortawesome/free-solid-svg-icons";
import {Tooltip, TooltipContent, TooltipTrigger} from "@radix-ui/react-tooltip";
import {
    getGlobalSettings,
    getPatientSettings,
    updatePatientCompensationThresholds,
    fetchAffectedSideDefinitions,
    AffectedSideOption
} from "@/services/settings/PatientSettingsService";
import CompensationThresholds, {ThresholdUpdates} from "@/components/ui/Settings/CompensationThresholds.tsx";

interface PatientSettingsProps {
    onClose: () => void;
    patientId?: string;
}

type PatientSettingsUpdates = Partial<{
    affectedSideId: number;
    threshold1: number;
    threshold2: number;
    useGlobal1: boolean;
    useGlobal2: boolean;
    showLogs: boolean;
}>;

const getTokenClaims = () => {
    const token = localStorage.getItem("token");
    if (!token) return null;
    return JSON.parse(atob(token.split(".")[1]));
};


export default function PatientSettings({onClose, patientId}: PatientSettingsProps) {
    const [affectedSideId, setAffectedSideId] = useState<number>(1);
    const [sideOptions, setSideOptions] = useState<AffectedSideOption[]>([]);

    const [threshold1, setThreshold1] = useState<number>(20);
    const [threshold2, setThreshold2] = useState<number>(70);
    const [useGlobal1, setUseGlobal1] = useState<boolean>(true);
    const [useGlobal2, setUseGlobal2] = useState<boolean>(false);
    const [globalThresholds, setGlobalThresholds] = useState<{ yellow: number; red: number } | null>(null);

    const [showDebugConsole, setShowDebugConsole] = useState<boolean>(true);
    const [saveStatus, setSaveStatus] = useState<"idle" | "saving" | "saved" | "error">("idle");

    useEffect(() => {
        if (!patientId) return;

        fetchAffectedSideDefinitions().then(options => {
            if (options) setSideOptions(options);
        });

        getGlobalSettings().then(g => {
            if (g) setGlobalThresholds({ yellow: g.compensationThresholdYellow, red: g.compensationThresholdRed });
        });

        getPatientSettings(patientId).then(data => {
            if (!data) return;
            setAffectedSideId(data.affectedSideId ?? 1);
            setThreshold1(data.compensationThresholdYellow ?? 20);
            setThreshold2(data.compensationThresholdRed ?? 70);
            setUseGlobal1(data.yellowCompensationUsesGlobal ?? true);
            setUseGlobal2(data.redCompensationUsesGlobal ?? true);
            setShowDebugConsole(data.showLogs ?? false);
        });
    }, [patientId]);


    const saveSettingsToBackend = async (updates: PatientSettingsUpdates) => {
        if (!patientId) return;
        setSaveStatus("saving");
        try {
            const claims = getTokenClaims();
            await updatePatientCompensationThresholds(patientId, {
                userId: patientId,
                therapistId: claims?.nameid,
                affectedSideId: updates.affectedSideId ?? affectedSideId,
                compensationThresholdYellow: updates.threshold1 ?? threshold1,
                yellowCompensationUsesGlobal: updates.useGlobal1 ?? useGlobal1,
                compensationThresholdRed: updates.threshold2 ?? threshold2,
                redCompensationUsesGlobal: updates.useGlobal2 ?? useGlobal2,
                showLogs: updates.showLogs ?? showDebugConsole,
            });
            setSaveStatus("saved");
            setTimeout(() => setSaveStatus("idle"), 3000);
        } catch (error) {
            console.error("Failed to save settings", error);
            setSaveStatus("error");
            setTimeout(() => setSaveStatus("idle"), 3000);
        }
    };

    const handleSideChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
        const newSide = Number(e.target.value);
        setAffectedSideId(newSide);
        saveSettingsToBackend({affectedSideId: newSide});
    };

    const handleDebugConsoleChange = () => {
        const newValue = !showDebugConsole;
        setShowDebugConsole(newValue);
        saveSettingsToBackend({showLogs: newValue});
    };

    const handleThresholdsSave = async (updates: ThresholdUpdates) => {
        const resolved = { ...updates };

        // When toggling global on, fetch and apply the global value
        if (updates.useGlobal1 === true || updates.useGlobal2 === true) {
            let globals = globalThresholds;
            if (!globals) {
                const fetched = await getGlobalSettings();
                if (fetched) {
                    globals = { yellow: fetched.compensationThresholdYellow, red: fetched.compensationThresholdRed };
                    setGlobalThresholds(globals);
                }
            }
            if (globals) {
                if (updates.useGlobal1 === true) {
                    resolved.threshold1 = globals.yellow;
                    setThreshold1(globals.yellow);
                }
                if (updates.useGlobal2 === true) {
                    resolved.threshold2 = globals.red;
                    setThreshold2(globals.red);
                }
            }
        }

        if (resolved.threshold1 !== undefined) setThreshold1(resolved.threshold1);
        if (resolved.threshold2 !== undefined) setThreshold2(resolved.threshold2);
        if (updates.useGlobal1 !== undefined) setUseGlobal1(updates.useGlobal1);
        if (updates.useGlobal2 !== undefined) setUseGlobal2(updates.useGlobal2);

        await saveSettingsToBackend(resolved);
    };

    return (
        <div className="mt-6 p-6 bg-white rounded-lg shadow-sm border border-gray-200 w-full ">
            <div className="flex items-center justify-between mb-6">
                <h2 className="text-xl font-bold text-gray-900">
                    Patient settings 
                    {saveStatus === "saving" && <span className="text-sm font-normal text-gray-500 ml-2">(Saving...)</span>}
                    {saveStatus === "saved" && <span className="text-sm font-normal text-green-600 ml-2">✓ Changes saved</span>}
                    {saveStatus === "error" && <span className="text-sm font-normal text-red-600 ml-2">Error saving changes</span>}
                </h2>
                <button
                    onClick={onClose}
                    className="text-gray-400 hover:text-gray-600 transition-colors"
                    aria-label="Close settings"
                >
                    <FontAwesomeIcon icon={faTimes} className="w-5 h-5"/>
                </button>
            </div>

            <div className="flex flex-col gap-6">
                {/* affected side */}
                <div>
                    <div className="flex items-center gap-2 mb-2">
                        <label className="text-md font-bold text-gray-800">Affected side</label>
                        <Tooltip>
                            <TooltipTrigger asChild>
                                <button
                                    type="button"
                                    onClick={(e) => e.preventDefault()}
                                    className="flex h-4 w-4 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-help"
                                    aria-label="Affected side help"
                                >
                                    <p className="self-center">?</p>
                                </button>
                            </TooltipTrigger>
                            <TooltipContent
                                side="top"
                                align="center"
                                className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg z-50"
                            >
                                <div className="font-medium">Affected side</div>
                                <div className="mt-1 text-white/80">
                                    Select which side of the patient is affected to adjust the tracking appropriately.
                                </div>
                            </TooltipContent>
                        </Tooltip>
                    </div>
                    <select
                        value={affectedSideId}
                        onChange={handleSideChange}
                        className="w-full max-w-xs border border-gray-300 rounded-md px-3 py-2 text-gray-700 focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
                    >
                        {sideOptions.map((opt) => (
                            <option key={opt.id} value={opt.id}>
                                {opt.definition}
                            </option>
                        ))}
                    </select>
                </div>

                <hr className="border-gray-200"/>

                {/* compensation thresholds */}
                <CompensationThresholds
                    threshold1={threshold1}
                    setThreshold1={setThreshold1}
                    threshold2={threshold2}
                    setThreshold2={setThreshold2}
                    useGlobal1={useGlobal1}
                    setUseGlobal1={setUseGlobal1}
                    useGlobal2={useGlobal2}
                    setUseGlobal2={setUseGlobal2}
                    onSaveAction={handleThresholdsSave}
                />

                <hr className="border-gray-200"/>

                {/* camera tracking */}
                <div>
                    <h3 className="text-lg font-bold text-gray-800 mb-4">Camera tracking</h3>
                    <label className="flex items-center gap-3 cursor-pointer group w-max">
                        <div className="relative flex items-center justify-center w-5 h-5">
                            <input
                                type="checkbox"
                                checked={showDebugConsole}
                                onChange={handleDebugConsoleChange}
                                className="peer appearance-none w-5 h-5 border-2 border-gray-800 rounded-sm checked:bg-white checked:border-gray-800 transition-colors cursor-pointer"
                            />
                            <svg
                                className="absolute w-3.5 h-3.5 pointer-events-none opacity-0 peer-checked:opacity-100 text-gray-800"
                                viewBox="0 0 20 20"
                                fill="none"
                                stroke="currentColor"
                                strokeWidth="3"
                                strokeLinecap="round"
                                strokeLinejoin="round"
                            >
                                <polyline points="4 10 8 14 16 6"/>
                            </svg>
                        </div>
                        <span className="text-gray-800 font-medium">Show debug console for patient</span>

                        <Tooltip>
                            <TooltipTrigger asChild>
                                <button
                                    type="button"
                                    onClick={(e) => e.preventDefault()}
                                    className="flex h-4 w-4 ml-1 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-help"
                                    aria-label="Debug console help"
                                >
                                    <p className="self-center">?</p>
                                </button>
                            </TooltipTrigger>
                            <TooltipContent
                                side="top"
                                align="center"
                                className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg z-50"
                            >
                                <div className="font-medium">Debug console</div>
                                <div className="mt-1 text-white/80">
                                    Enabling this will show debug console for patient when they are using the camera
                                    tracking feature during their exercise.
                                    <br/>This window shows details like
                                    <br/> - idk
                                    <br/> - idk
                                    <br/> - idk
                                    <br/>Keep in mind that this information is not official medical advice, and should
                                    not be regarded as such.
                                </div>
                            </TooltipContent>
                        </Tooltip>

                    </label>
                </div>
            </div>
        </div>
    );
}