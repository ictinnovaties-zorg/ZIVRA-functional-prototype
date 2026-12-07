import { DashboardWidgetCard } from "@/components/dashboard/DashboardWidgetCard";
import { RegisterForm } from "@/components/admin/RegisterForm";

export function RegisterPatientForm() {
  return (
    <DashboardWidgetCard className="p-6 rounded-2xl shadow-sm w-full">
      <RegisterForm role="patient" />
    </DashboardWidgetCard>
  );
}
