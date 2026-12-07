export interface EventscountService {
  label: string;
  value: number;
}

interface Metric {
  name: string;
  type: number;
}

interface ExerciseMetric {
  metric?: Metric;
  value: string;
}

interface Exercise {
  metrics?: ExerciseMetric[];
}

/**
 * Extracts motion type data from the first exercise's metrics.
 */
export const extractMotionTypeData = (
  exercise: Exercise,
  compensationCount: number = 0,
): EventscountService[] => {
  const dynamicMotionItems: EventscountService[] = [];

  if (exercise && exercise.metrics) {
    exercise.metrics.forEach((metricObj: ExerciseMetric) => {
      const { metric, value } = metricObj;
      console.log(
        "Metric found:",
        metric?.name,
        "Type:",
        metric?.type,
        "Value:",
        value,
      );

      if (metric?.name === "Compensation") {
        dynamicMotionItems.push({
          label: metric.name,
          value: compensationCount,
        });
        return;
      }

      if (metric?.type === 0 && value) {
        const numericValue = Number(value);

        if (!isNaN(numericValue)) {
          dynamicMotionItems.push({
            label: metric.name,
            value: numericValue,
          });
        }

        return;
      }

      if (metric?.type === 4 && value) {
        try {
          const parsed = value.startsWith("[")
            ? JSON.parse(value)
            : value.split(",").map((v: string) => Number(v.trim()));

          console.log("Parsed value:", parsed);

          if (Array.isArray(parsed)) {
            dynamicMotionItems.push({
              label: metric.name,
              value: parsed.length,
            });
          }
        } catch (err) {
          console.warn("Parsing error:", err);
        }
      }
    });
  }

  return dynamicMotionItems;
};
