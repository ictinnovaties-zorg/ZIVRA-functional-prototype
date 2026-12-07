import { useParams } from "react-router-dom";
import {useMemo, useState} from "react";
import { useNavigate } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {faArrowLeft, faCog} from "@fortawesome/free-solid-svg-icons";
import Diagram from "@/components/ui/diagram";
import {
  CompensationSeverity,
  getSessionCompensationSeverity,
} from "@/utils/compensationUtils";
import PatientDetailDiagramLegend from "./PatientLegend";
import { usePatient } from "@/hooks/patient/usePatient";
import { usePatientSessions } from "@/hooks/patient/usePatientSessions";
import { useCompensationMap } from "@/hooks/patient/useCompensationMap";
import PatientDetailRecentSessions from "./PatientDetailRecentSessions";
import { Avatar } from "@/components/ui/Avatar";
import { Tooltip, TooltipContent, TooltipTrigger } from "@radix-ui/react-tooltip";
import PatientSettings from "@/pages/PatientDetails/PatientSettings";
import {usePatientCompensationThresholds} from "@/hooks/settings/usePatientCompensationThresholds.ts";

export default function PatientDetail() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();

  const { patient, loading, error } = usePatient(id);
  const gameSessions = usePatientSessions(id);
  const compensationMap = useCompensationMap(gameSessions);
  const thresholds = usePatientCompensationThresholds(id);
  const [showPatientSettings, setShowPatientSettings] = useState(false);


  const sessionCompensationMap = useMemo(() => {
    const sessionSeverityMap: Record<number, CompensationSeverity> = {};

    gameSessions.forEach((session) => {
      sessionSeverityMap[session.id] = getSessionCompensationSeverity(
        session,
        compensationMap,
        thresholds
      );
    });

    return sessionSeverityMap;
  }, [gameSessions, compensationMap, thresholds]);

  if (loading) {
    return (
      <div className="flex justify-center items-center h-64">
        Loading patient details...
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

  if (!patient) return null;

  const diagramSessions = gameSessions.map((s) => ({
    id: s.id,
    patientId: s.patient.id,
    sessionStart: s.sessionStart,
    exercises: s.exercises || [],
    game: {
      name: s.game.name,
    },
  }));

  return (
    <div className="p-6">

      <div className="bg-white rounded-lg shadow p-8 flex-1 min-h-[120px] mb-4">
        <div className="flex flex-row items-center">
          <button
          onClick={() => navigate(-1)}
          className="text-gray-600 hover:text-gray-800 mr-4"
        >
          <FontAwesomeIcon icon={faArrowLeft} className="w-5 h-5" />
        </button>
        <Avatar
          firstName={patient.firstName}
          lastName={patient.lastName}
          size="xl"
          className="mr-4"
        />
        <h1 className="text-2xl font-bold flex-1">
          {patient.firstName} {patient.lastName}
        </h1>
        {(
            <Tooltip>
              <TooltipTrigger asChild>
                <button
                    onClick={() => setShowPatientSettings(!showPatientSettings)}
                    className="p-2 hover:bg-gray-100 rounded-lg transition-colors"
                    aria-label="Patient settings"
                >
                  <FontAwesomeIcon
                      icon={faCog}
                      className="text-gray-600 text-lg"
                  />
                </button>
              </TooltipTrigger>
              <TooltipContent side="right">Patient settings</TooltipContent>
            </Tooltip>
        )}
        </div>


        { showPatientSettings && (
            <PatientSettings
                patientId={id}
                onClose={() => setShowPatientSettings(false)}
            />
        )}

      </div>

      <div className="flex flex-col md:flex-row gap-4">
        <div className="bg-white rounded-lg shadow p-6 sm:w-2/3">
          <div className="pr-2">
            <Diagram
              sessions={diagramSessions}
              compensationBySession={sessionCompensationMap}
            />
          </div>
        </div>

        <PatientDetailDiagramLegend />
      </div>

      <PatientDetailRecentSessions
        sessions={gameSessions}
        compensationMap={compensationMap}
        thresholds={thresholds}
        patient={patient}
      />
    </div>
  );
}
