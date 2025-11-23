import axiosInstance from "./axiosInstance";

export const loginUser = async (email, password) => {
  debugger;
  try {
    const param = {
      email,
      password,
    };
    const response = await axiosInstance.post("/login/login", param);
    return response.data; // return response body
  } catch (error) {
    throw error.response ? error.response.data : error;
  }
};

export const getEmployees = async () => {
  try {
    const response = await axiosInstance.get("/Employee"); // replace with your endpoint
    return response.data; // should be an array of employee objects
  } catch (error) {
    throw error.response ? error.response.data : error;
  }
};

export const uploadEmployee = async (file) => {
  debugger;
  try {
    const response = await axiosInstance.post("Employee/EmployeeExcel", file);
    return response.data;
  } catch (error) {
    console.error(error);
  }
};
export const handleExcelDownload = async () => {
  try {
    const response = await axiosInstance.post("Employee/DownloadExcel");

    // Your API returns: { statusCode, message, data: { fileName, fileContent } }
    const result = response.data;

    if (result.statusCode === 200 && result.data) {
      const { fileName, fileContent } = result.data;

      // Create a download link
      const link = document.createElement("a");
      link.href = `data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,${fileContent}`;
      link.download = fileName;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
    } else {
      alert("Failed to generate Excel file.");
    }
  } catch (error) {
    console.error("Error downloading Excel:", error);
  }
};
