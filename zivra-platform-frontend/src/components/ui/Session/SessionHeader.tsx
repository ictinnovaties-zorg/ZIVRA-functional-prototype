import React from "react";
import { Avatar } from "@/components/ui/Avatar";
import {Link} from "react-router-dom";

interface SessionHeaderProps {
  patient: { 
      id: string;
    firstName: string;
    lastName: string;
  };
}

const SessionHeader: React.FC<SessionHeaderProps> = ({ patient }) => (
    <Link
        to={`/patients/${patient.id}`}
        className="flex items-center mb-4 hover:opacity-80 transition-opacity w-fit"
    >
        <Avatar
            className="mr-4"
            firstName={patient.firstName}
            lastName={patient.lastName}
            size="lg"
        />
        <h1 className="text-lg font-bold">
            {patient.firstName} {patient.lastName}
        </h1>
    </Link>
);

export default SessionHeader;
