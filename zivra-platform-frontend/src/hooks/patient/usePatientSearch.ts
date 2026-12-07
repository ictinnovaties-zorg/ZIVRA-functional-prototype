import { useState, useEffect } from "react";
import axios from "axios";
import { config } from "@/configs/AppConfig";

import { Patient } from "@/services/patient/PatientService";
import { GameSession } from "@/services/gamesession/SessionService";
import { CompensationInterval } from "@/services/gamesession/CompensationService";

export type PatientSessionData = {
  sessions: GameSession[];
  compensationMap: Record<number, CompensationInterval[]>;
};

export interface UsePatientSearchReturn {
  patients: Patient[];
  sessionDataMap: Record<string, PatientSessionData>;
  loading: boolean;
  error: string | null;
}

interface BackendCompensationValue {
  id: number;
  startDateTime: string;
  endDateTime: string;
  compensationType: string;
  bodyPart: string;
  note?: string;
}

interface BackendExercise {
  id: number;
  startDateTime?: string;
  endDateTime?: string;
  compensationValues: BackendCompensationValue[];
}

interface BackendSession {
  id: number;
  sessionStart: string;
  duration?: string;
  game: unknown;
  exercises: BackendExercise[];
}

interface BackendPatient {
  id: string;
  firstName: string;
  lastName: string;
  isTreatmentPaused: boolean;
  email: string;
  sessions: BackendSession[];
}

export const usePatientSearch = (): UsePatientSearchReturn => {
  const [patients, setPatients] = useState<Patient[]>([]);
  const [sessionDataMap, setSessionDataMap] = useState<
    Record<string, PatientSessionData>
  >({});
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchPatientListData = async () => {
      try {
        const token = localStorage.getItem("token");

        // query param `?sessionLimit=7` for performance: loads only the 7 most recent sessions
        const response = await axios.get<BackendPatient[]>(
          `${config.apiUrl}api/TherapistSession/GetPatientListSummary?sessionLimit=7`,
          { headers: { Authorization: `Bearer ${token}` } },
        );

        const backendData = response.data;
        const newPatients: Patient[] = [];
        const newSessionDataMap: Record<string, PatientSessionData> = {};

        backendData.forEach((patientData) => {
          newPatients.push({
            id: patientData.id,
            firstName: patientData.firstName,
            lastName: patientData.lastName,
            email: patientData.email,
            isTreatmentPaused: patientData.isTreatmentPaused,
          } as Patient);

          const compensationMap: Record<number, CompensationInterval[]> = {};

          const sessions: GameSession[] = patientData.sessions.map(
            (session) => {
              const sessionIntervals: CompensationInterval[] = [];
              const sessionStartTimeMs = new Date(
                session.sessionStart,
              ).getTime();

              session.exercises.forEach((exercise: BackendExercise) => {
                const rawIntervals = exercise.compensationValues || [];

                if (rawIntervals.length > 0) {
                  const mappedIntervals = rawIntervals.map(
                    (interval: BackendCompensationValue) => {
                      return {
                        id: interval.id,
                        startDateTime: interval.startDateTime,
                        endDateTime: interval.endDateTime,
                        compensationType: interval.compensationType,
                        bodypart: interval.bodyPart,
                        note: interval.note,
                        startTimeInSeconds: interval.startDateTime
                          ? (new Date(interval.startDateTime).getTime() -
                              sessionStartTimeMs) /
                            1000
                          : 0,
                        endTimeInSeconds: interval.endDateTime
                          ? (new Date(interval.endDateTime).getTime() -
                              sessionStartTimeMs) /
                            1000
                          : 0,
                      } as CompensationInterval;
                    },
                  );

                  sessionIntervals.push(...mappedIntervals);
                }
              });

              const sessionIdNum = Number(session.id);
              compensationMap[sessionIdNum] = sessionIntervals;

              return {
                id: sessionIdNum,
                sessionStart: session.sessionStart,
                duration: session.duration,
                game: session.game,
                exercises: session.exercises.map((ex) => ({
                  id: ex.id,
                  startDateTime: ex.startDateTime,
                  endDateTime: ex.endDateTime,
                })),
              } as GameSession;
            },
          );

          newSessionDataMap[patientData.id] = { sessions, compensationMap };
        });

        setPatients(newPatients);
        setSessionDataMap(newSessionDataMap);
      } catch (err) {
        console.error(err);
        setError("Failed to load patient list data");
      } finally {
        setLoading(false);
      }
    };

    fetchPatientListData();
  }, []);

  return { patients, sessionDataMap, loading, error };
};
