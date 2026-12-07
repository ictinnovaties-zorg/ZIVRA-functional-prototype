/**
 * Converts the @param timeInSeconds to a minute timestamp that can be shown in the UI (e.g. 1:30)
 *
 * @param {number} timeInSeconds
 * @returns {string}
 */
export const formatTimeInSecondsToMinutesString = (timeInSeconds: number) => {
  const minutes = Math.floor(timeInSeconds / 60);
  const seconds = Math.floor(timeInSeconds % 60);
  return `${minutes}:${seconds.toString().padStart(2, "0")}`;
};
