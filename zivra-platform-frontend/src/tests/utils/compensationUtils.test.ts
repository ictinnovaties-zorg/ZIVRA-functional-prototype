import { expect, test } from "vitest";
import {
  calculateCompensationDuration,
  isTimeInCompensation,
  mergeCompensationSegments,
} from "@/utils/compensationUtils";
import { CompensationInterval } from "@/services/gamesession/CompensationService";

const createSegment = (
    start: number,
    end: number,
    id: number = 1
): CompensationInterval => ({
  id,
  bodypart: "left shoulder",
  compensationType: "shoulder elevation",
  note: "",
  startTimeInSeconds: start,
  endTimeInSeconds: end,
});

test("isTimeInCompensation - returns true when current time is at first second of segment.", () => {
  const segments: CompensationInterval[] = [createSegment(10, 12)];

  const result = isTimeInCompensation(10, segments);
  expect(result).toBe(true);
});

test("isTimeInCompensation - returns true when current time is at last second of segment.", () => {
  const segments: CompensationInterval[] = [createSegment(10, 12)];

  const result = isTimeInCompensation(12, segments);

  expect(result).toBe(true);
});

test("isTimeInCompensation - returns false when current time is 1 second over the end time of the segment.", () => {
  const segments: CompensationInterval[] = [createSegment(10, 12)];

  const result = isTimeInCompensation(13, segments);

  expect(result).toBe(false);
});

test("isTimeInCompensation - returns false when current time is 1 second under the start time of the segment.", () => {
  const segments: CompensationInterval[] = [createSegment(10, 12)];

  const result = isTimeInCompensation(9, segments);

  expect(result).toBe(false);
});

test("calculateCompensationDuration - returns the expected time in seconds.", () => {
  const segments: CompensationInterval[] = [createSegment(10, 12)];

  const result = calculateCompensationDuration(segments);
  const expected = 2;

  expect(result).toBe(expected);
});

test("calculateCompensationDuration - returns 0 when end time is less then start time.", () => {
  const segments: CompensationInterval[] = [createSegment(10, 9)];

  const result = calculateCompensationDuration(segments);
  const expected = 0;

  expect(result).toBe(expected);
});

test("calculateCompensationDuration - sums duration for multiple intervals.", () => {
  const segments: CompensationInterval[] = [
    createSegment(10, 15, 1),
    createSegment(50, 53, 2),
  ];

  const result = calculateCompensationDuration(segments);
  const expected = 8; // (15-10) + (53-50) = 5 + 3 = 8

  expect(result).toBe(expected);
});

test("mergeCompensationSegments - returns a single segment when time is within the threshold.", () => {
  const segments: CompensationInterval[] = [
    createSegment(10, 15, 1),
    createSegment(17, 20, 2), // gap is 2 seconds (17 - 15)
  ];

  const threshold = 2;
  const result = mergeCompensationSegments(segments, threshold);
  const expected = 1;

  expect(result.length).toBe(expected);
});

test("mergeCompensationSegments - does not merge segments outside of the threshold", () => {
  const segments: CompensationInterval[] = [
    createSegment(10, 15, 1),
    createSegment(18, 20, 2), // gap is 3 seconds (18 - 15)
  ];

  const threshold = 2;
  const result = mergeCompensationSegments(segments, threshold);
  const expected = 2;

  expect(result.length).toBe(expected);
});