import {
  subtract,
  angleBetween,
  VERTICAL_AXIS,
} from "@/utils/math/vectorUtils";
// @ts-expect-errror
import { NormalizedLandmark } from "@mediapipe/pose";
import { isLandmarkVisible, midpoint } from "./landmarkUtils";

/**
 * Estimates how much the arm is lifted away from the body (shoulder abduction).
 *
 * It calculates the angle between the upper arm and the vertical direction,
 * then adjusts it by the torso tilt so body leaning doesn't affect the result.
 *
 * Returns null if required landmarks are not visible.
 *
 * @export
 * @param {NormalizedLandmark} shoulder -  Shoulder position (start of upper arm).
 * @param {NormalizedLandmark} elbow - Elbow position (end of upper arm).
 * @param {number} torsoTiltDegrees - Current body lean, used for correction.
 * @returns {(number | null)} - Arm lift angle in degrees, or null if input is invalid.
 */
export function getArmAbductionAngle(
  shoulder: NormalizedLandmark,
  elbow: NormalizedLandmark,
  torsoTiltDegrees: number,
): number | null {
  if (!isLandmarkVisible(shoulder) || !isLandmarkVisible(elbow)) {
    return null;
  }

  const upperArmVector = subtract(elbow, shoulder);

  const armAngleFromVertical = angleBetween(upperArmVector, VERTICAL_AXIS);

  return Math.max(0, armAngleFromVertical - torsoTiltDegrees);
}

/**
 * Estimates how much the upper body is leaning sideways.
 *
 * It compares the line between shoulders and hips to a straight vertical line.
 *
 * Returns 0 if hips are not visible (not enough data for a reliable estimate).
 *
 * @export
 * @param {NormalizedLandmark} leftShoulder - Left shoulder position.
 * @param {NormalizedLandmark} rightShoulder - Right shoulder position.
 * @param {NormalizedLandmark} leftHip - Left hip position.
 * @param {NormalizedLandmark} rightHip - Right hip position.
 * @param {boolean} hipsVisible - Whether hips are currently detected.
 * @returns {number} - Body tilt angle in degrees.
 */
export function getTorsoTiltAngle(
  leftShoulder: NormalizedLandmark,
  rightShoulder: NormalizedLandmark,
  leftHip: NormalizedLandmark,
  rightHip: NormalizedLandmark,
  hipsVisible: boolean,
): number {
  if (!hipsVisible) {
    return 0;
  }

  const shoulderCenter = midpoint(leftShoulder, rightShoulder);
  const hipCenter = midpoint(leftHip, rightHip);

  const torsoVector = subtract(hipCenter, shoulderCenter);

  return angleBetween(torsoVector, VERTICAL_AXIS);
}
