import React from "react";
import {cn} from "@/lib/utils.ts";

interface DashboardWidgetCardProps {
    children: React.ReactNode;
    width?: number | string;
    className?: string;
    style?: React.CSSProperties;
}

export const DashboardWidgetCard: React.FC<DashboardWidgetCardProps> = ({children, width, className,}) => {
    return (
        <div
            className={cn("box-border flex flex-col items-start p-[25px] bg-white border border-[#E5E7EB] rounded-[14px] shadow",
                className
            )}
            style={{
                ...(width !== undefined ? { width } : {}),
            }}
        >
            {children}
        </div>
    );
};