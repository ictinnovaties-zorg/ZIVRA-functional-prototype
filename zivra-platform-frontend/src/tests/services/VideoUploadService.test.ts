import { describe, test, expect, vi, beforeEach } from "vitest";
import { uploadRecording } from "@/services/recording/VideoUploadService";
import axios from "axios";

vi.mock("axios", () => ({
  default: { post: vi.fn() },
}));
const mockedPost = vi.mocked(axios.post);

const fakeStorage = new Map<string, string>();
vi.stubGlobal("localStorage", {
  getItem: (key: string) => fakeStorage.get(key) ?? null,
  setItem: (key: string, value: string) => fakeStorage.set(key, value),
  removeItem: (key: string) => fakeStorage.delete(key),
  clear: () => fakeStorage.clear(),
});

beforeEach(() => {
  vi.restoreAllMocks();
  fakeStorage.clear();
});

describe("uploadRecording", () => {
  test("throws when no token is present in localStorage", async () => {
    const blob = new Blob(["video"], { type: "video/webm" });

    await expect(uploadRecording(blob, "2026-05-19T10:00:00.000Z")).rejects.toThrow(
      "No access",
    );
  });

  test("sends POST with correct URL containing encoded timestamp", async () => {
    localStorage.setItem("token", "test-jwt-token");
    mockedPost.mockResolvedValue({ data: { url: "https://azure.blob/video.webm" } });

    const blob = new Blob(["video"], { type: "video/webm" });
    const timestamp = "2026-05-19T10:00:00.000Z";

    await uploadRecording(blob, timestamp);

    const calledUrl = mockedPost.mock.calls[0][0] as string;
    expect(calledUrl).toContain("VideoUpload/upload");
    expect(calledUrl).toContain(
      `timestamp=${encodeURIComponent(timestamp)}`,
    );
  });

  test("sends blob directly as request body (not FormData)", async () => {
    localStorage.setItem("token", "test-jwt-token");
    mockedPost.mockResolvedValue({ data: { url: "https://azure.blob/video.webm" } });

    const blob = new Blob(["video"], { type: "video/webm" });

    await uploadRecording(blob, "2026-05-19T10:00:00.000Z");

    const requestBody = mockedPost.mock.calls[0][1];
    expect(requestBody).toBe(blob);
  });

  test("sets Authorization header with Bearer token", async () => {
    localStorage.setItem("token", "my-secret-token");
    mockedPost.mockResolvedValue({ data: { url: "https://azure.blob/video.webm" } });

    const blob = new Blob(["video"], { type: "video/webm" });

    await uploadRecording(blob, "2026-05-19T10:00:00.000Z");

    const requestConfig = mockedPost.mock.calls[0][2] as Record<string, unknown>;
    const headers = requestConfig.headers as Record<string, string>;
    expect(headers.Authorization).toBe("Bearer my-secret-token");
  });

  test("sets Content-Type from blob type", async () => {
    localStorage.setItem("token", "test-jwt-token");
    mockedPost.mockResolvedValue({ data: { url: "https://azure.blob/video.webm" } });

    const blob = new Blob(["video"], { type: "video/webm;codecs=vp8" });

    await uploadRecording(blob, "2026-05-19T10:00:00.000Z");

    const requestConfig = mockedPost.mock.calls[0][2] as Record<string, unknown>;
    const headers = requestConfig.headers as Record<string, string>;
    expect(headers["Content-Type"]).toBe("video/webm;codecs=vp8");
  });

  test("falls back to video/webm when blob has no type", async () => {
    localStorage.setItem("token", "test-jwt-token");
    mockedPost.mockResolvedValue({ data: { url: "https://azure.blob/video.webm" } });

    const blob = new Blob(["video"]);

    await uploadRecording(blob, "2026-05-19T10:00:00.000Z");

    const requestConfig = mockedPost.mock.calls[0][2] as Record<string, unknown>;
    const headers = requestConfig.headers as Record<string, string>;
    expect(headers["Content-Type"]).toBe("video/webm");
  });

  test("returns response data containing the Azure URL", async () => {
    localStorage.setItem("token", "test-jwt-token");
    const expected = { url: "https://azure.blob/video.webm" };
    mockedPost.mockResolvedValue({ data: expected });

    const blob = new Blob(["video"], { type: "video/webm" });

    const result = await uploadRecording(blob, "2026-05-19T10:00:00.000Z");
    expect(result).toEqual(expected);
  });
});
