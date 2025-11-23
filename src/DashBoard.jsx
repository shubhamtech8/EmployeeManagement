import React, { useEffect, useState } from "react";
import { getEmployees, handleExcelDownload } from "./api/authService"; // your API method
import { useNavigate } from "react-router-dom";

export default function Dashboard() {
  const [employees, setEmployees] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const navigate = useNavigate();

  useEffect(() => {
    const fetchEmployees = async () => {
      try {
        const data = await getEmployees(); // call API to get employee list
        setEmployees(data.data); // assume API returns array of employees
        setLoading(false);
      } catch (err) {
        setError("Failed to fetch employees");
        setLoading(false);
      }
    };

    fetchEmployees();
  }, []);
  const handleChange = () => {
    debugger;
    navigate("/Excel");
  };

  const handleDownload = async () => {
    try {
      const data = await handleExcelDownload();
    } catch (error) {
      console.error(error);
    }
  };

  if (loading) return <p style={{ textAlign: "center" }}>Loading...</p>;
  if (error)
    return <p style={{ textAlign: "center", color: "red" }}>{error}</p>;

  return (
    <div style={{ textAlign: "center", margin: "50px" }}>
      <h1>Welcome to your Dashboard 🎉</h1>
      <p>You have successfully logged in!</p>

      <h2>Employee List</h2>
      <table
        style={{
          margin: "20px auto",
          borderCollapse: "collapse",
          width: "90%",
        }}
      >
        <thead>
          <tr>
            <th style={thStyle}>ID</th>
            <th style={thStyle}>First Name</th>
            <th style={thStyle}>Last Name</th>
            <th style={thStyle}>Email</th>
            <th style={thStyle}>Gender ID</th>
            <th style={thStyle}>Department ID</th>
            <th style={thStyle}>Date of Birth</th>
            <th style={thStyle}>Hire Date</th>
          </tr>
        </thead>
        <tbody>
          {employees.map((emp) => (
            <tr key={emp.employeeId}>
              <td style={tdStyle}>{emp.employeeId}</td>
              <td style={tdStyle}>{emp.firstName}</td>
              <td style={tdStyle}>{emp.lastName}</td>
              <td style={tdStyle}>{emp.email}</td>
              <td style={tdStyle}>{emp.genderID}</td>
              <td style={tdStyle}>{emp.departmentID}</td>
              <td style={tdStyle}>{emp.dateOfBirth}</td>
              <td style={tdStyle}>{emp.hireDate}</td>
            </tr>
          ))}
        </tbody>
      </table>
      <div style={{ gap: "10px" }}>
        <button onClick={handleChange}>Open Excel</button>
        <button
          style={{ gap: "10px", marginLeft: "10px" }}
          onClick={handleDownload}
        >
          Download Excel Sheet
        </button>
      </div>
    </div>
  );
}

// Inline styles for table
const thStyle = {
  border: "1px solid #ddd",
  padding: "8px",
  backgroundColor: "#f2f2f2",
  fontWeight: "bold",
};

const tdStyle = {
  border: "1px solid #ddd",
  padding: "8px",
};
