import { useState } from "react";
import { uploadEmployee } from "./api/authService";
export default function Excel() {
  const [file, setFile] = useState(null);

  const handleFileChange = (e) => {
    setFile(e.target.files[0]);
  };

  const handleUpload = async () => {
    debugger;
    const formData = new FormData();

    formData.append("file", file);
    try {
      const Data = await uploadEmployee(formData);
    } catch (error) {
      console.error(error);
    }
  };
  return (
    <>
      <h3>Upload Employee Excel</h3>
      <input type="file" accept=".xlsx, .xls" onChange={handleFileChange} />
      <button onClick={handleUpload}>Upload</button>
    </>
  );
}
