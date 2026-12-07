import { useEffect, useRef, useState } from "react";
// @ts-expect-errror
import { NormalizedLandmark } from "@mediapipe/pose";

import {
  getArmAbductionAngle,
  getTorsoTiltAngle,
} from "@/utils/pose/biometricsUtils";

import { average } from "@/utils/math/mathUtils";

import { detectShoulderElevationCompensation } from "@/utils/compensationDetectionUtils";
import { isLandmarkVisible } from "@/utils/pose/landmarkUtils";
import { horizontalDistance } from "@/utils/math/vectorUtils";

type BodyPart = "left shoulder" | "right shoulder";

type ShoulderCompensationEvent = {
  bodyPart: BodyPart;
  startDateTime: string;
  endDateTime: string;
  compensationType: "shoulder elevation";
};

type UseCompensationDetectionOptions = {
  trackedSide: "left" | "right" | "both";
  detectionEnabled: boolean;
};

const MIN_EVENT_DURATION_IN_SECONDS = 0.5;
const SMOOTHING_FRAMES = 8;
const VOTE_THRESHOLD = 0.4;
const CALIBRATION_FRAMES = 90;
const CALIBRATION_TIMEOUT_MS = 5000;

export function useShoulderCompensationDetection(
  landmarks?: NormalizedLandmark[],
  options?: UseCompensationDetectionOptions,
) {
  const trackedSide = options?.trackedSide ?? "both";
  const isDetectionEnabled = options?.detectionEnabled ?? true;

  const calibrationStartTimeRef = useRef<number | null>(null);
  const calibFramesRef = useRef<
    { leftShoulderElevation: number; rightShoulderElevation: number }[]
  >([]);
  const baselineRef = useRef<{
    leftShoulderElevationNormalized: number;
    rightShoulderElevationNormalized: number;
  } | null>(null);

  const isCalibratedRef = useRef(false);

  const leftCompensationBuffer = useRef<number[]>([]);
  const rightCompensationBuffer = useRef<number[]>([]);

  const previousLeftCompensationStateRef = useRef(false);
  const previousRightCompensationStateRef = useRef(false);

  const leftOngoing = useRef<ShoulderCompensationEvent | null>(null);
  const rightOngoing = useRef<ShoulderCompensationEvent | null>(null);

  const eventsRef = useRef<ShoulderCompensationEvent[]>([]);

  const [isCalibrated, setCalibrated] = useState(false);
  const [isLeftShoulderCompensating, setIsLeftShoulderCompensating] =
    useState(false);
  const [isRightShoulderCompensating, setIsRightShoulderCompensating] =
    useState(false);

  useEffect(() => {
    if (!landmarks || !isDetectionEnabled) return;

    const lm = landmarks;

    const leftShoulder = lm[12];
    const rightShoulder = lm[11];
    const leftElbow = lm[14];
    const rightElbow = lm[13];
    const leftHip = lm[24];
    const rightHip = lm[23];

    if (!isLandmarkVisible(leftShoulder) || !isLandmarkVisible(rightShoulder))
      return;

    const shoulderWidth = horizontalDistance(leftShoulder, rightShoulder);
    if (shoulderWidth < 0.01) return;

    const hipsVisible =
      isLandmarkVisible(leftHip) && isLandmarkVisible(rightHip);

    let referenceY: number;
    let referenceLength: number;

    if (hipsVisible) {
      referenceY = (leftHip.y + rightHip.y) / 2;
      referenceLength = Math.abs(
        (leftShoulder.y + rightShoulder.y) / 2 - referenceY,
      );
      if (referenceLength < 0.01) return;
    } else {
      referenceY = (leftShoulder.y + rightShoulder.y) / 2 + shoulderWidth;
      referenceLength = shoulderWidth;
    }

    const leftShoulderElevationNormalized =
      (leftShoulder.y - referenceY) / referenceLength;
    const rightShoulderElevationNormalized =
      (rightShoulder.y - referenceY) / referenceLength;

    const torsoTiltAngleInDegrees = getTorsoTiltAngle(
      leftShoulder,
      rightShoulder,
      leftHip,
      rightHip,
      hipsVisible,
    );

    if (!isCalibratedRef.current) {
      const now = performance.now();

      if (!calibrationStartTimeRef.current) {
        calibrationStartTimeRef.current = now;
        return;
      }

      if (now - calibrationStartTimeRef.current < CALIBRATION_TIMEOUT_MS)
        return;

      calibFramesRef.current.push({
        leftShoulderElevation: leftShoulderElevationNormalized,
        rightShoulderElevation: rightShoulderElevationNormalized,
      });

      if (calibFramesRef.current.length >= CALIBRATION_FRAMES) {
        const s = calibFramesRef.current;

        baselineRef.current = {
          leftShoulderElevationNormalized: average(
            s.map((f) => f.leftShoulderElevation),
          ),
          rightShoulderElevationNormalized: average(
            s.map((f) => f.rightShoulderElevation),
          ),
        };

        isCalibratedRef.current = true;
        setCalibrated(true);

        leftCompensationBuffer.current = [];
        rightCompensationBuffer.current = [];
      }

      return;
    }

    const baseline = baselineRef.current!;

    const leftArmAngle = getArmAbductionAngle(
      leftShoulder,
      leftElbow,
      torsoTiltAngleInDegrees,
    );
    const rightArmAngle = getArmAbductionAngle(
      rightShoulder,
      rightElbow,
      torsoTiltAngleInDegrees,
    );

    const leftShoulderCompensationDetected =
      trackedSide !== "right"
        ? detectShoulderElevationCompensation(
            leftShoulderElevationNormalized,
            baseline.leftShoulderElevationNormalized,
            leftArmAngle,
          )
        : false;

    const rightShoulderCompensationDetected =
      trackedSide !== "left"
        ? detectShoulderElevationCompensation(
            rightShoulderElevationNormalized,
            baseline.rightShoulderElevationNormalized,
            rightArmAngle,
          )
        : false;

    if (trackedSide !== "right") {
      leftCompensationBuffer.current.push(
        leftShoulderCompensationDetected ? 1 : 0,
      );
      if (leftCompensationBuffer.current.length > SMOOTHING_FRAMES)
        leftCompensationBuffer.current.shift();
    }

    if (trackedSide !== "left") {
      rightCompensationBuffer.current.push(
        rightShoulderCompensationDetected ? 1 : 0,
      );
      if (rightCompensationBuffer.current.length > SMOOTHING_FRAMES)
        rightCompensationBuffer.current.shift();
    }

    const leftCompensationStable =
      trackedSide !== "right"
        ? average(leftCompensationBuffer.current) > VOTE_THRESHOLD
        : false;
    const rightCompensationStable =
      trackedSide !== "left"
        ? average(rightCompensationBuffer.current) > VOTE_THRESHOLD
        : false;

    if (leftCompensationStable !== previousLeftCompensationStateRef.current) {
      previousLeftCompensationStateRef.current = leftCompensationStable;
      setIsLeftShoulderCompensating(leftCompensationStable);
    }

    if (rightCompensationStable !== previousRightCompensationStateRef.current) {
      previousRightCompensationStateRef.current = rightCompensationStable;
      setIsRightShoulderCompensating(rightCompensationStable);
    }

    function updateEvent(
      stable: boolean,
      ongoing: React.MutableRefObject<ShoulderCompensationEvent | null>,
      side: BodyPart,
    ) {
      const now = new Date().toISOString();

      if (stable) {
        if (!ongoing.current) {
          ongoing.current = {
            bodyPart: side,
            startDateTime: now,
            endDateTime: now,
            compensationType: "shoulder elevation",
          };
        } else {
          ongoing.current.endDateTime = now;
        }
      } else if (ongoing.current) {
        const compensationDuration =
          (Date.parse(ongoing.current.endDateTime) -
            Date.parse(ongoing.current.startDateTime)) /
          1000;

        if (compensationDuration >= MIN_EVENT_DURATION_IN_SECONDS) {
          eventsRef.current.push({ ...ongoing.current });
        }

        ongoing.current = null;
      }
    }

    updateEvent(leftCompensationStable, leftOngoing, "left shoulder");
    updateEvent(rightCompensationStable, rightOngoing, "right shoulder");
  }, [landmarks, isDetectionEnabled, trackedSide]);

  useEffect(() => {
    if (!isDetectionEnabled) {
      calibrationStartTimeRef.current = null;
      calibFramesRef.current = [];
      baselineRef.current = null;
      isCalibratedRef.current = false;

      leftCompensationBuffer.current = [];
      rightCompensationBuffer.current = [];

      previousLeftCompensationStateRef.current = false;
      previousRightCompensationStateRef.current = false;

      leftOngoing.current = null;
      rightOngoing.current = null;

      eventsRef.current = [];

      setCalibrated(false);
      setIsLeftShoulderCompensating(false);
      setIsRightShoulderCompensating(false);
    }
  }, [isDetectionEnabled]);

  return {
    isCalibrated,
    isLeftShoulderCompensating,
    isRightShoulderCompensating,
    compensationEvents: eventsRef.current,
  };
}
