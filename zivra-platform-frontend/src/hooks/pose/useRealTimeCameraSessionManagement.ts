import { useEffect } from "react";
import { config } from "@/configs/AppConfig";
import * as signalR from "@microsoft/signalr";
import { TrackedSide } from "@/features/camera-tracking/useCameraTrackingSession";

const LOG_PREFIX = "[CAMERA-SESSION-CONNECTION]";

export type SessionStartedEvent = {
  affectedSide: TrackedSide;
};

export type SessionStoppedEvent = object;

type UseRealTimeCameraSessionOptions = {
  onStarted: (event: SessionStartedEvent) => void;
  onStopped: (event: SessionStoppedEvent) => void;
  onReconnected?: () => void;
};

export function useRealTimeCameraSessionManagement({
  onStarted,
  onStopped,
  onReconnected,
}: UseRealTimeCameraSessionOptions) {
  useEffect(() => {
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${config.apiUrl}RealTime/v1/SessionEvents`, {
        accessTokenFactory: () => {
          return localStorage.getItem("token") || "";
        },
      })
      .withAutomaticReconnect()
      .build();

    connection.on("SessionStarted", onStarted);
    connection.on("SessionStopped", onStopped);

    connection.onreconnected(() => {
      onReconnected?.();
    });

    connection.onreconnecting(() => {
      console.warn(`${LOG_PREFIX}: reconnecting...`);
    });

    connection.onclose(() => {
      console.error(`${LOG_PREFIX}: connection closed`);
    });

    async function start() {
      try {
        await connection.start();
        console.log(`${LOG_PREFIX}: Connected`);
      } catch (err) {
        console.error(err);
        setTimeout(start, 5000);
      }
    }

    start();

    return () => {
      connection.stop();
    };
  }, [onStarted, onStopped, onReconnected]);
}
