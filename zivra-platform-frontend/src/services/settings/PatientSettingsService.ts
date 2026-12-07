import axios from "axios";
import {config} from "@/configs/AppConfig";
import {getDefaultStore} from "jotai";
import {
    CompensationThresholds,
    DEFAULT_COMPENSATION_THRESHOLDS
} from "@/utils/compensationUtils";
import {
    patientThresholdsAtom
} from "@/states/patient/thresholdsAtom";

export interface AffectedSideOption {
    id: number;
    definition: string;
}

let affectedSidesFetchPromise: Promise<AffectedSideOption[]> | null = null;

export const fetchAffectedSideDefinitions =
    async (): Promise<AffectedSideOption[]> => {
        if (affectedSidesFetchPromise) return affectedSidesFetchPromise;
        affectedSidesFetchPromise = (async () => {
            const token = localStorage.getItem("token");
            if (!token) throw new Error("No access");

            const baseUrl = config.apiUrl.replace(/\/+$/, "");
            const url = `${baseUrl}/${config.endpoints.setting.getAffectedSideDefinitions}`;
            try {
                const response = await axios.get<AffectedSideOption[]>(url, {
                    headers: {
                        Authorization: `Bearer ${token}`,
                    },
                });

                return response.data;
            } catch (error) {
                if (axios.isAxiosError(error) && error.response) {
                    const text = JSON.stringify(error.response.data).slice(0, 300);
                    throw new Error(
                        `Error retrieving affected side definitions (${error.response.status}): ${text}`
                    );
                }
                throw error;
            } finally {
                affectedSidesFetchPromise = null;
            }
        })();
        return affectedSidesFetchPromise;
    };

const fetchPromises = new Map<string, Promise<CompensationThresholds>>();

export interface FullPatientSettings {
    affectedSideId: number;
    compensationThresholdYellow: number;
    compensationThresholdRed: number;
    yellowCompensationUsesGlobal: boolean;
    redCompensationUsesGlobal: boolean;
    showLogs: boolean;
}

const patientSettingsPromisesMap = new Map<string, Promise<FullPatientSettings | null>>();

export const getPatientSettings = async (patientId: string): Promise<FullPatientSettings | null> => {
    if (patientSettingsPromisesMap.has(patientId)) return patientSettingsPromisesMap.get(patientId)!;
    const promise = (async () => {
        try {
            const token = localStorage.getItem("token");
            const baseUrl = config.apiUrl.replace(/\/+$/, "");
            const url = `${baseUrl}/${config.endpoints.setting.patient(patientId)}`;
            const response = await axios.get(url, {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            });
            const data = response.data;
            
            if (data.yellowCompensationUsesGlobal || data.redCompensationUsesGlobal) {
                const globalSettings = await getGlobalSettings();
                if (globalSettings) {
                    if (data.yellowCompensationUsesGlobal) {
                        data.compensationThresholdYellow = globalSettings.compensationThresholdYellow;
                    }
                    if (data.redCompensationUsesGlobal) {
                        data.compensationThresholdRed = globalSettings.compensationThresholdRed;
                    }
                }
            }
            return data;
        } catch (err) {
            if (axios.isAxiosError(err) && err.response && err.response.status === 404) {
                const globalSettings = await getGlobalSettings();
                return {
                    affectedSideId: 3,
                    compensationThresholdYellow: globalSettings?.compensationThresholdYellow ?? 20,
                    compensationThresholdRed: globalSettings?.compensationThresholdRed ?? 70,
                    yellowCompensationUsesGlobal: true,
                    redCompensationUsesGlobal: true,
                    showLogs: false,
                };
            }
            console.warn("Could not load patient settings.", err);
            return null;
        } finally {
            patientSettingsPromisesMap.delete(patientId);
        }
    })();
    patientSettingsPromisesMap.set(patientId, promise);
    return promise;
};


export const getPatientSettingsWithoutGlobal = async (patientId: string): Promise<FullPatientSettings | null> => {
    if (patientSettingsPromisesMap.has(patientId)) return patientSettingsPromisesMap.get(patientId)!;
    const promise = (async () => {
        try {
            const token = localStorage.getItem("token");
            const baseUrl = config.apiUrl.replace(/\/+$/, "");
            const url = `${baseUrl}/${config.endpoints.setting.patient(patientId)}`;
            const response = await axios.get(url, {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            });
            const data = response.data;

            // if (data.yellowCompensationUsesGlobal || data.redCompensationUsesGlobal) {
            //     const globalSettings = await getGlobalSettings();
            //     if (globalSettings) {
            //         if (data.yellowCompensationUsesGlobal) {
            //             data.compensationThresholdYellow = globalSettings.compensationThresholdYellow;
            //         }
            //         if (data.redCompensationUsesGlobal) {
            //             data.compensationThresholdRed = globalSettings.compensationThresholdRed;
            //         }
            //     }
            // }
            return data;
        } catch (err) {
            if (axios.isAxiosError(err) && err.response && err.response.status === 404) {
                const globalSettings = await getGlobalSettings();
                return {
                    affectedSideId: 3,
                    compensationThresholdYellow: globalSettings?.compensationThresholdYellow ?? 20,
                    compensationThresholdRed: globalSettings?.compensationThresholdRed ?? 70,
                    yellowCompensationUsesGlobal: true,
                    redCompensationUsesGlobal: true,
                    showLogs: false,
                };
            }
            console.warn("Could not load patient settings.", err);
            return null;
        } finally {
            patientSettingsPromisesMap.delete(patientId);
        }
    })();
    patientSettingsPromisesMap.set(patientId, promise);
    return promise;
};

