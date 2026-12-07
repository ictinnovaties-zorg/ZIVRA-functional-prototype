import { NormalizedLandmark } from "@mediapipe/pose";
import type { RefObject } from "react";
import { useEffect, useRef, useState } from "react";
import Webcam from "react-webcam";
import { toast } from "@/hooks/use-toast";

type CameraTrackingViewportProps = {
  webcamRef: RefObject<Webcam | null>;
  canvasRef: RefObject<HTMLCanvasElement | null>;
  landmarks?: NormalizedLandmark[] | null;
  onUserMedia: (stream: MediaStream) => void;
  isCalibrated: boolean;
  isStopping: boolean;
};

export function CameraTrackingViewport({
  webcamRef,
  canvasRef,
  onUserMedia,
  isCalibrated,
  isStopping,
}: CameraTrackingViewportProps) {
  const prevCalibrated = useRef<boolean | null>(null);
  const prevIsStopping = useRef<boolean | null>(null);

  const startAudioRef = useRef<HTMLAudioElement | null>(null);
  const doneAudioRef = useRef<HTMLAudioElement | null>(null);

  const [isAudioUnlocked, setIsAudioUnlocked] = useState(false);

  useEffect(() => {
    startAudioRef.current = new Audio("/sounds/calibration-start.mp3");
    startAudioRef.current.volume = 0.5;

    doneAudioRef.current = new Audio("/sounds/calibration-done.mp3");
    doneAudioRef.current.volume = 0.6;
  }, []);

  const unlockAudio = () => {
    if (isAudioUnlocked) return;

    if (startAudioRef.current && doneAudioRef.current) {
      startAudioRef.current
        .play()
        .then(() => {
          startAudioRef.current!.pause();
          startAudioRef.current!.currentTime = 0;
        })
        .catch(() => {});

      doneAudioRef.current
        .play()
        .then(() => {
          doneAudioRef.current!.pause();
          doneAudioRef.current!.currentTime = 0;
        })
        .catch((e) => console.log("Audio play blocked:", e));

      setIsAudioUnlocked(true);
    }
  };

  useEffect(() => {
    if (prevIsStopping.current === null) {
      prevIsStopping.current = isStopping;
      return;
    }

    const wasStopping = prevIsStopping.current;

    // true -> false
    if (wasStopping === true && isStopping === false) {
      if (startAudioRef.current) {
        startAudioRef.current
          .play()
          .catch((err) => console.log("Audio play blocked:", err));
      }

      toast({
        title: "Calibration in progress",
        description: "Please hold still while the camera recalibrates.",
      });
    }

    prevIsStopping.current = isStopping;
  }, [isStopping]);

  useEffect(() => {
    if (prevCalibrated.current === null) {
      prevCalibrated.current = isCalibrated;
      return;
    }

    const wasCalibrated = prevCalibrated.current;

    if (wasCalibrated === false && isCalibrated === true) {
      if (doneAudioRef.current) {
        doneAudioRef.current
          .play()
          .catch((err) => console.log("Audio play blocked:", err));
      }

      toast({
        title: "Calibration complete",
        description: "Camera is calibrated and ready.",
      });
    }

    prevCalibrated.current = isCalibrated;
  }, [isCalibrated]);

  return (
    <div
      className={`fixed inset-0 z-[49] flex transition-all duration-700 border-10 ${
        isStopping
          ? "border-gray-400 bg-gray-400"
          : isCalibrated
            ? "border-green-400 bg-green-400"
            : "border-red-400 bg-red-400"
      } border-t-25 border-b-25`}
      data-testid="camera-tracking-viewport"
      onClick={unlockAudio}
      onTouchStart={unlockAudio}
    >
      {/* INNER CONTAINER (this is INSIDE the border area) */}
      <div className="relative w-full h-full rounded-2xl overflow-hidden">
        {/* TOP HUD - now correctly inside border */}
        <div className="absolute top-0 left-0 w-full h-[56px] flex items-center justify-center z-50">
          <div
            className={`px-6 py-2 text-sm font-bold uppercase tracking-wider rounded-full backdrop-blur-md shadow-lg ${
              isStopping
                ? "bg-gray-500/30 text-white border border-gray-400"
                : isCalibrated
                  ? "bg-green-500/30 text-white border border-green-400"
                  : "bg-red-500/30 text-white border border-red-400"
            }`}
          >
            {isStopping
              ? "Waiting"
              : isCalibrated
                ? "Calibrated"
                : "Not Calibrated"}
          </div>
        </div>

        {/* Webcam */}
        <Webcam
          ref={webcamRef}
          onUserMedia={onUserMedia}
          className="absolute inset-0 h-full w-full object-cover"
          style={{ transform: "scaleX(-1)" }}
          videoConstraints={{ facingMode: "user" }}
        />

        {/* Canvas overlay */}
        <canvas
          ref={canvasRef}
          className="pointer-events-none absolute inset-0 h-full w-full object-cover"
          style={{ transform: "scaleX(-1)" }}
        />
      </div>
    </div>
  );
}
