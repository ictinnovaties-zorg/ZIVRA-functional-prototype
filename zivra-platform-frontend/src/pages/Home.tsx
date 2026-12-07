import { useState } from "react";
import { WorstTrendPatientsWidget } from "@/components/dashboard/WorstTrendPatientsWidget.tsx";
import AssignPatientWidget from "@/components/dashboard/AssignPatientWidget.tsx";
import { InactivePatientsWidget } from "@/components/dashboard/InactivePatientsWidget.tsx";
import AdminDashboard from "@/pages/admin/AdminDashboard";
import { getUserRole } from "@/services/auth/UserService";
import { Camera } from "lucide-react";
import { Link } from "react-router";
import { useLocalStorage } from "@/hooks/useLocalStorage";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faCog } from "@fortawesome/free-solid-svg-icons";
import {
  Tooltip,
  TooltipContent,
  TooltipTrigger,
} from "@radix-ui/react-tooltip";

type WidgetVisibilitySettings = {
  worstTrend: boolean;
  assignPatient: boolean;
  inactivePatients: boolean;
};

export default function Dashboard() {
  const role = getUserRole();
  const [showWidgetSettings, setShowWidgetSettings] = useState(false);
  const [widgetVisibility, setWidgetVisibility] =
    useLocalStorage<WidgetVisibilitySettings>("dashboard_widget_visibility", {
      worstTrend: true,
      assignPatient: true,
      inactivePatients: true,
    });

  const toggleWidgetVisibility = (widget: keyof WidgetVisibilitySettings) => {
    setWidgetVisibility((prev) => ({
      ...prev,
      [widget]: !prev[widget],
    }));
  };

  if (role === "Administrator") {
    return <AdminDashboard />;
  }

  return (
    <div className="p-6">
      <div className="flex flex-col items-start justify-start gap-8 mb-6">
        {/* title */}
        <div>
          <div className="flex items-center gap-3">
            <h1 className="text-2xl font-bold">Dashboard </h1>
            {role === "Therapist" && (
              <Tooltip>
                <TooltipTrigger asChild>
                  <button
                    onClick={() => setShowWidgetSettings(!showWidgetSettings)}
                    className="p-2 hover:bg-gray-100 rounded-lg transition-colors"
                    aria-label="Widget settings"
                  >
                    <FontAwesomeIcon
                      icon={faCog}
                      className="text-gray-600 text-lg"
                    />
                  </button>
                </TooltipTrigger>
                <TooltipContent side="right">Widget settings</TooltipContent>
              </Tooltip>
            )}
          </div>
        </div>

        {/* settings panel */}
        {role === "Therapist" && showWidgetSettings && (
          <div className="p-4 bg-white rounded-lg shadow border border-gray-200 w-full">
            <div className="flex items-center justify-between mb-4 gap-8">
              <h3 className="text-md font-bold text-gray-700">Show widgets:</h3>
              <button
                onClick={() => setShowWidgetSettings(false)}
                className="text-gray-500 hover:text-gray-700 text-lg leading-none"
                aria-label="Close settings"
              >
                ×
              </button>
            </div>
            <div className="flex flex-col gap-3">
              <label className="flex items-center gap-2 cursor-pointer">
                <input
                  type="checkbox"
                  checked={widgetVisibility.worstTrend}
                  onChange={() => toggleWidgetVisibility("worstTrend")}
                  className="w-4 h-4 rounded border-gray-300 text-[#4C45FC]"
                />
                <span className="text-sm text-gray-600">
                  Worst Trend Patients
                </span>
              </label>
              <label className="flex items-center gap-2 cursor-pointer">
                <input
                  type="checkbox"
                  checked={widgetVisibility.assignPatient}
                  onChange={() => toggleWidgetVisibility("assignPatient")}
                  className="w-4 h-4 rounded border-gray-300 text-[#4C45FC]"
                />
                <span className="text-sm text-gray-600">Assign Patient</span>
              </label>
              <label className="flex items-center gap-2 cursor-pointer">
                <input
                  type="checkbox"
                  checked={widgetVisibility.inactivePatients}
                  onChange={() => toggleWidgetVisibility("inactivePatients")}
                  className="w-4 h-4 rounded border-gray-300 text-[#4C45FC]"
                />
                <span className="text-sm text-gray-600">Inactive Patients</span>
              </label>
            </div>
          </div>
        )}
      </div>

      {/*widgets */}
      {role === "Therapist" && (
        <div className="flex flex-row gap-6">
          {widgetVisibility.worstTrend && <WorstTrendPatientsWidget topN={4} />}
          {widgetVisibility.inactivePatients && <InactivePatientsWidget />}
          {widgetVisibility.assignPatient && <AssignPatientWidget />}
        </div>
      )}

      {role === "Patient" && (
        <div className="absolute bottom-18 right-0 left-0 z-99 md:hidden px-6">
          <Link
            to="/camera-tracking"
            className="bg-[#4C45FC] flex gap-4 items-center justify-center text-white px-4 py-2 rounded-xl text-sm hover:opacity-90 disabled:opacity-50 w-full"
          >
            Start camera session <Camera className="size-4" />
          </Link>
        </div>
      )}
    </div>
  );
}
