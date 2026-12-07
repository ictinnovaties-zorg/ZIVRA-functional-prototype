import { DashboardWidgetCard } from "@/components/dashboard/DashboardWidgetCard";
import { RegisterForm } from "@/components/admin/RegisterForm";

export function RegisterTherapistForm() {
  return (
    <DashboardWidgetCard className="p-6 rounded-2xl shadow-sm w-full">
      <RegisterForm role="therapist" />
    </DashboardWidgetCard>
  );
}
