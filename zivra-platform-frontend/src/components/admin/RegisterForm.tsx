import React, { useState } from "react";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { faUserPlus } from "@fortawesome/free-solid-svg-icons";
import { Eye, EyeOff } from "lucide-react";
import { RegisterService, RegisterData } from "@/services/auth/RegisterService";
import { useToast } from "@/hooks/use-toast";
import { registerSchema } from "@/utils/validation";

export interface RegisterFormProps {
  role: "patient" | "therapist" | "administrator";
  onSuccess?: () => void;
}

export function RegisterForm({ role, onSuccess }: RegisterFormProps) {
  const { toast } = useToast();
  const [form, setForm] = useState<RegisterData & { confirmPassword: string }>({
    firstName: "",
    lastName: "",
    email: "",
    password: "",
    confirmPassword: "",
  });
  const [loading, setLoading] = useState(false);
  const [feedback, setFeedback] = useState<{
    success: boolean;
    message: string;
  } | null>(null);
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirm, setShowConfirm] = useState(false);

  const label =
    role === "therapist" ? "Therapist" : role === "administrator" ? "Administrator" : "Patient";
  const emailPlaceholder =
    role === "therapist"
      ? "therapist@example.com"
      : role === "administrator"
      ? "admin@example.com"
      : "patient@example.com";

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setForm((prev) => ({ ...prev, [e.target.name]: e.target.value }));
    setFeedback(null);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    const parsed = registerSchema.safeParse(form);
    if (!parsed.success) {
      setFeedback({ success: false, message: parsed.error.issues[0].message });
      return;
    }
    setLoading(true);
    setFeedback(null);

      // eslint-disable-next-line @typescript-eslint/no-unused-vars
    const { confirmPassword: _, ...data } = form;
    const result =
      role === "therapist"
        ? await RegisterService.registerTherapist(data)
        : role === "administrator"
        ? await RegisterService.registerAdministrator(data)
        : await RegisterService.registerPatient(data);

    if (result.success) {
      toast({
        title: `${label} registered`,
        description: `${form.firstName} ${form.lastName} has been added successfully.`,
      });
      setForm({
        firstName: "",
        lastName: "",
        email: "",
        password: "",
        confirmPassword: "",
      });
      setFeedback(null);
      onSuccess?.();
    } else {
      toast({
        title: "Registration failed",
        description: result.message,
        variant: "destructive",
      });
      setFeedback(result);
    }
    setLoading(false);
  };

  return (
    <div className="flex flex-col gap-5">
      <div className="flex items-start gap-3">
        <div className="w-9 h-9 rounded-full bg-[#EEF0FF] flex items-center justify-center shrink-0">
          <FontAwesomeIcon
            icon={faUserPlus}
            className="text-[#4C45FC] text-sm"
          />
        </div>
        <div>
          <h2 className="text-base font-semibold text-[#101828]">
            Register a {label}
          </h2>
          <p className="text-xs text-gray-400 mt-0.5">
            Add a new {label.toLowerCase()} directly from your dashboard
          </p>
        </div>
      </div>

      {feedback && (
        <div
          className={`text-sm px-3 py-2 rounded-lg ${
            feedback.success
              ? "bg-green-50 text-green-700"
              : "bg-red-50 text-red-600"
          }`}
        >
          {feedback.message}
        </div>
      )}

      <form onSubmit={handleSubmit} className="flex flex-col gap-4">
        <div className="flex gap-3">
          <div className="flex flex-col gap-1 flex-1 min-w-0">
            <label className="text-sm text-[#101828] font-medium">
              First Name
            </label>
            <input
              name="firstName"
              placeholder="John"
              value={form.firstName}
              onChange={handleChange}
              required
              className="w-full border border-gray-200 rounded-lg px-3 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
            />
          </div>
          <div className="flex flex-col gap-1 flex-1 min-w-0">
            <label className="text-sm text-[#101828] font-medium">
              Last Name
            </label>
            <input
              name="lastName"
              placeholder="Doe"
              value={form.lastName}
              onChange={handleChange}
              required
              className="w-full border border-gray-200 rounded-lg px-3 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
            />
          </div>
        </div>

        <div className="flex flex-col gap-1">
          <label className="text-sm text-[#101828] font-medium">
            {label} Email
          </label>
          <input
            name="email"
            type="email"
            placeholder={emailPlaceholder}
            value={form.email}
            onChange={handleChange}
            required
            className="border border-gray-200 rounded-lg px-3 py-2.5 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
          />
        </div>

        <div className="flex flex-col gap-1">
          <label className="text-sm text-[#101828] font-medium">Password</label>
          <div className="relative">
            <input
              name="password"
              type={showPassword ? "text" : "password"}
              placeholder="Use Strong Password"
              value={form.password}
              onChange={handleChange}
              required
              className="w-full border border-gray-200 rounded-lg px-3 py-2.5 pr-10 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
            />
            <button
              type="button"
              onClick={() => setShowPassword((v) => !v)}
              className="w-7 h-7 absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-gray-600 focus:outline-none"
            >
              {showPassword ? <EyeOff size={12} /> : <Eye size={12} />}
            </button>
          </div>
        </div>

        <div className="flex flex-col gap-1">
          <label className="text-sm text-[#101828] font-medium">
            Confirm Password
          </label>
          <div className="relative">
            <input
              name="confirmPassword"
              type={showConfirm ? "text" : "password"}
              placeholder="Use Strong Password"
              value={form.confirmPassword}
              onChange={handleChange}
              required
              className="w-full border border-gray-200 rounded-lg px-3 py-2.5 pr-10 text-sm focus:outline-none focus:ring-2 focus:ring-[#4C45FC]"
            />
            <button
              type="button"
              onClick={() => setShowConfirm((v) => !v)}
              className="w-7 h-7 absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-gray-600 focus:outline-none"
            >
              {showConfirm ? <EyeOff size={12} /> : <Eye size={12} />}
            </button>
          </div>
        </div>

        <button
          type="submit"
          disabled={loading}
          className="bg-[#4C45FC] text-white text-sm font-medium py-2.5 rounded-xl hover:bg-[#3a36d1] transition disabled:opacity-50 mt-1"
        >
          {loading ? `Adding ${label}...` : `+ Add ${label}`}
        </button>
      </form>
    </div>
  );
}
