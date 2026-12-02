import { Navigate, useParams } from "react-router-dom";
import { useChat } from "../context/UserContext";

function ProtectedRoute({ children }) {
  const { user } = useChat();
  const { username } = useParams();

  if (!user) return <Navigate to="/login" replace />;
  if (user.username !== username)
    return <Navigate to={`/dashboard/${user.username}`} replace />;

  return children;
}

export default ProtectedRoute;