import {
  Tooltip,
  TooltipContent,
  TooltipTrigger,
} from "@radix-ui/react-tooltip";

export default function PatientDetailDiagramLegend() {
  return (
    <div
      className="bg-white rounded-lg shadow p-8 flex-1 min-h-[120px]"
      aria-labelledby="legend-title"
    >
      <h2 id="legend-title" className="text-2xl">
        <strong>Legend</strong>
      </h2>

      <div className="pt-3">
        <div className="mb-2 flex items-center gap-2">
          <h3 className="text-xl font-bold">Compensation level</h3>

          <Tooltip>
            <TooltipTrigger asChild>
              <button
                type="button"
                className="inline-flex h-5 w-5 items-center justify-center rounded-full border border-gray-300 text-xs font-bold text-gray-700 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-blue-500"
                aria-label="Compensation level help"
              >
                ?
              </button>
            </TooltipTrigger>

            <TooltipContent
              side="top"
              align="center"
              className="max-w-[290px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
            >
              <div className="font-medium">Compensation level</div>
              <div className="mt-1 text-white/80">
                How much the patient relied on compensatory movements during the
                exercise.
              </div>
            </TooltipContent>
          </Tooltip>
        </div>

        <ul className="space-y-1">
          <li className="flex items-center">
            <span
              aria-hidden="true"
              className="mr-2 inline-block h-6 w-6 bg-traffic-red rounded-sm"
            />
            High compensation
          </li>
          <li className="flex items-center">
            <span
              aria-hidden="true"
              className="mr-2 inline-block h-6 w-6 bg-traffic-yellow rounded-sm"
            />
            Some compensation
          </li>
          <li className="flex items-center">
            <span
              aria-hidden="true"
              className="mr-2 inline-block h-6 w-6 bg-traffic-green rounded-sm"
            />
            No compensation
          </li>
          <li className="flex items-center">
            <span
              aria-hidden="true"
              className="mr-2 inline-block h-6 w-6 bg-traffic-gray rounded-sm"
            />
            No compensation data available
          </li>
        </ul>
      </div>

      <div className="pt-8">
        <div className="mb-2 flex items-center gap-2">
          <h3 className="text-xl font-bold">Sessions</h3>

          <Tooltip>
            <TooltipTrigger asChild>
              <button
                type="button"
                className="inline-flex h-5 w-5 items-center justify-center rounded-full border border-gray-300 text-xs font-bold text-gray-700 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-blue-500"
                aria-label="Compensation level help"
              >
                ?
              </button>
            </TooltipTrigger>

            <TooltipContent
              side="top"
              align="center"
              className="max-w-[240px] rounded-md bg-gray-900 px-3 py-2 text-xs leading-snug text-white shadow-lg"
            >
              <div className="font-medium">Sessions</div>
              <div className="mt-1 text-white/80">
                Session labels indicate which session of the week the data is
                from.
              </div>
            </TooltipContent>
          </Tooltip>
        </div>
        <p className="p-0.5">S1 = Session 1</p>
        <p className="p-0.5">S2 = Session 2</p>
        <p className="p-0.5">S3 = Session 3</p>
        <p className="text-gray-400">(etc...)</p>
      </div>
    </div>
  );
}
