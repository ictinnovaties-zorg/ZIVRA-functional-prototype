const ARM_ABDUCTION_GATE_DEGREES = 30;
const SHOULDER_ELEVATION_THRESHOLD = 0.03;

export function detectShoulderElevationCompensation(
  currentShoulderElevation: number,
  baselineShoulderElevation: number,
  armAbductionAngle: number | null,
): boolean {
  const armIsRaisedAboveThreshhold =
    armAbductionAngle !== null &&
    armAbductionAngle >= ARM_ABDUCTION_GATE_DEGREES;

  if (armIsRaisedAboveThreshhold) {
    return false;
  }

  const elevationIncrease =
    baselineShoulderElevation - currentShoulderElevation;

  return elevationIncrease > SHOULDER_ELEVATION_THRESHOLD;
}
