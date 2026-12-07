import { useCallback, useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import { HelpCircle, ArrowLeft } from "lucide-react";
import { getUserRole, getUserId } from "@/services/auth/UserService";
import NotFound from "./NotFound";
import { CameraTrackingDebugPanel } from "@/features/camera-tracking/CameraTrackingDebugPanel";
import { CameraTrackingViewport } from "@/features/camera-tracking/CameraTrackingViewport";
// import { StopCameraSessionButton } from "@/features/camera-tracking/StopCameraSessionButton";
import {
  TrackedSide,
  useCameraTrackingSession,
} from "@/features/camera-tracking/useCameraTrackingSession";
import {
  SessionStartedEvent,
  useRealTimeCameraSessionManagement,
} from "@/hooks/pose/useRealTimeCameraSessionManagement";
import { fetchActiveSessionState } from "@/services/gamesession/SessionService";
import { getPatientSettingsWithoutGlobal } from "@/services/settings/PatientSettingsService";
import { TutorialModal } from "@/components/camera-tracking/TutorialModal";
import { Button } from "@/components/ui/button";
import { useLocalStorage } from "@/hooks/useLocalStorage";

function CameraTrackingPatientView() {
  const navigate = useNavigate();

  const trackedSideRef = useRef<TrackedSide>("both");
  const [showLogs, setShowLogs] = useState<boolean>(false);

  useEffect(() => {
    const fetchSettings = async () => {
      const userId = getUserId();
      if (userId) {
        const settings = await getPatientSettingsWithoutGlobal(userId);
        if (settings) {
          setShowLogs(settings.showLogs);
        }
      }
    };
    fetchSettings();
  }, []);

  const userId = getUserId();
  const storageKey = userId ? `camera_tutorial_seen_${userId}` : "camera_tutorial_seen";
  const [hasSeen, setHasSeen] = useLocalStorage<boolean>(storageKey, false);
  const [tutorialOpen, setTutorialOpen] = useState(!hasSeen);

  function handleTutorialClose() {
    setHasSeen(true);
    setTutorialOpen(false);
  }

  const goHome = useCallback(() => {
    navigate("/", { replace: true });
  }, [navigate]);

  const {
    webcamRef,
    canvasRef,
    isStopping,
    handleStopSession,
    startCameraSession,
    handleUserMedia,
    shoulderState,
    landmarks,
    errorMessage,
  } = useCameraTrackingSession(goHome);

  const [isSessionRunning, setIsSessionRunning] = useState(false);

  const handleStarted = useCallback(
    (event: SessionStartedEvent) => {
      trackedSideRef.current = event.affectedSide;
      setIsSessionRunning(true);
      startCameraSession(event.affectedSide);
    },
    [startCameraSession],
  );

  const handleStopped = useCallback(async () => {
    setIsSessionRunning(false);
    await handleStopSession();
  }, [handleStopSession]);

  const reconcileSessionState = useCallback(async () => {
    console.warn("reconnecting, syncing authoritative session state...");

    try {
      const sessionState = await fetchActiveSessionState();

      console.log("Recovered session state:", sessionState);

      if (sessionState === "ONGOING") {
        startCameraSession(trackedSideRef.current);
      }

      if (sessionState === "COMPLETED") {
        await handleStopSession();
      }
    } catch (err) {
      console.error("Failed to sync session state", err);
    }
  }, [handleStopSession, startCameraSession]);

  useRealTimeCameraSessionManagement({
    onStarted: handleStarted,
    onStopped: handleStopped,
    onReconnected: reconcileSessionState,
  });

  useEffect(() => {
    if (errorMessage) {
      alert(errorMessage);
    }
  }, [errorMessage]);

  return (
    <>
      <CameraTrackingViewport
        webcamRef={webcamRef}
        canvasRef={canvasRef}
        landmarks={landmarks}
        onUserMedia={handleUserMedia}
        isCalibrated={shoulderState.isCalibrated}
        isStopping={isStopping}
      />
      {showLogs && (
        <CameraTrackingDebugPanel
          landmarks={landmarks}
          shoulderState={shoulderState}
        />
      )}
      {/* Back button */}
      <Button
        onClick={() => navigate(-1)}
        disabled={isSessionRunning}
        size="icon"
        className="fixed top-4 left-4 z-[65] bg-[#4F46E5] hover:bg-[#4338CA] disabled:bg-[#6366F1] disabled:cursor-not-allowed text-white rounded-full shadow-lg size-10"
        aria-label="Go back"
      >
        <ArrowLeft className="size-5" />
      </Button>

      {/* Icon-only on mobile, full button on desktop */}
      <Button
        onClick={() => setTutorialOpen(true)}
        size="icon"
        className="fixed top-4 right-4 z-[65] sm:hidden bg-[#4F46E5] hover:bg-[#4338CA] text-white rounded-full shadow-lg size-10"
        aria-label="Follow Tutorial"
      >
        <HelpCircle className="size-5" />
      </Button>
      <Button
        onClick={() => setTutorialOpen(true)}
        className="fixed top-4 right-4 z-[65] hidden sm:flex bg-[#4F46E5] hover:bg-[#4338CA] text-white rounded-full px-4 shadow-lg"
      >
        <HelpCircle className="size-4" />
        Follow Tutorial
      </Button>
      {/*<StopCameraSessionButton*/}
      {/*  onClick={handleStopSession}*/}
      {/*  disabled={isStopping}*/}
      {/*/>*/}
      <TutorialModal open={tutorialOpen} onClose={handleTutorialClose} />
    </>
  );
}

export default function CameraTracking() {
  const userRole = getUserRole();

  if (userRole !== "Patient") {
    return <NotFound />;
  }

  return <CameraTrackingPatientView />;
}