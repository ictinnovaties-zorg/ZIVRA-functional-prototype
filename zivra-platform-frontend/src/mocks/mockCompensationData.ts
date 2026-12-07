import { CompensationSegment } from '../utils/compensationUtils';

export const MOCK_COMPENSATIONS: CompensationSegment[] =[
// where to find the id, 2s technical design
  // Test Case 1: Standard isolated event
  { type: 'left shoulder', startTimeInSeconds: 30, endTimeInSeconds: 40 },
  
  // Test Case 2: Gap is 1 second - Merging. 
  // Because 90 - 89 = 1s (which is <= 2s), the algorithm will merge these into one big block: 60 to 112.
  { type: 'left shoulder', startTimeInSeconds: 60, endTimeInSeconds: 89 },
  { type: 'left shoulder', startTimeInSeconds: 90, endTimeInSeconds: 112 },

  // Test Case 3: Overlapping. 
  // Start 134 is before End 135. The algorithm will merge these into: 130 to 150.
  { type: 'left shoulder', startTimeInSeconds: 130, endTimeInSeconds: 135 },
  { type: 'left shoulder', startTimeInSeconds: 134, endTimeInSeconds: 150 },
  
  // Test Case 4: Gap is 4 seconds. 
  // Because 4s > 2s, this remains a separate block.
  { type: 'left shoulder', startTimeInSeconds: 158, endTimeInSeconds: 162 },
  { type: 'left shoulder', startTimeInSeconds: 166, endTimeInSeconds: 170 },
];

// In the future, the backend will send those compensation segments inside that exercises array. We can simply
// pass the data down as a prop to the BVHViewer and use the mergeCompensationSegments function to get the merged segments for visualization and playhead checking.
// like this: <BVHViewer compensation={session.exercises[0].compensations} />
// delete the mockdata file later.


// linked to this:
// //[{…}]
// 0
// : 
// exercises
// : 
// [{…}]
// game
// : 
// {id: 20, name: 'Tafelbal', publisher: 'HoloMoves', status: 1, lowReferenceValue: '10', …}
// id
// : 
// 2
// patient
// : 
// {firstName: 'Adel', lastName: 'Lante', therapistId: '7c24f7b3-ada0-43d0-b326-6b4b5086ab98', therapist: {…}, id: 'b6c1d4f4-75e8-4f9d-9435-8964620b84ea', …}
// sessionStart
// : 
// "2025-10-20T14:33:00Z"
// therapist
// : 
// {firstName: 'Definetly', lastName: 'a Therapist', id: '7c24f7b3-ada0-43d0-b326-6b4b5086ab98', userName: 'therapeut@zivra.com', normalizedUserName: 'THERAPEUT@ZIVRA.COM', …}
// [[Prototype]]
// : 
// Object
