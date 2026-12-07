import { useState, useEffect } from "react";
import { HelpCircle, ArrowLeft, ArrowRight } from "lucide-react";
import {
  Dialog,
  DialogPortal,
  DialogOverlay,
} from "@/components/ui/dialog";
import * as DialogPrimitive from "@radix-ui/react-dialog";
import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";
import plugInImage from "@/assets/tutorial/plug-in-phone.png";
import positionImage from "@/assets/tutorial/plug-in-phone-camera.png";
import calibrationImage from "@/assets/tutorial/plug-in-phone-camera-2.png";
import headsetImage from "@/assets/tutorial/headset-on.png";
import logo from "@/assets/logo.svg";

const STEPS = [
  {
    title: "Plug in your phone",
    description:
        "Camera tracking may drain your battery. To ensure your session isn't interrupted, please connect your phone to a charger.",
    image: plugInImage,
  },
  {
    title: "Position your device",
    description:
        "Place your phone on a stand or a stable surface so it faces you and your body is visible from the hips up.",
    image: positionImage,
  },
  {
    title: "Start the game",
    description:
        "When the game is started, the camera calibration will automatically begin.",
    image: headsetImage,
  },
  {
    title: "Wait for calibration",
    description:
        "Hold still while you wait for the calibration to finish. You will be visually and audibly notified when calibration is completed. Once the calibration is completed, you may start your exercise.",
    image: calibrationImage,
  },
];

interface TutorialModalProps {
  open: boolean;
  onClose: () => void;
}

export function TutorialModal({ open, onClose }: TutorialModalProps) {
  const [step, setStep] = useState(0);
  const [isMobile, setIsMobile] = useState(() => window.innerWidth < 640);

  useEffect(() => {
    const handler = () => setIsMobile(window.innerWidth < 640);
    window.addEventListener("resize", handler);
    return () => window.removeEventListener("resize", handler);
  }, []);

  useEffect(() => {
    if (open) setStep(0);
  }, [open]);

  const current = STEPS[step];
  const isFirst = step === 0;
  const isLast = step === STEPS.length - 1;

  function handleNext() {
    if (isLast) {
      onClose();
    } else {
      setStep((s) => s + 1);
    }
  }

  function handleBack() {
    setStep((s) => s - 1);
  }

  if (isMobile) {
    return open ? (
      <div className="fixed inset-0 z-[70] bg-[#EEF0F8] flex flex-col">
        {/* Logo header */}
        <div className="flex flex-col items-center pt-8 pb-4 px-6">
          <img src={logo} alt="Zivra" className="h-10 mb-1" />
          <span className="text-sm text-muted-foreground">Compensation Tracking</span>
        </div>

        {/* Scrollable body */}
        <div className="flex-1 overflow-y-auto px-6 pb-4 flex flex-col gap-4">
          <p className="text-2xl font-bold leading-snug">{current.title}</p>
          <p className="text-base text-gray-600">{current.description}</p>
          <img
            src={current.image}
            alt={current.title}
            className="w-full rounded-2xl object-cover"
          />
        </div>

        {/* Sticky bottom nav */}
        <div className="px-6 pb-8 pt-4 flex items-center gap-3">
          {!isFirst && (
            <Button
              variant="outline"
              size="icon"
              onClick={handleBack}
              className="shrink-0 h-12 w-12 rounded-xl"
              aria-label="Previous step"
            >
              <ArrowLeft className="size-5" />
            </Button>
          )}
          <Button
            className="flex-1 h-12 bg-[#4F46E5] hover:bg-[#4338CA] text-white text-base rounded-xl"
            onClick={handleNext}
          >
            {isLast ? "Done" : "Next"}
            {!isLast && <ArrowRight className="size-5" />}
          </Button>
        </div>
      </div>
    ) : null;
  }

  return (
    <>
      {/* Desktop modal */}
      <Dialog open={open} onOpenChange={(v) => !v && onClose()}>
        <DialogPortal>
          <DialogOverlay />
          <DialogPrimitive.Content
            className={cn(
              "fixed left-1/2 top-1/2 z-50 -translate-x-1/2 -translate-y-1/2",
              "flex flex-col",
              "w-full max-w-md bg-white rounded-2xl p-6 shadow-xl gap-4",
              "duration-200 data-[state=open]:animate-in data-[state=closed]:animate-out",
              "data-[state=closed]:fade-out-0 data-[state=open]:fade-in-0",
              "data-[state=closed]:zoom-out-95 data-[state=open]:zoom-in-95",
              "data-[state=closed]:slide-out-to-left-1/2 data-[state=closed]:slide-out-to-top-[48%]",
              "data-[state=open]:slide-in-from-left-1/2 data-[state=open]:slide-in-from-top-[48%]"
            )}
          >
            {/* Header */}
            <div className="flex items-center gap-2">
              <div className="flex items-center justify-center w-7 h-7 rounded-full bg-[#4F46E5]">
                <HelpCircle className="size-4 text-white" />
              </div>
              <span className="font-semibold text-base">Tutorial</span>
            </div>

            {/* Image */}
            <img
              src={current.image}
              alt={current.title}
              className="w-full h-72 rounded-xl object-cover"
            />

            {/* Text */}
            <div className="flex flex-col gap-1">
              <p className="font-bold text-base">{current.title}</p>
              <p className="text-sm text-muted-foreground">{current.description}</p>
            </div>

            {/* Footer */}
            <div className="flex items-center gap-3 mt-1">
              {!isFirst && (
                <Button
                  variant="outline"
                  size="icon"
                  onClick={handleBack}
                  className="shrink-0"
                  aria-label="Previous step"
                >
                  <ArrowLeft className="size-4" />
                </Button>
              )}
              <Button
                className="flex-1 bg-[#4F46E5] hover:bg-[#4338CA] text-white"
                onClick={handleNext}
              >
                {isLast ? "Done" : "Next"}
                {!isLast && <ArrowRight className="size-4" />}
              </Button>
            </div>
          </DialogPrimitive.Content>
        </DialogPortal>
      </Dialog>

    </>
  );
}
