import axios from "axios";
import { config } from "@/configs/AppConfig";

export async function uploadRecording(
  blob: Blob,
  startTimestamp: string,
): Promise<{ url: string }> {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("No access");

  const url = `${config.apiUrl}${config.endpoints.video.upload}?timestamp=${encodeURIComponent(startTimestamp)}`;

  const response = await axios.post(url, blob, {
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": blob.type || "video/webm",
    },
  });

  return response.data;
}
