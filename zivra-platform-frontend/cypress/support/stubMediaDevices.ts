/**
 * Avoids real webcam access in CI / headless runs while keeping the rest of the UI mounted.
 * Does not stub pose algorithms — only getUserMedia.
 */
export function stubGetUserMedia(win: Window) {
  const fakeStream = (): Promise<MediaStream> => {
    try {
      const canvas = win.document.createElement("canvas");
      canvas.width = 640;
      canvas.height = 480;
      const ctx = canvas.getContext("2d");
      if (ctx) {
        ctx.fillStyle = "#1e293b";
        ctx.fillRect(0, 0, 640, 480);
      }
      const stream = canvas.captureStream?.(30);
      if (stream && stream.getVideoTracks().length > 0) {
        return Promise.resolve(stream);
      }
    } catch {
      /* fall through */
    }
    return Promise.resolve(new win.MediaStream());
  };

  if (!win.navigator.mediaDevices) {
    Object.defineProperty(win.navigator, "mediaDevices", {
      value: {} as MediaDevices,
      writable: true,
      configurable: true,
    });
  }

  win.navigator.mediaDevices.getUserMedia =
    fakeStream as typeof navigator.mediaDevices.getUserMedia;
}
