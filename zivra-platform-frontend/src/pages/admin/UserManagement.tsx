import { useState } from "react";
import { Mail, SquarePen, Trash2, Search } from "lucide-react";
import { DashboardWidgetCard } from "@/components/dashboard/DashboardWidgetCard";
import { Avatar } from "@/components/ui/Avatar";
import { EditUserDialog } from "@/components/admin/EditUserDialog";
import { RegisterUserDialog } from "@/components/admin/RegisterUserDialog";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
} from "@/components/ui/dialog";
import {
  useUserManagement,
  UserTab,
  TaggedUser,
} from "@/hooks/admin/useUserManagement";
import { useToast } from "@/hooks/use-toast";

const TABS: { key: UserTab; label: string }[] = [
  { key: "all", label: "All Users" },
  { key: "therapist", label: "Therapist" },
  { key: "patient", label: "Patient" },
];

const ROLE_BADGE: Record<TaggedUser["role"], string> = {
  Therapist: "bg-[#EEF0FF] text-[#4C45FC]",
  Patient: "bg-green-50 text-green-700",
};

const TABLE_TITLE: Record<UserTab, string> = {
  therapist: "Therapists",
  patient: "Patients",
  all: "All Users",
};

const ADD_LABEL: Record<UserTab, string> = {
  therapist: "+ Add Therapist",
  patient: "+ Add Patient",
  all: "+ Add User",
};

