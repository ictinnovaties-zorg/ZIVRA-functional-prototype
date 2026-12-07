import { Link } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faGamepad, faCheck, faXmark } from "@fortawesome/free-solid-svg-icons";
import { useGames } from "@/hooks/game/useGames";
import { RegisterTherapistForm } from "@/components/admin/therapist/RegisterTherapistForm";
import { RegisterPatientForm } from "@/components/admin/patient/RegisterPatientForm";
import { DashboardWidgetCard } from "@/components/dashboard/DashboardWidgetCard";

function PendingGamesWidget() {
  const { games, loading, error, handleApprove, handleReject } = useGames();
  const allPending = games.filter((g) => g.status === 0);
  const visibleGames = allPending.slice(0, 3);

  return (
    <DashboardWidgetCard className="p-6 rounded-2xl shadow-sm gap-4 items-stretch w-full">
      <div className="flex items-start gap-3">
        <div className="w-9 h-9 rounded-full bg-[#EEF0FF] flex items-center justify-center shrink-0">
          <FontAwesomeIcon icon={faGamepad} className="text-[#4C45FC] text-sm" />
        </div>
        <div>
          <div className="flex items-center gap-2">
            <h2 className="text-base font-semibold text-[#101828]">Pending Game Approvals</h2>
            <span className="w-2.5 h-2.5 rounded-full bg-yellow-400 shrink-0" />
          </div>
          <p className="text-xs text-gray-400 mt-0.5">
            Games submitted by developers awaiting review
          </p>
        </div>
      </div>

      {error && (
        <div className="text-sm text-red-600 bg-red-50 px-3 py-2 rounded-lg">{error}</div>
      )}

      {loading ? (
        <div className="text-sm text-gray-400 py-6 text-center">Loading games...</div>
      ) : allPending.length === 0 ? (
        <div className="text-sm text-gray-400 py-6 text-center">
          No pending games — you're all caught up.
        </div>
      ) : (
        <div className="flex flex-col divide-y divide-gray-100">
          {visibleGames.map((game) => (
            <div key={game.id} className="flex items-center justify-between py-3">
              <div className="flex items-center gap-3">
                <div className="w-8 h-8 rounded-full bg-[#EEF0FF] flex items-center justify-center shrink-0">
                  <FontAwesomeIcon icon={faGamepad} className="text-[#4C45FC] text-xs" />
                </div>
                <div>
                  <p className="text-sm font-medium text-[#101828]">{game.name}</p>
                  <p className="text-xs text-gray-400">{game.publisher}</p>
                </div>
              </div>
              <div className="flex gap-2">
                <button
                  onClick={() => handleApprove(game.id)}
                  className="w-8 h-8 flex items-center justify-center rounded-md border border-green-400 text-green-500 hover:bg-green-50 transition"
                >
                  <FontAwesomeIcon icon={faCheck} className="text-xs" />
                </button>
                <button
                  onClick={() => handleReject(game.id)}
                  className="w-8 h-8 flex items-center justify-center rounded-md border border-red-400 text-red-500 hover:bg-red-50 transition"
                >
                  <FontAwesomeIcon icon={faXmark} className="text-xs" />
                </button>
              </div>
            </div>
          ))}
        </div>
      )}

      {allPending.length > 3 && (
        <Link to="/games" className="text-sm text-[#4C45FC] hover:underline mt-1">
          See all pending games
        </Link>
      )}
    </DashboardWidgetCard>
  );
}



export default function AdminDashboard() {
  return (
    <div className="p-6 flex flex-col gap-6">
      <div>
        <h1 className="text-2xl font-bold text-[#101828]">Dashboard</h1>
        <p className="text-sm text-gray-400 mt-1">Welcome back! Here's an overview of Zivra.</p>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <RegisterTherapistForm />
        <RegisterPatientForm />
        <PendingGamesWidget />
      </div>
    </div>
  );
}
