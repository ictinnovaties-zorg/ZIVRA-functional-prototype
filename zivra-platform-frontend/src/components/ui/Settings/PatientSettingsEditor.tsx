import React, { useState } from "react";
import {
    Dialog,
    DialogContent,
    DialogHeader,
    DialogTitle,
    DialogDescription,
} from "@/components/ui/dialog";
import { Patient } from "@/services/patient/PatientService";
import {
    getGlobalSettings,
    getPatientSettings,
    updatePatientCompensationThresholds,
    fetchAffectedSideDefinitions,
    AffectedSideOption
} from "@/services/settings/PatientSettingsService";
import CompensationThresholds, { ThresholdUpdates } from "@/components/ui/Settings/CompensationThresholds.tsx";

interface PatientSettingsEditorProps {
    patient: Patient;
    open: boolean;
    onOpenChange: (open: boolean) => void;
}

export default function PatientSettingsEditor({
                                                  patient,
                                                  open,
                                                  onOpenChange,
                                              }: PatientSettingsEditorProps) {
    const [affectedSideId, setAffectedSideId] = useState<number>(1);
    const [sideOptions, setSideOptions] = useState<AffectedSideOption[]>([]);
    const [threshold1, setThreshold1] = useState<number>(20);
    const [threshold2, setThreshold2] = useState<number>(70);
    const [useGlobal1, setUseGlobal1] = useState<boolean>(true);
    const [useGlobal2, setUseGlobal2] = useState<boolean>(true);
    const [globalThresholds, setGlobalThresholds] = useState<{ yellow: number; red: number } | null>(null);
    const [showDebugConsole, setShowDebugConsole] = useState<boolean>(false);
    const [isLoadingSettings, setIsLoadingSettings] = useState(false);
    const [saveStatus, setSaveStatus] = useState<"idle" | "saving" | "saved" | "error">("idle");

    React.useEffect(() => {
        if (!open) return;

        let isMounted = true;
        const loadSettings = async () => {
            setIsLoadingSettings(true);
            try {
                const [data, options, globals] = await Promise.all([
                    getPatientSettings(patient.id),
                    fetchAffectedSideDefinitions(),
                    getGlobalSettings()
                ]);

                if (!isMounted) return;

                if (options) setSideOptions(options);
                if (globals) setGlobalThresholds({ yellow: globals.compensationThresholdYellow, red: globals.compensationThresholdRed });

                if (data) {
                    setAffectedSideId(data.affectedSideId);
                    setThreshold1(data.compensationThresholdYellow);
                    setThreshold2(data.compensationThresholdRed);
                    setUseGlobal1(data.yellowCompensationUsesGlobal);
                    setUseGlobal2(data.redCompensationUsesGlobal);
                    setShowDebugConsole(data.showLogs);
                }
            } catch {
                setSaveStatus("error");
                setTimeout(() => setSaveStatus("idle"), 3000);
            } finally {
                if (isMounted) setIsLoadingSettings(false);
            }
        };

        loadSettings();
        return () => {
            isMounted = false;
        };
    }, [open, patient.id]);

    const getTokenClaims = () => {
        const token = localStorage.getItem("token");
        if (!token) return null;
        return JSON.parse(atob(token.split(".")[1]));
    };

    const saveSettingsToBackend = async (updates: Partial<{
        affectedSideId: number;
        threshold1: number;
        threshold2: number;
        useGlobal1: boolean;
        useGlobal2: boolean;
        showLogs: boolean;
    }>) => {
        setSaveStatus("saving");
        try {
            const claims = getTokenClaims();
            await updatePatientCompensationThresholds(patient.id, {
                userId: patient.id,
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
        } catch {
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
        <Dialog open={open} onOpenChange={onOpenChange}>
            <DialogContent className="sm:max-w-3xl flex flex-col max-h-[85vh]">
                <DialogHeader>
                    <DialogTitle>
                        Patient settings: {patient.firstName} {patient.lastName} 
                        {saveStatus === "saving" && <span className="text-sm font-normal text-gray-500 ml-2">(Saving...)</span>}
                        {saveStatus === "saved" && <span className="text-sm font-normal text-green-600 ml-2">✓ Changes saved</span>}
                        {saveStatus === "error" && <span className="text-sm font-normal text-red-600 ml-2">Error saving changes</span>}
                    </DialogTitle>
                    <DialogDescription>
                        Changes are saved automatically as you make them.
                    </DialogDescription>
                </DialogHeader>

                {/* Scrollable content area */}
                <div className="overflow-y-auto flex-1">
                    {isLoadingSettings ? (
                        <div className="py-4 text-sm text-gray-600">Loading settings...</div>
                    ) : (
                        <div className="space-y-6 pr-4">
                            <div className="flex flex-col gap-1">
                                <label className="text-md font-bold text-gray-800">Affected side:</label>
                                <select
                                    value={affectedSideId}
                                    onChange={handleSideChange}
                                    className="mt-2 w-full max-w-xs border border-gray-300 rounded-md px-3 py-2 text-gray-700 focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
                                >
                                    {sideOptions.map((opt) => (
                                        <option key={opt.id} value={opt.id}>
                                            {opt.definition}
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <hr className="border-gray-200" />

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

                            <hr className="border-gray-200" />

                            <div>
                                <h3 className="text-lg font-bold text-gray-800 mb-3">Camera tracking</h3>
                                <label className="flex items-center gap-3 cursor-pointer group w-max">
                                    <input
                                        type="checkbox"
                                        checked={showDebugConsole}
                                        onChange={handleDebugConsoleChange}
                                        className="w-5 h-5"
                                    />
                                    <span className="text-gray-800 font-medium">
                    Show debug console for patient
                  </span>
                                </label>
                            </div>
                        </div>
                    )}
                </div>
                
            </DialogContent>
        </Dialog>
    );
}