export default function UserManagement() {
  const {
    tab,
    setTab,
    users,
    loading,
    error,
    refreshUsers,
    handleDelete,
    handleUpdate,
  } = useUserManagement();
  const { toast } = useToast();

  const [search, setSearch] = useState("");
  const [editUser, setEditUser] = useState<TaggedUser | null>(null);
  const [registerRole, setRegisterRole] = useState<
    "therapist" | "patient" | "administrator" | null
  >(null);
  const [deleteTarget, setDeleteTarget] = useState<TaggedUser | null>(null);
  const [deleteLoading, setDeleteLoading] = useState(false);

  const filtered = users.filter((u) => {
    const q = search.toLowerCase();
    return (
      u.firstName.toLowerCase().includes(q) ||
      u.lastName.toLowerCase().includes(q) ||
      u.email.toLowerCase().includes(q)
    );
  });

  const handleAddClick = () => {
    setRegisterRole(tab === "all" ? "therapist" : tab);
  };

  const confirmDelete = async () => {
    if (!deleteTarget) return;
    setDeleteLoading(true);
    const result = await handleDelete(deleteTarget.id);
    if (result.success) {
      toast({
        title: "User deleted",
        description: `${deleteTarget.firstName} ${deleteTarget.lastName} has been removed.`,
      });
      setDeleteTarget(null);
    } else {
      toast({
        title: "Delete failed",
        description: result.message,
        variant: "destructive",
      });
    }
    setDeleteLoading(false);
  };

  const handleSave = async (
    id: string,
    data: Parameters<typeof handleUpdate>[1],
  ) => {
    const result = await handleUpdate(id, data);
    if (result.success) {
      toast({
        title: "User updated",
        description: "Changes have been saved successfully.",
      });
    } else {
      throw new Error(result.message);
    }
  };

  return (
    <div className="p-6 flex flex-col gap-6">
      {/* Page header */}
      <div className="flex items-start justify-between">
        <div>
          <h1 className="text-2xl font-bold text-[#101828]">User Management</h1>
          <p className="text-sm text-gray-400 mt-1">
            Manage therapists, patients, and administrator accounts
          </p>
        </div>
        <button
          onClick={() => setRegisterRole("administrator")}
          className="bg-[#4C45FC] text-white text-sm font-medium px-4 py-2 rounded-xl hover:bg-[#3a36d1] transition shrink-0"
        >
          + Add Administrator
        </button>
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
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-semibold text-[#101828]">
            {TABLE_TITLE[tab]}
          </h2>
          {tab !== "all" && (
            <button
              onClick={handleAddClick}
              className="bg-[#4C45FC] text-white text-sm font-medium px-4 py-2 rounded-xl hover:bg-[#3a36d1] transition"
            >
              {ADD_LABEL[tab]}
            </button>
          )}
        </div>

        {/* Search */}
        <div className="relative w-[400px]">
          <Search
            size={14}
            className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400"
          />
          <input
            placeholder="Search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="w-full border border-gray-200 rounded-lg pl-9 pr-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
          />
        </div>

        {/* Error */}
        {error && (
          <div className="text-sm text-red-600 bg-red-50 px-3 py-2 rounded-lg">
            {error}
          </div>
        )}

        {/* Table */}
        <div className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-gray-100">
                <th className="text-left text-xs font-medium text-gray-400 uppercase tracking-wide py-3 pr-4">
                  Name ↑
                </th>
                <th className="text-left text-xs font-medium text-gray-400 uppercase tracking-wide py-3 pr-4">
                  Contact Information
                </th>
                <th className="text-left text-xs font-medium text-gray-400 uppercase tracking-wide py-3 pr-4">
                  Role
                </th>
                <th className="text-right text-xs font-medium text-gray-400 uppercase tracking-wide py-3">
                  Actions
                </th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr>
                  <td colSpan={4} className="text-center text-gray-400 py-10">
                    Loading...
                  </td>
                </tr>
              ) : filtered.length === 0 ? (
                <tr>
                  <td colSpan={4} className="text-center text-gray-400 py-10">
                    No users found.
                  </td>
                </tr>
              ) : (
                filtered.map((user) => (
                  <tr
                    key={user.id}
                    className="border-b border-gray-100 hover:bg-gray-50"
                  >
                    <td className="py-3 pr-4">
                      <div className="flex items-center gap-3">
                        <Avatar
                          firstName={user.firstName}
                          lastName={user.lastName}
                          size="sm"
                        />
                        <span className="font-medium text-[#101828]">
                          {user.firstName} {user.lastName}
                        </span>
                      </div>
                    </td>
                    <td className="py-3 pr-4">
                      <div className="flex items-center gap-2 text-[#4C45FC]">
                        <Mail size={13} />
                        <span>{user.email}</span>
                      </div>
                    </td>
                    <td className="py-3 pr-4">
                      <span
                        className={`inline-block text-xs font-medium px-2.5 py-1 rounded-full ${ROLE_BADGE[user.role]}`}
                      >
                        {user.role}
                      </span>
                    </td>
                    <td className="py-3">
                      <div className="flex items-center justify-end gap-2">
                        <button
                          onClick={() => setEditUser(user)}
                          className="w-7 h-7 p-1 flex items-center justify-center rounded-md border border-gray-200 text-gray-500 hover:bg-gray-100 transition"
                        >
                          <SquarePen size={12} />
                        </button>
                        <button
                          onClick={() => setDeleteTarget(user)}
                          className="w-7 h-7 p-1 flex items-center justify-center rounded-md border border-red-200 text-red-500 hover:bg-red-50 transition"
                        >
                          <Trash2 size={12} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </DashboardWidgetCard>

      {/* Edit dialog */}
      <EditUserDialog
        user={editUser}
        open={!!editUser}
        onClose={() => setEditUser(null)}
        onSave={handleSave}
      />

      {/* Register dialog */}
      {registerRole && (
        <RegisterUserDialog
          role={registerRole}
          open={!!registerRole}
          onClose={() => setRegisterRole(null)}
          onSuccess={refreshUsers}
        />
      )}

      {/* Delete confirmation dialog */}
      <Dialog
        open={!!deleteTarget}
        onOpenChange={(o) => !o && setDeleteTarget(null)}
      >
        <DialogContent className="max-w-sm rounded-2xl">
          <DialogHeader>
            <DialogTitle className="text-base font-semibold text-[#101828]">
              Delete user?
            </DialogTitle>
            <DialogDescription className="text-sm text-gray-500">
              Are you sure you want to delete{" "}
              <span className="font-medium text-[#101828]">
                {deleteTarget?.firstName} {deleteTarget?.lastName}
              </span>
              ? This action cannot be undone.
            </DialogDescription>
          </DialogHeader>
          <div className="flex gap-3 mt-2">
            <button
              onClick={() => setDeleteTarget(null)}
              className="flex-1 border border-gray-200 text-sm font-medium py-2 rounded-xl hover:bg-gray-50 transition"
            >
              Cancel
            </button>
            <button
              onClick={confirmDelete}
              disabled={deleteLoading}
              className="flex-1 bg-red-500 text-white text-sm font-medium py-2 rounded-xl hover:bg-red-600 transition disabled:opacity-50"
            >
              {deleteLoading ? "Deleting..." : "Delete"}
            </button>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}
