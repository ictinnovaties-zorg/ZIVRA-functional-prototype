import { GameSession } from "@/services/gamesession/SessionService";
import { CompensationInterval } from "@/services/gamesession/CompensationService";
import PlayerCard from "@/components/ui/UserSessionCard";
import { formatDateTimeNL } from "@/services/gamesession/dateUtils";
import { calculateSessionDurationInSeconds } from "@/services/gamesession/sessionUtils";
import {
  mapSeverityToTrafficLight,
  TrafficLightState,
  getSessionCompensationSeverity,
  CompensationThresholds,
} from "@/utils/compensationUtils";

type Props = {
  sessions: GameSession[];
  compensationMap: Record<number, CompensationInterval[]>;
  thresholds?: CompensationThresholds;
  patient: {
    firstName: string;
    lastName: string;
  };
};

export default function PatientDetailRecentSessions({
  sessions,
  compensationMap,
  thresholds,
  patient,
}: Props) {
  const sortedSessions = [...sessions].sort(
    (a, b) =>
      new Date(b.sessionStart).getTime() - new Date(a.sessionStart).getTime(),
  );

  return (
    <div className="mt-6">
      <h2 className="text-xl font-bold mb-1">Recent activities of {patient.firstName} {patient.lastName}</h2>
      <h4 className="text-md font-semibold">Total sessions: {sessions.length}</h4>
      
      {/* <p>
        <strong>
          Recent activities of {patient.firstName} {patient.lastName}
        </strong>
        <br />
        Total sessions: {sessions.length}
      </p> */}

      {sortedSessions.map((session) => {
        const severity = getSessionCompensationSeverity(
          session,
          compensationMap,
          thresholds
        );

        const trafficLightStatus: TrafficLightState =
          mapSeverityToTrafficLight(severity);

        return (
          <PlayerCard
            key={session.id}
            id={session.id}
            name={`${session.patient.firstName} ${session.patient.lastName}`}
            time={calculateSessionDurationInSeconds(
              session.sessionStart,
              session.exercises || [],
            )}
            category={session.category}
            level={3}
            game={session.game.name}
            date={formatDateTimeNL(session.sessionStart)}
            feedback="Lorem ipsum dolor sit amet..."
            patientId={session.patient.id}
            status={trafficLightStatus}
          />
        );
      })}
    </div>
  );
}
