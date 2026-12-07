import { Dialog, DialogContent } from "@/components/ui/dialog";
import { RegisterForm } from "@/components/admin/RegisterForm";

interface RegisterUserDialogProps {
  role: "patient" | "therapist" | "administrator";
  open: boolean;
  onClose: () => void;
  onSuccess: () => void;
}

export function RegisterUserDialog({ role, open, onClose, onSuccess }: RegisterUserDialogProps) {
  const handleSuccess = () => {
    onSuccess();
    onClose();
  };

  return (
    <Dialog open={open} onOpenChange={(o) => !o && onClose()}>
      <DialogContent className="max-w-md rounded-2xl">
        <RegisterForm role={role} onSuccess={handleSuccess} />
      </DialogContent>
    </Dialog>
  );
}
