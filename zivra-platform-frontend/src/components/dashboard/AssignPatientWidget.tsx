import { UserRoundPlus } from "lucide-react";
import { DashboardWidgetCard } from "@/components/dashboard/DashboardWidgetCard.tsx";
import AssignPatientForm from "@/components/AssignPatientForm.tsx";

export default function AssignPatientWidget() {
    return (
        <div>
            <DashboardWidgetCard className={""}>
                <div className="flex flex-row items-center gap-2">
                    <UserRoundPlus size={22} className="text-[#4C45FC]" />
                    <h4 className="text-xl font-bold flex items-center gap-2">
                        Quick Assign Patient
                    </h4>
                </div>
                <p className="text-gray-500 text-sm mt-4 mb-4">
                    Assign a new patient directly from your dashboard
                </p>

                <p className="text-sm font-medium mb-1">
                    Patient Email
                </p>

                <AssignPatientForm layout="column" inputWidth="w-84" />

            </DashboardWidgetCard>


        </div>
    );
}