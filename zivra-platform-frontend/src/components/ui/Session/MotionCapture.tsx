import {useEffect, useMemo, useRef, useState} from "react";
import { BVHViewer, BVHViewerHandle } from "@/components/visualize/BVHViewer";
import { VideoViewer, VideoViewerHandle } from "@/components/visualize/VideoViewer";
import { config } from "@/configs/AppConfig";
import { CompensationInterval } from "@/services/gamesession/CompensationService";
import { CompensationChapterPanel } from "./CompensationChapterPanel";

interface ParsedBVH {
  hierarchy: string;
  frames: number[][];
  frameTime: number;
}

type ViewerTab = "model" | "video";

interface MotionCaptureProps {
  sessionId: number;
  sessionStart: string | undefined;
  sessionDuration: number;
  bvhId?: string;
  videoUrl?: string;
  compensations?: CompensationInterval[];
  onChangedMoment?: () => Promise<void> | void;
}

function parseBVHData(bvhString: string): ParsedBVH {
  if (!bvhString) throw new Error("Empty BVH string received");

  const lines = bvhString.trim().split("\n");

  const hierarchyStart = lines.findIndex((line) => line.trim() === "HIERARCHY");
  if (hierarchyStart === -1) throw new Error("HIERARCHY section not found");

  const motionStart = lines.findIndex((line) => line.trim() === "MOTION");
  if (motionStart === -1) throw new Error("MOTION section not found");

  const hierarchyLines = lines.slice(hierarchyStart, motionStart);
  const hierarchy = hierarchyLines.join("\n");

  const motionLines = lines.slice(motionStart);

  const framesLine = motionLines.find((line) => line.trim().startsWith("Frames:"));
  const frameTimeLine = motionLines.find((line) => line.trim().startsWith("Frame Time:"));
  const frameTime = frameTimeLine
      ? parseFloat(frameTimeLine.split(":")[1].trim())
      : 0.033333;

  if (!framesLine || !frameTimeLine) throw new Error("Frames or Frame Time missing");

  const frameCount = parseInt(framesLine.split(":")[1].trim());

  const frameStart = motionLines.findIndex(
    (line) =>
      !line.startsWith("MOTION") &&
      !line.startsWith("Frames:") &&
      !line.startsWith("Frame Time:") &&
      line.trim() !== "",
  );

  if (frameStart === -1) throw new Error("No motion frame data found");

  const frameLines = motionLines.slice(frameStart);
  const frames: number[][] = [];

  for (const line of frameLines) {
    if (!line.trim()) continue;

    const values = line
      .trim()
      .split(/\s+/)
      .map((v) => parseFloat(v));

    if (!isNaN(values[0])) frames.push(values);
  }

  if (frames.length !== frameCount) {
    console.warn(`Expected ${frameCount} frames, but parsed ${frames.length}`);
  }

  return { hierarchy, frames, frameTime };
}

