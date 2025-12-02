import { BrowserRouter as Router, Routes, Route, Navigate, Link } from "react-router-dom";
import RiskCrud from "./Components/RiskCrud";
import IncidentsCrud from "./Components/IncidentsCrud";
import Connection from "./Components/Connection"; // ✅ NEW
import "./Components/RiskCrud.css";

function App() {
  return (
    <Router>
      <div>
        {/* Navigation bar */}
        <nav className="navbar navbar-expand-lg navbar-light bg-light p-2">
          <Link className="navbar-brand me-3" to="/risk">
            Risk Headers
          </Link>
          <Link className="navbar-brand me-3" to="/incidents">
            Incidents
          </Link>
          <Link className="navbar-brand" to="/connection">
            Connection
          </Link>
        </nav>

        {/* Routes */}
        <Routes>
          <Route path="/" element={<Navigate to="/risk" />} />
          <Route path="/risk" element={<RiskCrud />} />
          <Route path="/incidents" element={<IncidentsCrud />} />
          <Route path="/connection" element={<Connection />} /> 
        </Routes>
      </div>
    </Router>
  );
}

export default App;
