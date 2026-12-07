import {useState, useRef, useEffect} from "react";
import {FontAwesomeIcon} from "@fortawesome/react-fontawesome";
import {faLock} from "@fortawesome/free-solid-svg-icons";
import {Tooltip, TooltipContent, TooltipTrigger} from "@radix-ui/react-tooltip";

export type ThresholdUpdates = Partial<{
    threshold1: number;
    threshold2: number;
    useGlobal1: boolean;
    useGlobal2: boolean;
}>;

interface CompensationThresholdsProps {
    threshold1: number;
    setThreshold1: (val: number) => void;
    threshold2: number;
    setThreshold2: (val: number) => void;
    useGlobal1: boolean;
    setUseGlobal1: (val: boolean) => void;
    useGlobal2: boolean;
    setUseGlobal2: (val: boolean) => void;
    isGlobalContext?: boolean;
    onSaveAction?: (updates: ThresholdUpdates) => void | Promise<void>;
}


type DragTarget = "t1" | "t2" | null;

export default function CompensationThresholds({
                                                   threshold1,
                                                   setThreshold1,
                                                   threshold2,
                                                   setThreshold2,
                                                   useGlobal1,
                                                   setUseGlobal1,
                                                   useGlobal2,
                                                   setUseGlobal2,
                                                   isGlobalContext = false,
                                                   onSaveAction,
                                               }: CompensationThresholdsProps) {
    const trackRef = useRef<HTMLDivElement>(null);
    const [dragging, setDragging] = useState<DragTarget>(null);
    const [input1, setInput1] = useState(String(threshold1));
    const [input2, setInput2] = useState(String(threshold2));

    const latestThresholds = useRef({t1: threshold1, t2: threshold2});

    useEffect(() => {
        setInput1(String(threshold1));
    }, [threshold1]);
    useEffect(() => {
        setInput2(String(threshold2));
    }, [threshold2]);

    useEffect(() => {
        latestThresholds.current = {t1: threshold1, t2: threshold2};
    }, [threshold1, threshold2]);

    useEffect(() => {
        if (!dragging) return;
        const handleMouseMove = (e: MouseEvent) => {
            if (!trackRef.current) return;
            const rect = trackRef.current.getBoundingClientRect();
            let percent = ((e.clientX - rect.left) / rect.width) * 100;
            percent = Math.max(0, Math.min(100, Math.round(percent)));
            const {t1, t2} = latestThresholds.current;

            if (dragging === "t1") {
                setThreshold1(Math.min(percent, t2 - 1));
            } else if (dragging === "t2") {
                setThreshold2(Math.max(percent, t1 + 1));
            }
        };

        const handleMouseUp = () => {
            setDragging(null);
            if (onSaveAction) {
                onSaveAction({
                    threshold1: latestThresholds.current.t1,
                    threshold2: latestThresholds.current.t2
                });
            }
        };

        window.addEventListener("mousemove", handleMouseMove);
        window.addEventListener("mouseup", handleMouseUp);
        return () => {
            window.removeEventListener("mousemove", handleMouseMove);
            window.removeEventListener("mouseup", handleMouseUp);
        };
    }, [dragging, setThreshold1, setThreshold2, onSaveAction]);

    const toggleGlobal1 = () => {
        const newValue = !useGlobal1;
        setUseGlobal1(newValue);
        if (onSaveAction) onSaveAction({useGlobal1: newValue});
    };

    const toggleGlobal2 = () => {
        const newValue = !useGlobal2;
        setUseGlobal2(newValue);
        if (onSaveAction) onSaveAction({useGlobal2: newValue});
    };
    return (
        <div className="flex flex-col gap-6 w-full">
            <div className="flex items-center gap-2">
                <div className="flex flex-col gap-3">
                    <div className="flex items-center gap-2">
                    <h3 className="text-lg font-bold text-gray-800">Compensation thresholds</h3>
                    <Tooltip>
                        <TooltipTrigger asChild>
                            <button
                                type="button"
                                onClick={(e) => e.preventDefault()}
                                className="flex h-4 w-4 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-help"
                                aria-label="Compensation thresholds help"
                            >
                                <p className="self-center">?</p>
                            </button>
                        </TooltipTrigger>
                        <TooltipContent
                            side="top"
                            align="center"
                            className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg z-50"
                        >
                            <div className="font-medium">Compensation thresholds</div>
                            <div className="mt-1 text-white/80">
                                Adjust the boundaries to determine what is considered low, some, and high compensation
                                during exercises.
                            </div>
                        </TooltipContent>
                    </Tooltip>
                </div>
                    {isGlobalContext && (
                        <div className="border-t border-gray-200 pt-3">
                        <p className="text-gray-600 text-sm leading-relaxed">
                            Existing patients using global thresholds will automatically reflect any updates you make here.
                        </p>
                    </div>
                    )}
                </div>
                
            </div>

            {/* threshold 1 */}
            <div className="flex flex-col gap-2">
                <div className="flex items-center gap-2">
                    <span className="text-sm font-medium text-gray-700">Threshold 1: Some compensation (%)</span>
                    <div className="w-4 h-4 rounded bg-traffic-yellow"></div>
                    <Tooltip>
                        <TooltipTrigger asChild>
                            <button
                                type="button"
                                onClick={(e) => e.preventDefault()}
                                className="flex h-4 w-4 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-help"
                                aria-label="Threshold 1 help"
                            >
                                <p className="self-center">?</p>
                            </button>
                        </TooltipTrigger>
                        <TooltipContent
                            side="top"
                            align="center"
                            className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg z-50"
                        >
                            <div className="font-medium">Threshold 1</div>
                            <div className="mt-1 text-white/80">
                                The minimum percentage (based on time) at which movements are flagged as "Some compensation".
                            </div>
                        </TooltipContent>
                    </Tooltip>
                </div>
                <div className="flex items-center gap-4">
                    <input
                        type="number"
                        min="0"
                        max="100"
                        value={input1}
                        onChange={(e) => setInput1(e.target.value)}
                        onBlur={() => {
                            const parsed = Math.min(Math.max(0, Number(input1) || 0), threshold2 - 1);
                            setInput1(String(parsed));
                            setThreshold1(parsed);
                            onSaveAction?.({threshold1: parsed, threshold2});
                        }}
                        disabled={useGlobal1}
                        className="border border-gray-300 rounded px-3 py-1.5 w-24 focus:outline-none focus:ring-2 focus:ring-primary disabled:bg-gray-200 disabled:text-gray-400"
                    />
                    {!isGlobalContext && (
                        <div className="flex flex-col items-start">
                            <span className="text-xs text-gray-500 mb-1">Use Global</span>
                            <button
                                type="button"
                                onClick={toggleGlobal1}
                                className={`w-10 h-5 rounded-full relative transition-colors ${
                                    useGlobal1 ? "bg-primary" : "bg-gray-300"
                                }`}
                            >
                                <div
                                    className={`w-4 h-4 bg-white rounded-full absolute top-0.5 transition-all ${useGlobal1 ? "left-5" : "left-0.5"} shadow-sm`}></div>
                            </button>
                        </div>
                    )}
                </div>
            </div>

            {/* threshold 2 */}
            <div className="flex flex-col gap-2">
                <div className="flex items-center gap-2">
                    <span className="text-sm font-medium text-gray-700">Threshold 2: High compensation (%)</span>
                    <div className="w-4 h-4 rounded bg-traffic-red "></div>
                    <Tooltip>
                        <TooltipTrigger asChild>
                            <button
                                type="button"
                                onClick={(e) => e.preventDefault()}
                                className="flex h-4 w-4 justify-center border border-gray-300 text-xs font-bold bg-gray-200 text-gray-700 hover:bg-gray-300 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-help"
                                aria-label="Threshold 2 help"
                            >
                                <p className="self-center">?</p>
                            </button>
                        </TooltipTrigger>
                        <TooltipContent
                            side="top"
                            align="center"
                            className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg z-50"
                        >
                            <div className="font-medium">Threshold 2</div>
                            <div className="mt-1 text-white/80">
                                The percentage (based on time) at which movements are flagged as "High compensation".
                            </div>
                        </TooltipContent>
                    </Tooltip>
                </div>
                <div className="flex items-center gap-4">
                    <input
                        type="number"
                        min="0"
                        max="100"
                        value={input2}
                        onChange={(e) => setInput2(e.target.value)}
                        onBlur={() => {
                            const parsed = Math.max(Math.min(100, Number(input2) || 0), threshold1 + 1);
                            setInput2(String(parsed));
                            setThreshold2(parsed);
                            onSaveAction?.({threshold1, threshold2: parsed});
                        }}
                        disabled={useGlobal2}
                        className="border border-gray-300 rounded px-3 py-1.5 w-24 focus:outline-none focus:ring-2 focus:ring-primary disabled:bg-gray-200 disabled:text-gray-400"
                    />
                    {!isGlobalContext && (
                        <div className="flex flex-col items-start">
                            <span className="text-xs text-gray-500 mb-1">Use Global</span>
                            <button
                                type="button"
                                onClick={toggleGlobal2}
                                className={`w-10 h-5 rounded-full relative transition-colors ${
                                    useGlobal2 ? "bg-primary" : "bg-gray-300"
                                }`}
                            >
                                <div
                                    className={`w-4 h-4 bg-white rounded-full absolute top-0.5 transition-all ${useGlobal2 ? "left-5" : "left-0.5"} shadow-sm`}></div>
                            </button>
                        </div>
                    )}
                </div>
            </div>

            {/* dual slider */}
            <div className="mt-4 mb-2 relative h-6 w-full select-none max-w-3xl" ref={trackRef}>
                <div className="absolute top-1/2 -translate-y-1/2 h-4 rounded-l bg-traffic-green opacity-90"
                     style={{left: "0%", width: `${threshold1}%`}}/>
                <div className="absolute top-1/2 -translate-y-1/2 h-4 bg-traffic-yellow opacity-90"
                     style={{left: `${threshold1}%`, width: `${threshold2 - threshold1}%`}}/>
                <div className="absolute top-1/2 -translate-y-1/2 h-4 rounded-r bg-traffic-red opacity-90"
                     style={{left: `${threshold2}%`, right: "0%"}}/>

                {/* thumb 1 */}
                {useGlobal1 ? (
                    <Tooltip>
                        <TooltipTrigger asChild>
                            <div
                                className="absolute top-1/2 -translate-y-1/2 w-4 h-4 bg-white border-2 border-gray-300 rounded-full z-10 pl-[1px] flex items-center justify-center cursor-not-allowed"
                                style={{left: `calc(${threshold1}% - 8px)`}}
                            >
                                <FontAwesomeIcon icon={faLock} className="text-[8px] text-gray-400"/>
                            </div>
                        </TooltipTrigger>
                        <TooltipContent side="top"
                                        className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg z-50">
                            Using global setting
                        </TooltipContent>
                    </Tooltip>
                ) : (
                    <div
                        className="absolute top-1/2 -translate-y-1/2 w-4 h-4 bg-white border-2 border-gray-400 rounded-full cursor-pointer hover:scale-110 z-10 transition-transform"
                        style={{left: `calc(${threshold1}% - 8px)`}}
                        onMouseDown={() => setDragging("t1")}
                    />
                )}

                {/* thumb 2 */}
                {useGlobal2 ? (
                    <Tooltip>
                        <TooltipTrigger asChild>
                            <div
                                className="absolute top-1/2 -translate-y-1/2 w-4 h-4 bg-white border-2 border-gray-300 rounded-full z-10 pl-[1px] flex items-center justify-center cursor-not-allowed"
                                style={{left: `calc(${threshold2}% - 8px)`}}
                            >
                                <FontAwesomeIcon icon={faLock} className="text-[8px] text-gray-400"/>
                            </div>
                        </TooltipTrigger>
                        <TooltipContent side="top"
                                        className="normal-case max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg z-50">
                            Using global setting
                        </TooltipContent>
                    </Tooltip>
                ) : (
                    <div
                        className="absolute top-1/2 -translate-y-1/2 w-4 h-4 bg-white border-2 border-gray-400 rounded-full cursor-pointer hover:scale-110 z-10 transition-transform"
                        style={{left: `calc(${threshold2}% - 8px)`}}
                        onMouseDown={() => setDragging("t2")}
                    />
                )}
            </div>
        </div>
    );
}