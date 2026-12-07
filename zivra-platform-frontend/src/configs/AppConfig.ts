export const config = {
  apiUrl:
    (import.meta.env.VITE_BACKEND_API_URL as string) ??
    "https://zivra-backend.azurewebsites.net/",

  endpoints: {
    auth: {
      login: "api/Auth/login",
      registerPatient: "api/Auth/register/patient",
      registerTherapist: "api/Auth/register/therapist",
      registerAdministrator: "api/Auth/register/administrator",
    },
    user: {
      getProfile: "api/User/GetProfile",
      getAllPatients: "api/user/GetAllPatients",
      getAllTherapists: "api/user/GetAllTherapists",
      updateUser: (id: string) => `api/user/UpdateUser/${id}`,
      deleteUser: (id: string) => `api/user/DeleteUser/${id}`,
    },
    patient: {
      getPatients: "api/Patient/GetPatients",
      assignPatient: "api/Patient/AssignPatient",
      deletePatient: "api/Patient/RemovePatient",
      setTreatmentStatus: (id: string) =>
        `api/Patient/${id}/SetTreatmentStatus`,
    },
    game: {
      getAllGames: "api/Game/GetAllGames",
      approveGame: "api/Game/ApproveGame",
      rejectGame: "api/Game/RejectGame",
      createGame: "api/Game/AddGame",
    },
    session: {
      getAllSessions:
        "api/TherapistSession/GetAllSessionsFromTherapistsPatients",
      getAllSessionsFromPatient:
        "api/TherapistSession/GetAllSessionsFromPatient",
      getSessionDetails: "api/TherapistSession/GetSessionFromPatient",
      getExercisesBySession: "api/TherapistSession/GetExercisesBySession",
      sendCompensationEvents:
        "api/GameSession/SubmitCompensationValuesForSession",
      addGameMetricValue: "/api/GameSession/AddGameMetricValue",
      addCompensationValue: "/api/GameSession/AddCompensationValue",
      getCompensationBySessionId: "api/GameSession/GetCompensationBySessionId",
      getCompensationDefinitions: "api/GameSession/GetCompensationDefinitions",
      deleteCompensationValue: "api/GameSession/{compensationValueId}",
      getActiveSessionState: "api/GameSession/GetActiveSessionState",
      updateCompensationValue:
        "api/GameSession/ChangeCompensationValue/{compensationValueId}",
    },
    exercise: {
      getExerciseById: "api/Exercise/GetExerciseById",
    },
    video: {
      upload: "api/v1/VideoUpload/upload",
      getVideoUrl: (sessionId: number) => `api/Video/Url/${sessionId}`,
    },
    setting: {
      patient: (id: string) => `api/Setting/patients/${id}`,
      getGlobalSettings: "api/Setting/GetGlobalSettings",
      updateGlobalSettings: "api/Setting/UpdateGlobalSettings",
      getAffectedSideDefinitions: "api/Setting/GetAffectedSideDefinitions",
    },
  },
};
