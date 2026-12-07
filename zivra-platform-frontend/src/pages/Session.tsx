import { useCallback, useEffect, useState } from "react";
import { useParams, useNavigate, useLocation } from "react-router-dom";
import SessionHeader from "@/components/ui/Session/SessionHeader";
import SessionInfo from "@/components/ui/Session/SessionInfo";
import Statistics from "@/components/ui/Session/Statistics";
import TrafficLight from "@/components/ui/TrafficLight";
import EventCount from "@/components/ui/Session/EventCount";
import MotionCapture from "@/components/ui/Session/MotionCapture";
import FeedbackForm from "@/components/ui/Session/FeedbackForm";
import Spinner from "@/components/ui/spinner";
import { fetchSessionDetails } from "@/services/gamesession/SessionService";
import { fetchVideoUrl } from "@/services/video/VideoService";
import { useToast } from "@/hooks/use-toast";
import {
    calculateSessionDuration,
    calculateSessionDurationInSeconds,
} from "@/services/gamesession/sessionUtils";
import { extractMotionTypeData } from "@/services/gamesession/EventscountService";
import { SessionData } from "@/models/SessionData";
import {
    CompensationInterval,
    fetchSessionCompensationValues,
} from "@/services/gamesession/CompensationService";
import {
    calculateCompensationDuration, getCompensationSeverityForExercise,
    mapSeverityToTrafficLight,
    TrafficLightState,
} from "@/utils/compensationUtils";
import {usePatientCompensationThresholds} from "@/hooks/settings/usePatientCompensationThresholds.ts";

const Session: React.FC = () => {
    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();
    const location = useLocation();
    const patientId = location.state?.patientId;
    const { toast } = useToast();

    const thresholds = usePatientCompensationThresholds(patientId);

    const [sessionData, setSessionData] = useState<SessionData | null>(null);
    const [stats, setStats] = useState({
        time: "N/A",
        category: "N/A",
        level: "N/A",
        game: "N/A",
    });
    const [durationInSeconds, setDurationInSeconds] = useState(0);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [motionTypeData, setMotionTypeData] = useState<
        { label: string; value: number }[]
    >([]);
    const [bvhIdentifier, setBvhIdentifier] = useState<string | null>(null);
    const [videoUrl, setVideoUrl] = useState<string | undefined>(undefined);

    const [compensations, setCompensations] = useState<CompensationInterval[]>(
        [],
    );

    //traffic light state
    const [trafficLightStatus, setTrafficLightStatus] = useState<TrafficLightState>("gray");

    const loadSession = useCallback(
        async (opts?: { silent?: boolean }) => {
            if (!id || !patientId) return;

            const silent = opts?.silent ?? false;

            if (!silent) setLoading(true);


            setError("");

            try {
                const data = await fetchSessionDetails(id, patientId);
                if (!data) return;

                setSessionData(data as SessionData);

                const formattedDuration = calculateSessionDuration(
                    data.sessionStart,
                    data.exercises || [],
                );

                const seconds = calculateSessionDurationInSeconds(
                    data.sessionStart,
                    data.exercises || [],
                );

                setDurationInSeconds(seconds);
                setStats({
                    time: formattedDuration,
                    category: data.category || "N/A",
                    level: data.game?.level || "N/A",
                    game: data.game?.name || "N/A",
                });

                if (data.exercises !== null) {
                    const exercise = data.exercises;
                    if (exercise) {
                        setBvhIdentifier(exercise[0]?.bvhIdentifier ?? null);
                    }
                }

                const sessionCompensations = await fetchSessionCompensationValues(
                    Number(id),
                    data.sessionStart,
                );
                setCompensations(sessionCompensations);

                const exercise = data.exercises?.[0];
                if (exercise) {
                    const motionItems = extractMotionTypeData(
                        exercise,
                        sessionCompensations.length,
                    );
                    setMotionTypeData(motionItems);
                }

                const totalCompensationDuration = calculateCompensationDuration(sessionCompensations);
                const severity = getCompensationSeverityForExercise(
                    totalCompensationDuration,
                    seconds,
                    thresholds
                );

                setTrafficLightStatus(mapSeverityToTrafficLight(severity));

                try {
                    const url = await fetchVideoUrl(Number(id));
                    setVideoUrl(url);
                    if (!url && !silent) {
                        toast({
                            title: "Video unavailable",
                            description: "No video was recorded for this session.",
                        });
                    }
                } catch {
                    if (!silent) {
                        toast({
                            title: "Video failed to load",
                            description: "Please try again later.",
                            variant: "destructive",
                        });
                    }
                }
            } catch (error: unknown) {
                setError(
                    error instanceof Error
                        ? error.message
                        : "An error occurred while retrieving session data.",
                );
            } finally {
                if (!silent) setLoading(false);
            }
        },
        [id, patientId, thresholds, toast],
    );

    useEffect(() => {
        const token = localStorage.getItem("token");
        if (!token) {
            navigate("/login");
            return;
        }

        if (!id || !patientId) {
            setError("Invalid session or missing patient data.");
            return;
        }

        void loadSession();
    }, [id, patientId, navigate, loadSession]);

    const onChangedMoment = useCallback(async () => {
        await loadSession({ silent: true });
    }, [loadSession]);

    return (
        <div className="relative">
            {loading && (
                <div className="absolute inset-0 bg-black/75 flex flex-col items-center justify-center z-10">
                    <Spinner />
                </div>
            )}
            <div className="p-4 md:p-6 w-full">
                {error && (
                    <div className="bg-red-100 text-red-700 px-4 py-3 rounded-xl mb-4 text-center border border-gray-300">
                        {error}
                    </div>
                )}

                {sessionData && patientId && <SessionHeader patient={{ ...sessionData.patient, id: patientId }} />}
                
                <div className="flex flex-row gap-4 mb-4">
                    <div className="flex-1">
                        {sessionData && <SessionInfo data={sessionData} />}
                        <Statistics data={stats} />
                    </div>
                    <TrafficLight active={trafficLightStatus} />
                </div>

                <EventCount motionType={motionTypeData} />

                <div className="pt-4">
                    {id && (
                        <MotionCapture
                            sessionDuration={durationInSeconds}
                            sessionStart={sessionData?.sessionStart}
                            bvhId={bvhIdentifier ?? undefined}
                            videoUrl={videoUrl}
                            compensations={compensations}
                            sessionId={Number(id)}
                            onChangedMoment={onChangedMoment}
                        />
                    )}
                </div>
                <FeedbackForm />
            </div>
        </div>
    );
};

export default Session;