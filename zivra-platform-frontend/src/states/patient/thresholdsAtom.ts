import { atom } from "jotai";
import { CompensationThresholds } from "@/utils/compensationUtils";

export const patientThresholdsAtom = atom<Record<string, CompensationThresholds>>({});

