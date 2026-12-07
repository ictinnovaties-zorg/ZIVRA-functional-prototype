// @ts-expect-errror
import type { NormalizedLandmark } from "@mediapipe/pose";

type ShoulderState = ReturnType<
  typeof import("@/hooks/pose/useShoulderCompensationDetection").useShoulderCompensationDetection
>;

type CameraTrackingDebugPanelProps = {
  landmarks: NormalizedLandmark[] | null;
  shoulderState: ShoulderState;
};

export function CameraTrackingDebugPanel({
  landmarks,
  shoulderState,
}: CameraTrackingDebugPanelProps) {
  const {
    isCalibrated,
    compensationEvents,
    isLeftShoulderCompensating,
    isRightShoulderCompensating,
  } = shoulderState;

  return (
    <div
      className="pointer-events-auto fixed bottom-[calc(11rem+env(safe-area-inset-bottom))] left-4 z-[55] max-h-[min(38vh,14rem)] w-[min(18rem,calc(100vw-2rem))] overflow-auto rounded-xl border border-white/20 bg-black/55 px-4 py-3 text-left text-xs text-white shadow-lg backdrop-blur-sm md:bottom-40 md:left-auto md:right-6 md:max-h-[min(42vh,16rem)] md:w-72"
      data-testid="camera-tracking-debug-panel"
    >
      <p className="font-mono text-white/90">
        landmarks: {landmarks ? `${landmarks.length} pts` : "—"}
      </p>
      <p className="font-mono text-white/90">
        events: {compensationEvents.length}
      </p>
      <p className="font-mono text-white/90">
        left compensating: {isLeftShoulderCompensating ? "yes" : "no"}
      </p>
      <p className="font-mono text-white/90">
        right compensating: {isRightShoulderCompensating ? "yes" : "no"}
      </p>
      <p className="font-mono text-white/90">
        calibration: {isCalibrated ? "calibrated" : "not calibrated"}
      </p>
      <button
        type="button"
        data-testid="camera-tracking-log-events"
        className="mt-2 rounded-lg bg-white/15 px-3 py-1.5 text-xs hover:bg-white/25"
        onClick={() => console.log("compensationEvents", compensationEvents)}
      >
        Log events to console
      </button>
    </div>
  );
}
