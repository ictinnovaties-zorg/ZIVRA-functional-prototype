import { useCallback, useMemo, useRef, useState } from "react";
// @ts-expect-errror
import Webcam from "react-webcam";
import { useBodyTracking } from "@/hooks/pose/useBodyTracking";
import { useShoulderCompensationDetection } from "@/hooks/pose/useShoulderCompensationDetection";
import { useSessionRecording } from "@/hooks/recording/useSessionRecording";
import { SendCompensatoinEventsForSession } from "@/services/gamesession/SessionService";
import {
  saveRecording,
  deleteRecording,
} from "@/services/recording/recordingStore";
import { uploadRecording } from "@/services/recording/VideoUploadService";
import { AxiosError } from "axios";

export type TrackedSide = "left" | "right" | "both";

export function useCameraTrackingSession(onNavigateHome: () => void) {
  const webcamRef = useRef<Webcam>(null);
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const [mediaStream, setMediaStream] = useState<MediaStream | null>(null);
  const [isStopping, setIsStopping] = useState(true);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [trackedSide, setTrackedSide] = useState<TrackedSide>("both");

  const activeStream = useMemo(
    () => (isStopping ? null : mediaStream),
    [isStopping, mediaStream],
  );

  const { stopRecording, recordingStartedAt } = useSessionRecording(activeStream);

  const recordingStartedAtRef = useRef(recordingStartedAt);
  recordingStartedAtRef.current = recordingStartedAt;

  const navigateHomeRef = useRef(onNavigateHome);
  navigateHomeRef.current = onNavigateHome;

  const { landmarks } = useBodyTracking({ webcamRef });
  const shoulderState = useShoulderCompensationDetection(
    landmarks ?? undefined,
    {
      trackedSide: trackedSide,
      detectionEnabled: !isStopping,
    },
  );

  const stopCameraSession = useCallback(async () => {
    const videoElement = webcamRef.current?.video;
    const streamFromVideo = videoElement?.srcObject as MediaStream | null;

    streamFromVideo?.getTracks().forEach((track) => track.stop());

    if (videoElement) {
      videoElement.pause();
      videoElement.srcObject = null;
      videoElement.load();
    }
  }, []);

  const startCameraSession = useCallback((trackedSide: TrackedSide) => {
    setTrackedSide(trackedSide);
    setErrorMessage(null);
    setIsStopping(false);
  }, []);

  const handleStopSession = useCallback(async () => {
    if (isStopping) return;

    setIsStopping(true);
    setErrorMessage(null);

    try {
      const blob = await stopRecording();
      const startedAt = recordingStartedAtRef.current;

      if (blob && startedAt) {
        const sessionId = crypto.randomUUID();

        const shouldUploadVideos = import.meta.env.DEV
          ? import.meta.env.VITE_SHOULD_UPLOAD_VIDEO_RECORDINGS === "true"
          : true;

        if (shouldUploadVideos) {
          await saveRecording({ sessionId, blob, startedAt });

          uploadRecording(blob, startedAt)
            .then(() => deleteRecording(sessionId))
            .catch(console.error);
        }
      }

      await SendCompensatoinEventsForSession(shoulderState.compensationEvents);

      await stopCameraSession();
      alert("Session ended successfully.");
      navigateHomeRef.current();
    } catch (error: unknown) {
      setIsStopping(false);

      if (error instanceof AxiosError) {
        const status = error.response?.status;

        if (status === 400) {
          const title = error.response?.data?.title;

          if (title === "Session Not Completed") {
            setErrorMessage(
              "This session is not finished yet. Please complete the game session on your device first, then try again.",
            );
            return;
          }

          if (title === "Session already has compensation values") {
            setErrorMessage(
              "The latest session has already been completed. Please start a new session on your game device before starting the camera session again.",
            );
            return;
          }

          setErrorMessage(
            "We couldn't complete the session. Please try again.",
          );
          return;
        }

        if (status === 401) {
          setErrorMessage("Authentication failed. Please log in again.");
          return;
        }

        if (status === 404) {
          setErrorMessage("No active session found.");
          return;
        }
      }
      setErrorMessage("Something went wrong. Please try again.");
    }
  }, [isStopping, stopCameraSession, stopRecording]);

  const handleUserMedia = useCallback((stream: MediaStream) => {
    setMediaStream(stream);
  }, []);

  return {
    webcamRef,
    canvasRef,
    isStopping,
    startCameraSession,
    handleStopSession,
    handleUserMedia,
    shoulderState,
    landmarks,
    errorMessage,
  };
}
