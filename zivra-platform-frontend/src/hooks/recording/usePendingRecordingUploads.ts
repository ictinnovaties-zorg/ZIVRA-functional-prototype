import { useEffect } from "react";
import {
  getPendingRecordings,
  deleteRecording,
} from "@/services/recording/recordingStore";
import { uploadRecording } from "@/services/recording/VideoUploadService";

const MAX_AGE_MS = 7 * 24 * 60 * 60 * 1000;

export function usePendingRecordingUploads() {
  useEffect(() => {
    const shouldUploadVideos = import.meta.env.DEV
      ? import.meta.env.VITE_SHOULD_UPLOAD_VIDEO_RECORDINGS === "true"
      : true;
    if (!shouldUploadVideos) return;
    getPendingRecordings()
      .then((recordings) => {
        const now = Date.now();

        for (const recording of recordings) {
          const age = now - new Date(recording.startedAt).getTime();

          if (age > MAX_AGE_MS) {
            deleteRecording(recording.sessionId).catch(console.error);
            continue;
          }

          uploadRecording(recording.blob, recording.startedAt)
            .then(() => deleteRecording(recording.sessionId))
            .catch(console.error);
        }
      })
      .catch(console.error);
  }, []);
}
