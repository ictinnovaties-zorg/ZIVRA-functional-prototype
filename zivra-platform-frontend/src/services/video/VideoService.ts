import { config } from "@/configs/AppConfig";

export async function fetchVideoUrl(sessionId: number): Promise<string | undefined> {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("Log in to continue.");

  const url = `${config.apiUrl}${config.endpoints.video.getVideoUrl(sessionId)}`;
  const response = await fetch(url, {
    headers: { Authorization: `Bearer ${token}` },
  });

  if (response.status === 404) return undefined;

  if (!response.ok) {
    return undefined;
  }

  const data = (await response.json()) as { url: string };
  return data.url;
}