export default function MotionCapture({
  sessionId,
  sessionStart,
  sessionDuration,
  bvhId,
  videoUrl,
  compensations = [],
  onChangedMoment,
}: MotionCaptureProps) {
  const [motionData, setMotionData] = useState<string>("");
  const [parsedBVH, setParsedBVH] = useState<ParsedBVH | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<ViewerTab>("model");
  const [isPlaying, setIsPlaying] = useState(true);
  const [currentTime, setCurrentTime] = useState(0);
  const [isSidebarCollapsed, setIsSidebarCollapsed] = useState(true);
  const [bvhDuration, setBvhDuration] = useState<number | undefined>(undefined);
  const cutoff = bvhDuration ?? sessionDuration;

  const visibleCompensations = useMemo(
      () => compensations.filter((c) => c.startTimeInSeconds < cutoff),
      [compensations, cutoff]
    );
  // Ref so onTimeUpdate callbacks always see the current tab without stale-closure issues
  const activeTabRef = useRef<ViewerTab>("model");
  useEffect(() => {
    activeTabRef.current = activeTab;
  }, [activeTab]);

  const viewerRef = useRef<BVHViewerHandle>(null);
  const videoRef = useRef<VideoViewerHandle>(null);
  const playbackSpeedRef = useRef<number>(1);

  useEffect(() => {
    if (!bvhId) return;

    const loadBvhFile = async () => {
      try {
        const token = localStorage.getItem("token");
        const url = `${config.apiUrl}api/BvhFile/GetSingle/${bvhId}`;
        const res = await fetch(url, {
          headers: { Authorization: `Bearer ${token}` },
        });
        if (!res.ok) throw new Error("Couldn't retrieve BVH file");

        const text = await res.text();
        setMotionData(text);
      } catch (err) {
        setError(err instanceof Error ? err.message : "Unknown error");
      }
    };

    loadBvhFile();
  }, [bvhId]);

  useEffect(() => {
    if (!motionData) return;

    try {
      const parsed = parseBVHData(motionData);
      setParsedBVH(parsed);
      setError(null);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Error after parsing BVH");
      setParsedBVH(null);
    }
  }, [motionData]);

  const handlePlaybackSpeedChange = (speed: number) => {
    playbackSpeedRef.current = speed;
    videoRef.current?.setPlaybackSpeed(speed);
  };

  const handleVideoSpeedChange = (speed: 0.5 | 1 | 1.5 | 2) => {
    playbackSpeedRef.current = speed;
    viewerRef.current?.setPlaybackSpeed(speed);
  };

  const handleJumpToTime = (time: number) => {
    if (activeTab === "model") viewerRef.current?.jumpToTime(time);
    else videoRef.current?.jumpToTime(time);
  };

  const handleTabSwitch = (tab: ViewerTab) => {
    setActiveTab(tab);
    if (tab === "video") {
      videoRef.current?.setPlaybackSpeed(playbackSpeedRef.current);
      videoRef.current?.jumpToTime(currentTime);
      if (isPlaying) videoRef.current?.play();
      else videoRef.current?.pause();
    } else {
      viewerRef.current?.jumpToTime(currentTime);
      if (isPlaying) viewerRef.current?.play();
      else viewerRef.current?.pause();
    }
  };

  const sidebarHeightInPx = 500;

  return (
    <div className="flex w-full gap-4 items-start">
      <div className="flex-1 bg-white border border-gray-200 rounded-xl overflow-hidden shadow-sm flex flex-col">
        {/* Tab toggle */}
        <div className="flex gap-1 p-3">
          <button
            onClick={() => handleTabSwitch("model")}
            className={`px-4 py-1.5 rounded-md text-sm font-medium transition-colors ${
              activeTab === "model"
                ? "bg-[#4C45FC] text-white"
                : "text-[#4C45FC] hover:bg-gray-100"
            }`}
          >
            Model
          </button>
          <button
            onClick={() => handleTabSwitch("video")}
            className={`px-4 py-1.5 rounded-md text-sm font-medium transition-colors ${
              activeTab === "video"
                ? "bg-[#4C45FC] text-white"
                : "text-[#4C45FC] hover:bg-gray-100"
            }`}
          >
            Video
          </button>
        </div>

        {/* Model tab */}
        <div className={activeTab === "model" ? undefined : "hidden"}>
          {error ? (
            <div className="h-[472px] flex items-center justify-center bg-red-50">
              <p className="text-red-600 text-sm font-medium">⚠ {error}</p>
            </div>
          ) : !parsedBVH ? (
            <div className="h-[472px] flex items-center justify-center bg-white">
              <p className="text-gray-400 text-sm">
                {bvhId ? "Loading model…" : "No model recorded for this session"}
              </p>
            </div>
          ) : (
            <BVHViewer
              ref={viewerRef}
              bvhData={parsedBVH}
              sessionDuration={sessionDuration}
              fixedSize
              compensations={compensations}
              onDurationResolved={setBvhDuration}
              onTimeUpdate={(time) => { if (activeTabRef.current === "model") setCurrentTime(time); }}
              onPlayStateChange={setIsPlaying}
              onPlaybackSpeedChange={handlePlaybackSpeedChange}
            />
          )}
        </div>

        {/* Video tab */}
        <div className={activeTab === "video" ? undefined : "hidden"}>
          <VideoViewer
            ref={videoRef}
            videoUrl={videoUrl}
            compensations={compensations}
            knownDuration={bvhDuration ?? sessionDuration}
            videoStartOffsetSeconds={7}
            onTimeUpdate={(time) => { if (activeTabRef.current === "video") setCurrentTime(time); }}
            onPlayStateChange={setIsPlaying}
            onSpeedChange={handleVideoSpeedChange}
          />
        </div>
      </div>

      <CompensationChapterPanel
        sessionId={sessionId}
        sessionStart={sessionStart}
        compensationSegments={visibleCompensations} 
        currentPlaybackTime={currentTime}
        onJumpToTime={handleJumpToTime}
        height={sidebarHeightInPx}
        collapsed={isSidebarCollapsed}
        setCollapsed={setIsSidebarCollapsed}
        onChangedMoment={onChangedMoment}
      />
    </div>
  );
}
