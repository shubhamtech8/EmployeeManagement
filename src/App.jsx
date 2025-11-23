import React from "react";
import { BrowserRouter as Router, Routes, Route } from "react-router-dom";
import LoginForm from "./Login";
import Dashboard from "./DashBoard"; // You'll create this next
import Excel from "./Excel.1";

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<LoginForm />} />
        <Route path="/dashboard" element={<Dashboard />} />
        <Route path="/Excel" element={<Excel />} />
      </Routes>
    </Router>
  );
}

export default App;
