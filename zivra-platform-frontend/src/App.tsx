import { Routes, Route, Navigate } from "react-router";
import { useState, useEffect } from "react";
import Layout from "@/app/layout";
import Home from "@/pages/Home";
import Inbox from "@/pages/Inbox";
import Patients from "@/pages/Patients";
import Calendar from "@/pages/Calendar";
import { Games } from "@/pages/Games";
import Stats from "@/pages/Stats";
import Profile from "@/pages/Profile";
import Settings from "@/pages/Settings";
import Session from "@/pages/Session";
import CameraTracking from "@/pages/CameraTracking";
import Login from "@/pages/auth/Login";
import PatientDetail from "@/pages/PatientDetails/PatientDetail";
import NotFound from "@/pages/NotFound";
import AdminDashboard from "@/pages/admin/AdminDashboard";
import UserManagement from "@/pages/admin/UserManagement";
import GameManagement from "@/pages/admin/GameManagement";
import { getUserRole } from "@/services/auth/UserService";
import { usePendingRecordingUploads } from "@/hooks/recording/usePendingRecordingUploads";

function AdminRoute({ children }: { children: React.ReactNode }) {
  return getUserRole() === "Administrator" ? <>{children}</> : <Navigate to="/" />;
}

function App() {
  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [loading, setLoading] = useState(true);
  const token = localStorage.getItem("token");
  useEffect(() => {
    if (token) {
      setIsLoggedIn(true);
    }
    setLoading(false);
  }, [token]);

  usePendingRecordingUploads();

  if (loading) {
    return (
      <div className="flex justify-center items-center h-screen">
        Loading...
      </div>
    );
  }

  return (
    <Routes>
      {/* Public route for login */}
      <Route
        path="/login"
        element={<Login onLogin={() => setIsLoggedIn(true)} />}
      />

      {/* Protected routes - only accessible with valid token */}
      {isLoggedIn ? (
        <Route path="/" element={<Layout />}>
          <Route index element={<Home />} />
          <Route path="inbox" element={<Inbox />} />
          <Route path="patients" element={<Patients />} />
          <Route path="calendar" element={<Calendar />} />
          <Route path="games" element={<Games />} />
          <Route path="/session/:id" element={<Session />} />
          <Route path="stats" element={<Stats />} />
          <Route path="profile" element={<Profile />} />
          <Route path="settings" element={<Settings />} />
          <Route path="camera-tracking" element={<CameraTracking />} />
          <Route path="patients/:id" element={<PatientDetail />} />
          <Route path="admin" element={<AdminRoute><AdminDashboard /></AdminRoute>} />
          <Route path="admin/users" element={<AdminRoute><UserManagement /></AdminRoute>} />
          <Route path="admin/games" element={<AdminRoute><GameManagement /></AdminRoute>} />
          <Route path="*" element={<NotFound />} /> {/* 404 route */}
        </Route>
      ) : (
        /* Redirect to login if not authenticated */
        <Route path="*" element={<Navigate to="/login" />} />
      )}
    </Routes>
  );
}

export default App;
