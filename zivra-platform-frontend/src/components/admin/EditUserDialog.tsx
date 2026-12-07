import React, { useState, useEffect } from "react";
import { Pencil } from "lucide-react";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
} from "@/components/ui/dialog";
import { TaggedUser } from "@/hooks/admin/useUserManagement";
import { UpdateUserData } from "@/services/admin/UserManagementService";

interface EditUserDialogProps {
  user: TaggedUser | null;
  open: boolean;
  onClose: () => void;
  onSave: (id: string, data: UpdateUserData) => Promise<unknown>;
}

export function EditUserDialog({ user, open, onClose, onSave }: EditUserDialogProps) {
  const [form, setForm] = useState({ firstName: "", lastName: "", email: "" });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (user) {
      setForm({ firstName: user.firstName, lastName: user.lastName, email: user.email });
      setError(null);
    }
  }, [user]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setForm((prev) => ({ ...prev, [e.target.name]: e.target.value }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!user) return;
    setLoading(true);
    setError(null);
    try {
      await onSave(user.id, form);
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to save changes. Please try again.");
    } finally {
      setLoading(false);
    }
  };

  if (!user) return null;

  return (
    <Dialog open={open} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="max-w-md rounded-2xl">
        <DialogHeader>
          <div className="flex items-center gap-2">
            <Pencil size={16} className="text-[#4C45FC]" />
            <DialogTitle className="text-base font-semibold text-[#101828]">
              Editing {user.role}: {user.firstName} {user.lastName}
            </DialogTitle>
          </div>
          <DialogDescription className="text-xs text-gray-400">
            Edit the {user.role.toLowerCase()}'s information below
          </DialogDescription>
        </DialogHeader>

        {error && (
          <div className="text-sm bg-red-50 text-red-600 px-3 py-2 rounded-lg">{error}</div>
        )}

        <form onSubmit={handleSubmit} className="flex flex-col gap-4">
          <div className="flex flex-col gap-1">
            <label className="text-sm font-medium text-[#101828]">First Name</label>
            <input
              name="firstName"
              placeholder="John"
              value={form.firstName}
              onChange={handleChange}
              required
              className="border border-gray-200 rounded-lg px-3 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
            />
          </div>

          <div className="flex flex-col gap-1">
            <label className="text-sm font-medium text-[#101828]">Last Name</label>
            <input
              name="lastName"
              placeholder="Doe"
              value={form.lastName}
              onChange={handleChange}
              required
              className="border border-gray-200 rounded-lg px-3 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
            />
          </div>

          <div className="flex flex-col gap-1">
            <label className="text-sm font-medium text-[#101828]">
              {user.role} Email
            </label>
            <input
              name="email"
              type="email"
              placeholder="user@example.com"
              value={form.email}
              onChange={handleChange}
              required
              className="border border-gray-200 rounded-lg px-3 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
            />
          </div>

          <button
            type="submit"
            disabled={loading}
            className="bg-[#4C45FC] text-white text-sm font-medium py-2.5 rounded-xl hover:bg-[#3a36d1] transition disabled:opacity-50 mt-1"
          >
            {loading ? "Saving..." : "Save"}
          </button>
        </form>
      </DialogContent>
    </Dialog>
  );
}
