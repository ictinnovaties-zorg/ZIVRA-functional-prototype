import { useState } from "react";
import { Search, Check, X, Gamepad2 } from "lucide-react";
import { DashboardWidgetCard } from "@/components/dashboard/DashboardWidgetCard";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
} from "@/components/ui/dialog";
import { useGames } from "@/hooks/game/useGames";
import { useToast } from "@/hooks/use-toast";
import { Game } from "@/models/Game";

type GameTab = "all" | "approved" | "pending";

const TABS: { key: GameTab; label: string }[] = [
  { key: "all", label: "All Games" },
  { key: "approved", label: "Approved" },
  { key: "pending", label: "Pending" },
];

const CARD_TITLE: Record<GameTab, string> = {
  all: "All Games",
  approved: "Approved Games",
  pending: "Pending Games",
};

export default function GameManagement() {
  const { games, loading, error, handleApprove, handleReject } = useGames();
  const { toast } = useToast();

  const [tab, setTab] = useState<GameTab>("all");
  const [search, setSearch] = useState("");
  const [rejectTarget, setRejectTarget] = useState<Game | null>(null);
  const [rejectLoading, setRejectLoading] = useState(false);

  const filtered = games
    .filter((g) => {
      if (tab === "approved") return g.status === 1;
      if (tab === "pending") return g.status === 0;
      return true;
    })
    .filter((g) => {
      const q = search.toLowerCase();
      return g.name.toLowerCase().includes(q) || g.publisher.toLowerCase().includes(q);
    });

  const confirmReject = async () => {
    if (!rejectTarget) return;
    setRejectLoading(true);
    try {
      await handleReject(rejectTarget.id);
      setRejectTarget(null);
    } catch {
      toast({ title: "Rejection failed", description: "Something went wrong. Please try again.", variant: "destructive" });
    } finally {
      setRejectLoading(false);
    }
  };

  return (
    <div className="p-6 flex flex-col gap-6">
      {/* Page header */}
      <div>
        <h1 className="text-2xl font-bold text-[#101828]">Games</h1>
        <p className="text-sm text-gray-400 mt-1">Manage games for patients</p>
      </div>

      {/* Tabs */}
      <div className="bg-white border border-gray-100 rounded-lg w-max">
        <div className="flex flex-row">
          {TABS.map(({ key, label }) => (
            <button
              key={key}
              onClick={() => setTab(key)}
              className={`px-5 py-2 m-1 rounded-xl text-sm font-medium transition ${
                tab === key
                  ? "bg-[#4C45FC] text-white"
                  : "border border-[#E5E7EB] text-[#4C45FC] bg-white hover:bg-[#EEF0FF]"
              }`}
            >
              {label}
            </button>
          ))}
        </div>
      </div>

      {/* Card */}
      <DashboardWidgetCard className="p-6 rounded-2xl shadow-sm gap-4 items-stretch w-full">
        {/* Card header */}
        <div className="flex items-center gap-2">
          {tab === "pending" && (
            <span className="w-2.5 h-2.5 rounded-full bg-yellow-400 shrink-0" />
          )}
          <h2 className="text-lg font-semibold text-[#101828]">{CARD_TITLE[tab]}</h2>
        </div>

        {/* Search */}
        <div className="relative w-[400px]">
          <Search size={14} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
          <input
            placeholder="Search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="w-full border border-gray-200 rounded-lg pl-9 pr-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
          />
        </div>

        {/* Error */}
        {error && (
          <div className="text-sm text-red-600 bg-red-50 px-3 py-2 rounded-lg">{error}</div>
        )}

        {/* Game list */}
        <div className="flex flex-col divide-y divide-gray-100">
          {loading ? (
            <div className="text-center text-gray-400 py-10">Loading...</div>
          ) : filtered.length === 0 ? (
            <div className="text-center text-gray-400 py-10">No games found.</div>
          ) : (
            filtered.map((game) => (
              <div key={game.id} className="flex items-center justify-between py-3">
                <div className="flex items-center gap-3">
                  <div className="w-9 h-9 rounded-full bg-[#EEF0FF] flex items-center justify-center shrink-0">
                    <Gamepad2 size={16} className="text-[#4C45FC]" />
                  </div>
                  <div>
                    <p className="text-sm font-medium text-[#101828]">{game.name}</p>
                    <p className="text-xs text-gray-400">{game.publisher}</p>
                  </div>
                </div>

                <div className="flex items-center gap-2">
                  {/* Pending row in all/pending tab */}
                  {(tab === "pending" || (tab === "all" && game.status === 0)) && (
                    <>
                      <button
                        onClick={() => handleApprove(game.id)}
                        className="flex items-center gap-1.5 px-3 py-1.5 text-xs font-medium border border-green-400 text-green-600 rounded-lg hover:bg-green-50 transition"
                      >
                        <Check size={12} />
                        Approve
                      </button>
                      <button
                        onClick={() => setRejectTarget(game)}
                        className="flex items-center gap-1.5 px-3 py-1.5 text-xs font-medium border border-red-300 text-red-500 rounded-lg hover:bg-red-50 transition"
                      >
                        <X size={12} />
                        Reject
                      </button>
                    </>
                  )}

                  {/* Approved badge */}
                  {(tab === "approved" || (tab === "all" && game.status === 1)) && (
                    <span className="text-xs font-medium px-2.5 py-1 rounded-full border border-green-300 text-green-600">
                      Approved
                    </span>
                  )}

                  {/* Rejected badge (edge case) */}
                  {tab === "all" && game.status === 2 && (
                    <span className="text-xs font-medium px-2.5 py-1 rounded-full border border-red-300 text-red-500">
                      Rejected
                    </span>
                  )}
                </div>
              </div>
            ))
          )}
        </div>
      </DashboardWidgetCard>

      {/* Reject confirmation dialog */}
      <Dialog open={!!rejectTarget} onOpenChange={(o) => !o && setRejectTarget(null)}>
        <DialogContent className="max-w-sm rounded-2xl">
          <DialogHeader>
            <DialogTitle className="text-base font-semibold text-[#101828]">
              Reject game?
            </DialogTitle>
            <DialogDescription className="text-sm text-gray-500">
              Are you sure you want to reject{" "}
              <span className="font-medium text-[#101828]">{rejectTarget?.name}</span>? This action
              cannot be undone.
            </DialogDescription>
          </DialogHeader>
          <div className="flex gap-3 mt-2">
            <button
              onClick={() => setRejectTarget(null)}
              className="flex-1 border border-gray-200 text-sm font-medium py-2 rounded-xl hover:bg-gray-50 transition"
            >
              Cancel
            </button>
            <button
              onClick={confirmReject}
              disabled={rejectLoading}
              className="flex-1 bg-red-500 text-white text-sm font-medium py-2 rounded-xl hover:bg-red-600 transition disabled:opacity-50"
            >
              {rejectLoading ? "Rejecting..." : "Reject"}
            </button>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}
