import { CameraOff } from "lucide-react";

type StopCameraSessionButtonProps = {
  onClick: () => void | Promise<void>;
  disabled?: boolean;
};

export function StopCameraSessionButton({
  onClick,
  disabled,
}: StopCameraSessionButtonProps) {
  return (
    <div className="fixed inset-x-0 bottom-20 z-[60] flex justify-center px-4 pb-[max(0.75rem,env(safe-area-inset-bottom))] md:bottom-8 md:px-6">
      <button
        type="button"
        data-testid="stop-camera-session"
        onClick={onClick}
        disabled={disabled}
        className="flex w-full max-w-md items-center justify-center gap-3 rounded-xl bg-[#BB0000] px-4 py-3 text-sm font-medium text-white shadow-lg hover:opacity-90 disabled:opacity-50"
      >
        Stop camera session
        <CameraOff className="size-4 shrink-0" aria-hidden />
      </button>
    </div>
  );
}
