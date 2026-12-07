export type Vector2 = { x: number; y: number };

export const VERTICAL_AXIS: Vector2 = { x: 0, y: 1 };

/**
 * subtracts vector a from vector b and returns the resulting vector.
 *
 * @export
 * @param {Vector2} a
 * @param {Vector2} b
 * @returns {Vector2}
 */
export function subtract(a: Vector2, b: Vector2): Vector2 {
  return { x: a.x - b.x, y: a.y - b.y };
}

/**
 * Calculates the magnitude/length of the given vector.
 *
 * @export
 * @param {Vector2} v
 * @returns {number}
 */
export function magnitude(v: Vector2): number {
  return Math.sqrt(v.x * v.x + v.y * v.y);
}

/**
 * Returns the normalized (unit-length) version of a vector.
 *
 * A normalized vector has magnitude `1` while preserving
 * the original direction. If the vector has zero length,
 * `{ x: 0, y: 0 }` is returned.
 *
 * @export
 * @param {Vector2} v
 * @returns {Vector2}
 */
export function normalize(v: Vector2): Vector2 {
  const mag = magnitude(v);
  if (mag === 0) return { x: 0, y: 0 };
  return { x: v.x / mag, y: v.y / mag };
}

/**
 * Calculates the dot product of two vectors.
 *
 * Useful for determining directional similarity,
 * projections, and angle calculations.
 *
 * @export
 * @param {Vector2} a - the first vector
 * @param {Vector2} b - the second vector
 * @returns {number} - the scalar dot product of the two vectors
 */
export function dot(a: Vector2, b: Vector2): number {
  return a.x * b.x + a.y * b.y;
}

/**
 * Calculates the distance bteween two vectors.
 *
 * @export
 * @param {Vector2} a
 * @param {Vector2} b
 * @returns {number}
 */
export function distance(a: Vector2, b: Vector2): number {
  return magnitude(subtract(a, b));
}

/**
 * Calculates the absolute horizontal distance between two points.
 *
 * Uses only the x-axis difference.
 *
 * @export
 * @param {Vector2} a - the first vector
 * @param {Vector2} b - the second vector
 * @returns {number} - the absolute horizontal distance between the two vectors
 */
export function horizontalDistance(a: Vector2, b: Vector2): number {
  return Math.abs(a.x - b.x);
}

/**
 * Calculates the absolute vertical distance between two points.
 *
 * Uses only the y-axis difference.
 *
 * @export
 * @param {Vector2} a - the first vector
 * @param {Vector2} b - the second vector
 * @returns {number} - the absolute vertical distance between the two vectors
 */
export function verticalDistance(a: Vector2, b: Vector2): number {
  return Math.abs(a.y - b.y);
}

/**
 * Calculates the smallest angle between two vectors in degrees.
 *
 * The result is in the range `0` to `180`.
 *
 * If either vector has zero length, the result defaults to `90`
 * based on zero-vector normalization behavior.
 *
 * @export
 * @param {Vector2} a - the first vector
 * @param {Vector2} b - the second vector
 * @returns {number} - the smallest angle between the two vectors in degrees
 */
export function angleBetween(a: Vector2, b: Vector2): number {
  const na = normalize(a);
  const nb = normalize(b);
  const cos = Math.max(-1, Math.min(1, dot(na, nb)));
  return (Math.acos(cos) * 180) / Math.PI;
}