/** fetches user-specific settings (such as compensation thresholds) from the backend,
 * optimized with jotai caching and promise deduplication.
 */
export const getPatientCompensationThresholds = async (patientId: string): Promise<CompensationThresholds> => {
    const store = getDefaultStore();
    const currentCache = store.get(patientThresholdsAtom);

    if (currentCache[patientId]) {
        return currentCache[patientId];
    }

    if (fetchPromises.has(patientId)) {
        return fetchPromises.get(patientId)!;
    }

    const promise = (async () => {
        const data = await getPatientSettings(patientId);

        if (!data) {
            fetchPromises.delete(patientId);
            return DEFAULT_COMPENSATION_THRESHOLDS;
        }

        const fetched: CompensationThresholds = {
            lowMax: data.compensationThresholdYellow,
            mediumMax: data.compensationThresholdRed,
        };

        store.set(patientThresholdsAtom, (prev) => ({...prev, [patientId]: fetched}));
        fetchPromises.delete(patientId);
        return fetched;
    })();

    fetchPromises.set(patientId, promise);
    return promise;
};

export interface UpdatePatientSettingsDto {
    userId: string;
    therapistId: string;
    affectedSideId: number;
    compensationThresholdYellow: number;
    yellowCompensationUsesGlobal: boolean;
    compensationThresholdRed: number;
    redCompensationUsesGlobal: boolean;
    showLogs?: boolean;
}

// updates patient settings on the backend and globally automatically updates the Jotai caching
export const updatePatientCompensationThresholds = async (patientId: string, dto: UpdatePatientSettingsDto): Promise<void> => {
    const token = localStorage.getItem("token");
    const baseUrl = config.apiUrl.replace(/\/+$/, "");
    const url = `${baseUrl}/${config.endpoints.setting.patient(patientId)}`;

    const response = await axios.post(url, dto, {
        headers: {Authorization: `Bearer ${token}`}
    });

    const data = response.data;
    
    if (data.yellowCompensationUsesGlobal || data.redCompensationUsesGlobal) {
        const globalSettings = await getGlobalSettings();
        if (globalSettings) {
            if (data.yellowCompensationUsesGlobal) {
                data.compensationThresholdYellow = globalSettings.compensationThresholdYellow;
            }
            if (data.redCompensationUsesGlobal) {
                data.compensationThresholdRed = globalSettings.compensationThresholdRed;
            }
        }
    }

    const fetched: CompensationThresholds = {
        lowMax: data.compensationThresholdYellow,
        mediumMax: data.compensationThresholdRed,
    };

    const store = getDefaultStore();
    store.set(patientThresholdsAtom, (prev) => ({...prev, [patientId]: fetched}));
};

let globalSettingsFetchPromise: Promise<{ compensationThresholdYellow: number; compensationThresholdRed: number } | null> | null = null;

export const getGlobalSettings = async (): Promise<{
    compensationThresholdYellow: number;
    compensationThresholdRed: number
} | null> => {
    if (globalSettingsFetchPromise) return globalSettingsFetchPromise;
    globalSettingsFetchPromise = (async () => {
        try {
            const token = localStorage.getItem("token");
            if (!token) return null;

            const baseUrl = config.apiUrl.replace(/\/+$/, "");
            const url = `${baseUrl}/${config.endpoints.setting.getGlobalSettings}`;
            const response = await axios.get(url, {headers: {Authorization: `Bearer ${token}`}});
            return {
                compensationThresholdYellow: response.data.globalCompensationThresholdYellow,
                compensationThresholdRed: response.data.globalCompensationThresholdRed
            };
        } catch (err) {
            console.warn("Could not load global settings.", err);
            return null;
        } finally {
            globalSettingsFetchPromise = null;
        }
    })();
    return globalSettingsFetchPromise;
};

export const updateGlobalSettings = async (dto: {
    compensationThresholdYellow: number;
    compensationThresholdRed: number
}) => {
    const token = localStorage.getItem("token");
    if (!token) throw new Error("Authentication required to update global settings");
    
    const baseUrl = config.apiUrl.replace(/\/+$/, "");
    const url = `${baseUrl}/${config.endpoints.setting.updateGlobalSettings}`;
    const payload = {
        globalCompensationThresholdYellow: dto.compensationThresholdYellow,
        globalCompensationThresholdRed: dto.compensationThresholdRed
    };
    const response = await axios.put(url, payload, {headers: {Authorization: `Bearer ${token}`}});
    return {
        compensationThresholdYellow: response.data.globalCompensationThresholdYellow,
        compensationThresholdRed: response.data.globalCompensationThresholdRed
    };
};
