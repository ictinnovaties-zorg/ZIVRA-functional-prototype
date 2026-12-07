import { forwardRef, useCallback, useEffect, useImperativeHandle, useMemo, useRef, useState } from "react";
import Slider from "@mui/material/Slider";
import { faCog } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { CompensationInterval } from "@/services/gamesession/CompensationService";
import { mergeCompensationSegments, isTimeInCompensation } from "@/utils/compensationUtils";

export interface VideoViewerHandle {
  jumpToTime: (time: number) => void;
  play: () => void;
  pause: () => void;
  setPlaybackSpeed: (speed: number) => void;
}

interface VideoViewerProps {
  videoUrl?: string;
  compensations?: CompensationInterval[];
  knownDuration?: number;
  videoStartOffsetSeconds?: number;
  onTimeUpdate?: (time: number) => void;
  onPlayStateChange?: (playing: boolean) => void;
  onSpeedChange?: (speed: 0.5 | 1 | 1.5 | 2) => void;
}

function formatTime(totalSeconds: number) {
  if (!isFinite(totalSeconds) || isNaN(totalSeconds)) return "--:--";
  const minutes = Math.floor(totalSeconds / 60);
  const seconds = totalSeconds % 60;
  return `${minutes}:${seconds.toFixed(2).padStart(5, "0")}`;
}

