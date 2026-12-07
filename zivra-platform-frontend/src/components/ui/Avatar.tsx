import { cn } from "@/lib/utils";

interface AvatarProps {
  firstName: string;
  lastName: string;
  size?: "sm" | "md" | "lg" | "xl";
  className?: string;
}

const sizeClasses = {
  sm: "h-8 w-8 text-md",
  md: "h-10 w-10 text-xl",
  lg: "h-16 w-16 text-2xl",
  xl: "h-20 w-20 text-3xl",
};

export function getInitials(firstName?: string, lastName?: string) {
  const firstInitial = firstName?.trim()?.[0] ?? "";

  const lastWord =
      lastName?.trim()?.split(/\s+/)?.filter(Boolean)?.pop() ?? "";

  const lastInitial = lastWord[0] ?? "";

  return `${firstInitial}${lastInitial}`.toUpperCase() || "?";
}

export function Avatar({
  firstName,
  lastName,
  size = "md",
  className,
}: AvatarProps) {

  const initials = getInitials(firstName, lastName);

  return (
    <div
      className={cn(
        "flex-shrink-0 bg-purple-100 rounded-full flex items-center justify-center",
        sizeClasses[size],
        className,
      )}
    >
      <span className="text-[#4C45FC] font-semibold">{initials}</span>
    </div>
  );
}
