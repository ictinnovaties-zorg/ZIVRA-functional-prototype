import { toast } from "@/hooks/use-toast";
import { PatientService } from "@/services/patient/PatientService";
import { Mail } from "lucide-react";

interface AssignPatientFormProps {
    layout?: "row" | "column";
    inputWidth?: string;
}

export default function AssignPatientForm({ layout = "row", inputWidth = "w-56" }: AssignPatientFormProps) {

    const handleAssignPatient = async (email: string) => {
        const isValidEmail = (email: string) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
        if (email.length == 0) {
            toast({
                title: "Email required",
                description: "Enter a patient email to assign them.",
                variant: "warning",
            });
            return;
        } else if (!isValidEmail(email)) {
            toast({
                title: "Invalid email",
                description: "Enter a valid email address (e.g. name@domain.com).",
                variant: "warning",
            });
            return;
        }


        try {
            const result = await PatientService.assignPatientToTherapist(email);
            console.log("Assigned successfully:", result);

            if (result.success) {
                toast({
                    title: "Patient assigned succesfully",
                    description: `${email} was successfully assigned to you.`,
                    variant: "success",
                });
            } else {
                console.error("Error assigning patient:", result.message);

                toast({
                    title: "Couldn't assign patient",
                    description: result.message ?? "Could not assign patient.",
                    variant: "warning",
                });
            }
        } catch (error) {
            console.error("Error assigning patient:", error);
            toast({
                title: "Couldn't assign patient",
                description: "Please try again",
                variant: "destructive",
            });
        }
    };

    return (
        <form
            onSubmit={(e) => {
                e.preventDefault();
                const fd = new FormData(e.currentTarget);
                const email = String(fd.get("patientEmail") ?? "").trim();
                handleAssignPatient(email);

                // optional: clear the input after submit
                e.currentTarget.reset();
            }}
        >
            <div className={`flex ${layout === "column" ? "flex-col" : "flex-row"} items-center gap-3 text-sm`}>                <div className="relative w-full sm:w-auto">
                <input
                    name="patientEmail"
                    type="text"
                    placeholder="patient@example.com"
                    className={`pl-10 pr-4 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-[#4C45FC] ${inputWidth}`}
                />
                <span className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400">
                    <Mail size={16} />
                </span>
            </div>

                <button
                    type="submit"
                    className={`bg-[#4C45FC] text-white px-4 py-2 rounded-xl text-sm hover:opacity-90 disabled:opacity-50 ${layout === "column" ? "w-full" : ""}`}                >
                    Assign Patient
                </button>
            </div>
        </form>
    );
}