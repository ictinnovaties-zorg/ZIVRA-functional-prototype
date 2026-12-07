import {useEffect, useState} from "react";
import CompensationThresholds, {ThresholdUpdates} from "@/components/ui/Settings/CompensationThresholds";
import {getGlobalSettings, updateGlobalSettings} from "@/services/settings/PatientSettingsService";
import {DashboardWidgetCard} from "@/components/dashboard/DashboardWidgetCard.tsx";
import {getUserRole} from "@/services/auth/UserService.ts";

const getTokenClaims = () => {
    const token = localStorage.getItem("token");
    if (!token) return null;
    try {
        return JSON.parse(atob(token.split(".")[1]));
    } catch {
        return null;
    }
};

export default function Settings() {
    const [threshold1, setThreshold1] = useState<number>(20);
    const [threshold2, setThreshold2] = useState<number>(70);
    const [isSaving, setIsSaving] = useState(false);
    const role = getUserRole();

    useEffect(() => {
        if (role !== "Therapist") return;

        const claims = getTokenClaims();
        if (!claims?.nameid) return;
        getGlobalSettings().then((globals) => {
            if (!globals) return;
            setThreshold1(globals.compensationThresholdYellow ?? 20);
            setThreshold2(globals.compensationThresholdRed ?? 70);
        });
    }, [role]);

    const handleSave = async (updates: ThresholdUpdates) => {
        const payload = {
            compensationThresholdYellow: updates.threshold1 ?? threshold1,
            compensationThresholdRed: updates.threshold2 ?? threshold2,
        };

        setIsSaving(true);
        try {
            await updateGlobalSettings(payload);
            if (updates.threshold1 !== undefined) setThreshold1(updates.threshold1);
            if (updates.threshold2 !== undefined) setThreshold2(updates.threshold2);
        } catch (err) {
            console.error("Failed to update global settings", err);
        } finally {
            setIsSaving(false);
        }
    };

    return (
        <div className="p-6">
            <div className="max-w-4xl">
                <h1 className="text-2xl font-bold mb-4">Global settings</h1>

                {isSaving && <div className="text-sm text-gray-500 mb-2">Saving...</div>}

                {role === "Therapist" && (
                <DashboardWidgetCard>
                    <div className="space-y-4">

                        <div className="pt-2 border-b border-gray-200">
                            <CompensationThresholds
                                threshold1={threshold1}
                                setThreshold1={setThreshold1}
                                threshold2={threshold2}
                                setThreshold2={setThreshold2}
                                useGlobal1={false}
                                setUseGlobal1={() => {}}
                                useGlobal2={false}
                                setUseGlobal2={() => {}}
                                isGlobalContext={true}
                                onSaveAction={handleSave}
                            />
                        </div>

                    </div>
                </DashboardWidgetCard>
                    )}
            </div>
        </div>
    );
}
