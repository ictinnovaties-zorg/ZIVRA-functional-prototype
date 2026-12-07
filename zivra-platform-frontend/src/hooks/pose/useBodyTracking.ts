import { useEffect, useRef, useState } from "react";
import { Pose, Results, NormalizedLandmark } from "@mediapipe/pose";
// @ts-expect-errror
import { Camera } from "@mediapipe/camera_utils";
// @ts-expect-errror
import Webcam from "react-webcam";

type UseBodyTrackingOptions = {
  webcamRef: React.RefObject<Webcam | null>;
};

const isMobile = /iPhone|iPad|iPod|Android/i.test(navigator.userAgent);

const TARGET_FPS = isMobile ? 15 : 30;
const FRAME_INTERVAL = 1000 / TARGET_FPS;

export function useBodyTracking({ webcamRef }: UseBodyTrackingOptions) {
  const poseRef = useRef<Pose | null>(null);
  const cameraRef = useRef<Camera | null>(null);

  const lastInferenceTime = useRef(0);
  const inferenceRunning = useRef(false);

  const [landmarks, setLandmarks] = useState<NormalizedLandmark[] | null>(null);

  useEffect(() => {
    const pose = new Pose({
      locateFile: (file: string) =>
        `https://cdn.jsdelivr.net/npm/@mediapipe/pose/${file}`,
    });

    pose.setOptions({
      selfieMode: true,
      modelComplexity: isMobile ? 0 : 1,
      smoothLandmarks: true,
      minDetectionConfidence: 0.5,
      minTrackingConfidence: 0.5,
    });

    pose.onResults((results: Results) => {
      inferenceRunning.current = false;

      if (!results.poseLandmarks) return;

      setLandmarks(results.poseLandmarks);
    });

    poseRef.current = pose;

    if (!webcamRef.current?.video) return;

    const camera = new Camera(webcamRef.current.video, {
      facingMode: "user",
      width: isMobile ? 320 : 640,
      height: isMobile ? 240 : 480,

      onFrame: async () => {
        const video = webcamRef.current?.video;
        const poseInstance = poseRef.current;

        if (!video || !poseInstance) return;
        if (document.hidden) return;

        const now = performance.now();

        if (now - lastInferenceTime.current < FRAME_INTERVAL) return;
        if (inferenceRunning.current) return;

        lastInferenceTime.current = now;
        inferenceRunning.current = true;

        await poseInstance.send({ image: video });
      },
    });

    camera.start();
    cameraRef.current = camera;

    return () => {
      camera.stop();
      pose.close();
    };
  }, []);

  return { landmarks };
}
