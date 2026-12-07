import {cn} from "@/lib/utils.ts";
import React from "react";
import {Avatar} from "@/components/ui/Avatar.tsx";
import {Link} from "react-router-dom";

interface PatientCardProps {
    bgColor?: string;
    borderColor?: string;
    className?: string;
    children?: React.ReactNode;
    entry: PatientEntry;
    sessions?: boolean;
}

export interface PatientEntry {
    patientId: string;
    patientName: string;
    initials: string;
    sessionCount: number;
}

export const PatientCard: React.FC<PatientCardProps> = ({bgColor, borderColor, className, children, entry, sessions,}) => {
    const [hovered, setHovered] = React.useState(false);

    const opacity = hovered ? 0.2 : 0.1;

    const computedBg = bgColor
        ? `rgb(from ${bgColor} r g b / ${opacity})`
        : undefined;

    const computedBorder = borderColor
        ? `0.556px solid ${borderColor}`
        : undefined;

    return (
        <Link
            to={`/patients/${entry.patientId}`}
            className="w-full flex items-center"
            onMouseEnter={() => setHovered(true)}
            onMouseLeave={() => setHovered(false)}
        >
            <div
                className={cn(
                    "box-border flex flex-col items-start w-full h-[75px] pt-4 pl-4 gap-3 rounded-[14px] transition-colors duration-150",
                    className,
                )}
                style={{
                    background: computedBg,
                    border: computedBorder,
                }}
            >
                <div className="flex flex-row items-center w-full">
                    <Avatar
                        firstName={entry.patientName}
                        lastName={entry.patientName}
                        size="md"
                    />
                    <div className="flex flex-col ml-3 w-[112px]">
                        <p
                            className={cn("m-0 font-inter font-medium text-sm leading-5 tracking-[-0.15px] text-[#101828] whitespace-nowrap overflow-hidden text-ellipsis",)}
                        >
                            {entry.patientName}
                        </p>
                        {sessions && (
                            <p className="m-0 font-inter font-normal text-xs leading-4 text-[#727781]">
                                {entry.sessionCount} session{entry.sessionCount !== 1 ? "s" : ""}
                            </p>
                        )}
                    </div>
                    {children}
                </div>
            </div>
        </Link>
    );
};