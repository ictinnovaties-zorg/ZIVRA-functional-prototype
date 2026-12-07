// @ts-expect-errror
import { NormalizedLandmark } from "@mediapipe/pose";

export function isLandmarkVisible(
  landmark?: NormalizedLandmark,
  confidence = 0.5,
) {
  return (landmark?.visibility ?? 0) >= confidence;
}

export function midpoint(a: NormalizedLandmark, b: NormalizedLandmark) {
  return {
    x: (a.x + b.x) / 2,
    y: (a.y + b.y) / 2,
  };
}