export const VideoViewer = forwardRef<VideoViewerHandle, VideoViewerProps>(
    ({ videoUrl, compensations = [], knownDuration, videoStartOffsetSeconds = 0, onTimeUpdate, onPlayStateChange, onSpeedChange }, ref) => {
    const videoRef = useRef<HTMLVideoElement>(null);
    const videoContainerRef = useRef<HTMLDivElement>(null);
    const [currentTime, setCurrentTime] = useState(0);
    const [totalTime, setTotalTime] = useState(knownDuration ?? 0);
    const [isPlaying, setIsPlaying] = useState(false);
    const [videoError, setVideoError] = useState<string | null>(null);
    const [speed, setSpeed] = useState<0.5 | 1 | 1.5 | 2>(1);
    const [showSettings, setShowSettings] = useState(false);

        useEffect(() => {
            if (knownDuration && knownDuration > 0) {
                setTotalTime(knownDuration);
            }
        }, [knownDuration]);


        const mergedSegments = useMemo(() => mergeCompensationSegments(compensations), [compensations]);
        const visibleSegments = useMemo(
            () => mergedSegments.filter((s) => s.startTimeInSeconds < (knownDuration ?? Infinity)),
            [mergedSegments, knownDuration]
        );

    const isCompensating = isTimeInCompensation(currentTime, visibleSegments);

      const jumpToTime = useCallback((time: number) => {
          if (videoRef.current) {
              const offset = videoStartOffsetSeconds ?? 0;
              videoRef.current.currentTime = time + offset;
              setCurrentTime(time);
              onTimeUpdate?.(time);
          }
      }, [onTimeUpdate, videoStartOffsetSeconds]);


    useImperativeHandle(ref, () => ({
      jumpToTime,
      play:  () => { void videoRef.current?.play().catch(() => {}); },
      pause: () => { videoRef.current?.pause(); },
      setPlaybackSpeed: (s: number) => {
        if (videoRef.current) videoRef.current.playbackRate = s;
        setSpeed(s as 0.5 | 1 | 1.5 | 2);
      },
    }));

    // Scroll to seek — attach as non-passive so preventDefault works
        useEffect(() => {
            const container = videoContainerRef.current;
            if (!container) return;

            const handleWheel = (e: WheelEvent) => {
                if (!videoRef.current) return;
                e.preventDefault();
                const offset = videoStartOffsetSeconds ?? 0;
                const maxLogical = knownDuration && knownDuration > 0 ? knownDuration : videoRef.current.duration - offset;
                const currentLogical = Math.max(0, videoRef.current.currentTime - offset);
                const newLogical = Math.min(maxLogical, Math.max(0, currentLogical + (e.deltaY > 0 ? 5 : -5)));
                videoRef.current.currentTime = newLogical + offset;
                setCurrentTime(newLogical);
                onTimeUpdate?.(newLogical);
            };

            container.addEventListener("wheel", handleWheel, { passive: false });
            return () => container.removeEventListener("wheel", handleWheel);
        }, [onTimeUpdate, videoStartOffsetSeconds, knownDuration]);

    const togglePlay = async () => {
      if (!videoRef.current) return;
      if (isPlaying) {
        videoRef.current.pause();
      } else {
        try {
          await videoRef.current.play();
        } catch {
          setIsPlaying(false);
          onPlayStateChange?.(false);
        }
      }
    };

    const handleError = () => {
      setVideoError("Video could not be loaded. The link may have expired.");
      setIsPlaying(false);
      onPlayStateChange?.(false);
    };

      const handleTimeUpdate = () => {
          if (!videoRef.current) return;
          const rawTime = videoRef.current.currentTime;
          const offset = videoStartOffsetSeconds ?? 0;
          const logicalTime = Math.max(0, rawTime - offset);

          if (knownDuration && knownDuration > 0 && rawTime >= offset + knownDuration) {
              videoRef.current.currentTime = offset;
              return;
          }
 
          setCurrentTime(logicalTime);
          onTimeUpdate?.(logicalTime);
      };

        const handleLoadedMetadata = () => {
            if (videoRef.current && isFinite(videoRef.current.duration)) {
                setTotalTime(knownDuration && knownDuration > 0 ? knownDuration : videoRef.current.duration);
            }
        };


    const handleDurationChange = () => {
        if (videoRef.current && isFinite(videoRef.current.duration)) {
            setTotalTime(knownDuration && knownDuration > 0 ? knownDuration : videoRef.current.duration);
        }
    };


        const handleSliderChange = (_: Event, value: number | number[]) => {
            const time = value as number;
            const offset = videoStartOffsetSeconds ?? 0;
            if (videoRef.current) {
                videoRef.current.currentTime = time + offset; 
            }
            setCurrentTime(time);
            onTimeUpdate?.(time);
        };

    const handlePlay = () => {
      setIsPlaying(true);
      onPlayStateChange?.(true);
    };

    const handlePause = () => {
      setIsPlaying(false);
      onPlayStateChange?.(false);
    };

    const handleEnded = () => {
      setIsPlaying(false);
      onPlayStateChange?.(false);
    };

    return (
      <div className="flex flex-col w-full">
        {/* Video area or placeholder */}
        <div ref={videoContainerRef} className="w-full bg-gray-100 relative" style={{ height: "400px" }}>
          <button
            className="absolute top-2 right-2 z-10"
            onClick={() => setShowSettings(!showSettings)}
          >
            <FontAwesomeIcon icon={faCog} className="text-gray-600 text-lg" />
          </button>

          {showSettings && (
            <div className="absolute top-12 right-2 z-20 bg-white rounded-lg shadow border border-gray-200 p-4 w-64">
              <div className="flex items-center justify-between mb-4">
                <h3 className="text-md font-bold text-gray-700">Settings</h3>
                <button
                  onClick={() => setShowSettings(false)}
                  className="text-gray-500 hover:text-gray-700 text-lg"
                  aria-label="Close settings"
                >
                  ×
                </button>
              </div>
              <div className="flex flex-col gap-4">
                <div className="flex flex-col gap-2">
                  <label className="text-sm font-medium text-gray-600">Playback speed</label>
                  <select
                    value={speed}
                    onChange={(e) => {
                      const s = Number(e.target.value) as 0.5 | 1 | 1.5 | 2;
                      setSpeed(s);
                      if (videoRef.current) videoRef.current.playbackRate = s;
                      onSpeedChange?.(s);
                    }}
                    className="px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-[#4C45FC] bg-white text-sm text-gray-700"
                  >
                    <option value={0.5}>0.5×</option>
                    <option value={1}>1×</option>
                    <option value={1.5}>1.5×</option>
                    <option value={2}>2×</option>
                  </select>
                </div>
              </div>
            </div>
          )}

          {videoError ? (
            <div className="w-full h-full flex flex-col items-center justify-center gap-3 text-red-400">
              <svg xmlns="http://www.w3.org/2000/svg" className="w-10 h-10" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M12 9v2m0 4h.01M10.29 3.86L1.82 18a2 2 0 001.71 3h16.94a2 2 0 001.71-3L13.71 3.86a2 2 0 00-3.42 0z" />
              </svg>
              <p className="text-sm font-medium text-center px-4">{videoError}</p>
              <button
                onClick={() => setVideoError(null)}
                className="text-xs text-gray-400 underline hover:text-gray-600"
              >
                Retry
              </button>
            </div>
          ) : videoUrl ? (
            <video
              ref={videoRef}
              src={videoUrl}
              className="w-full h-full object-contain bg-black"
              loop
              onPlay={handlePlay}
              onPause={handlePause}
              onTimeUpdate={handleTimeUpdate}
              onLoadedMetadata={handleLoadedMetadata}
              onDurationChange={handleDurationChange}
              onEnded={handleEnded}
              onError={handleError}
            />
          ) : (
            <div className="w-full h-full flex flex-col items-center justify-center gap-2 text-gray-400">
              <svg xmlns="http://www.w3.org/2000/svg" className="w-12 h-12" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M15 10l4.553-2.069A1 1 0 0121 8.882v6.236a1 1 0 01-1.447.894L15 14M3 8a2 2 0 012-2h8a2 2 0 012 2v8a2 2 0 01-2 2H5a2 2 0 01-2-2V8z" />
              </svg>
              <p className="text-sm font-medium">No video recorded for this session</p>
            </div>
          )}
        </div>

        {/* Controls bar — always shown, matches BVHViewer layout */}
        <div className="flex items-center gap-4 px-6 py-4 bg-white border-t border-gray-200">
          <button
            onClick={togglePlay}
            disabled={!videoUrl}
            className={`px-6 py-2 rounded-full font-medium transition-colors ${
              !videoUrl
                ? "bg-gray-200 text-gray-400 cursor-not-allowed"
                : isPlaying
                  ? "bg-red-500 hover:bg-red-600 text-white"
                  : "bg-green-500 hover:bg-green-600 text-white"
            }`}
          >
            {isPlaying ? "Pause" : "Play"}
          </button>

          <span className="text-sm font-mono min-w-[60px] text-right text-gray-700">
            {formatTime(currentTime)}
          </span>

          <div className="relative flex-1 flex items-center px-2">
            {totalTime > 0 &&
                visibleSegments.map((segment) => {
                const leftPercent = (segment.startTimeInSeconds / totalTime) * 100;
                const widthPercent =
                  ((segment.endTimeInSeconds - segment.startTimeInSeconds) / totalTime) * 100;
                return (
                  <div
                    key={`comp-${segment.startTimeInSeconds}`}
                    className="absolute bg-red-600 rounded-sm pointer-events-none"
                    style={{
                      left: `${leftPercent}%`,
                      width: `${widthPercent}%`,
                      top: "50%",
                      transform: "translateY(-50%)",
                      height: "6px",
                      opacity: 0.6,
                      zIndex: 3,
                    }}
                  />
                );
              })}

            <Slider
              value={currentTime}
              min={0}
              max={totalTime > 0 ? totalTime : Math.max(currentTime + 30, 60)}
              step={0.01}
              onChange={handleSliderChange}
              disabled={!videoUrl}
              aria-labelledby="video-time-slider"
              className="flex-1"
              sx={{
                zIndex: 1,
                color: "#2563eb",
                "& .MuiSlider-thumb": {
                  width: 16,
                  height: 16,
                  backgroundColor: isCompensating ? "#dc2626" : "#2563eb",
                  zIndex: 2,
                },
              }}
            />
          </div>

          <span className="text-sm font-mono min-w-[60px] text-gray-700">
            {formatTime(totalTime)}
          </span>
        </div>
      </div>
    );
  },
);

VideoViewer.displayName = "VideoViewer";
