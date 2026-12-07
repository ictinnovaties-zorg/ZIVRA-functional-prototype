import {CompensationThresholds, DEFAULT_COMPENSATION_THRESHOLDS} from "@/utils/compensationUtils.ts";
import {useAtom} from "jotai";
import {patientThresholdsAtom} from "@/states/patient/thresholdsAtom.ts";
import {useEffect} from "react";
import {getPatientCompensationThresholds} from "@/services/settings/PatientSettingsService.ts";

export const usePatientCompensationThresholds = (patientId?: string): CompensationThresholds => {
    const [thresholdsMap] = useAtom(patientThresholdsAtom);

    useEffect(() => {
        if (patientId && !thresholdsMap[patientId]) {
            getPatientCompensationThresholds(patientId);
        }
    }, [patientId, thresholdsMap]);

    if (!patientId) return DEFAULT_COMPENSATION_THRESHOLDS;
    return thresholdsMap[patientId] || DEFAULT_COMPENSATION_THRESHOLDS;
};
