import { Button } from "@/components/ui/button";

const FeedbackForm = () => (
  <div className="w-full bg-white border border-gray-300 z-50 p-4 rounded-xl mt-4">

    <label className="block text-lg font-semibold mb-2 text-black">Feedback</label>
    <textarea
      className="w-full p-3 border border-gray-300 rounded-xl h-24 bg-white text-black focus:outline-none focus:ring-2 focus:ring-[#4C45FC] focus:border-[#4C45FC] transition-all"
      placeholder="Write your feedback..."
    ></textarea>
    <Button className="w-full bg-[#4C45FC] hover:bg-[#4C45FC]/90 text-white p-3 rounded-xl mt-3 transition-all">Send</Button>
  </div>
);

export default FeedbackForm;
