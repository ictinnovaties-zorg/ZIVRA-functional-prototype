interface TrafficLightProps {
    active: "red" | "yellow" | "green" | "gray";
    innerOnly?: boolean;
}

const CONFIG = {
    red: {
        bg: "bg-traffic-bright-red",
        ring: "ring-traffic-red",
        shadow: "shadow-traffic-red/70",
        symbol: "!!!",
    },
    yellow: {
        bg: "bg-traffic-bright-yellow",
        ring: "ring-traffic-yellow",
        shadow: "shadow-traffic-yellow/70",
        symbol: "!",
    },
    green: {
        bg: "bg-traffic-bright-green",
        ring: "ring-traffic-green",
        shadow: "shadow-traffic-green/70",
        symbol: "✓",
    },
    gray: {
        bg: "bg-traffic-bright-gray",
        ring: "ring-traffic-gray",
        shadow: "",
        symbol: "✕",
    },
};

export default function TrafficLight({active, innerOnly = false}: TrafficLightProps) {
    const config = CONFIG[active];
    const shadowClass = innerOnly ? "" : "shadow-xl";

    const innerCircle = (
        <div className="relative w-10 h-10">
            <div
                className={`absolute inset-0 rounded-full shadow-inner ring-4 ${config.bg} ${config.ring} ${config.shadow} ${shadowClass}`}
            />
            {config.symbol && (
                <span className="absolute inset-0 flex items-center justify-center text-2xl text-white font-bold">
          {config.symbol}
        </span>
            )}
        </div>
    );

    if (innerOnly) {
        return innerCircle;
    }

    return (
        <div
            className="w-20 h-20 my-auto bg-traffic-base p-4 rounded-xl flex items-center justify-center shadow-xl">
            {innerCircle}
        </div>
    );
}