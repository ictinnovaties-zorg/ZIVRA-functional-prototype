import { CompensationInterval, fetchSessionCompensationValues } from "@/services/gamesession/CompensationService";
import { GameSession } from "@/services/gamesession/SessionService";
import { useEffect, useState } from "react";

export function useCompensationMap(sessions: GameSession[]) {
  const [map, setMap] = useState<Record<number, CompensationInterval[]>>({});

  useEffect(() => {
    if (!sessions.length) return;

    const fetchAll = async () => {
      const result: Record<number, CompensationInterval[]> = {};

      await Promise.all(
          sessions.map(async (session) => {
            result[session.id] = await fetchSessionCompensationValues(session.id, session.sessionStart);
          }),
      );

      setMap(result);
    };

    fetchAll();
  }, [sessions]);

  return map;
}