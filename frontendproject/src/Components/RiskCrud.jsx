
import React, { useState } from "react";
import axios from "axios";
import { FaPlus, FaTrash, FaUpload, FaBroom } from "react-icons/fa";

export default function RiskHeadersTable() {
  const [headers, setHeaders] = useState([{ name: "", children: [] }]);
  const [documentName, setDocumentName] = useState("");

 
  const handleAddRow = (parentPath = []) => {
    const newHeaders = [...headers];
    let parent = newHeaders;
    for (const index of parentPath) {
      parent = parent[index].children;
    }
    parent.push({ name: "", children: [] });
    setHeaders(newHeaders);
  };

 
  const handleChange = (path, value) => {
    const newHeaders = [...headers];
    let target = newHeaders;
    for (let i = 0; i < path.length - 1; i++) {
      target = target[path[i]].children;
    }
    target[path[path.length - 1]].name = value;
    setHeaders(newHeaders);
  };

 
  const handleRemoveRow = (path) => {
    const newHeaders = [...headers];
    let target = newHeaders;
    for (let i = 0; i < path.length - 1; i++) {
      target = target[path[i]].children;
    }
    target.splice(path[path.length - 1], 1);
    setHeaders(newHeaders);
  };


  const renderRows = (rows, parentPath = [], level = 0) => {
    return rows.map((row, index) => {
      const currentPath = [...parentPath, index];
      return (
        <React.Fragment key={currentPath.join("-")}>
          <tr>
            <td style={{ paddingLeft: `${level * 30}px` }}>
              <input
                type="text"
                className="form-control"
                value={row.name}
                onChange={(e) => handleChange(currentPath, e.target.value)}
                placeholder="Enter field name"
              />
            </td>
            <td>
              <button
                className="btn btn-success btn-sm me-1"
                onClick={() => handleAddRow(currentPath)}
                title="Add Nested Field"
              >
                <FaPlus />
              </button>
              <button
                className="btn btn-danger btn-sm"
                onClick={() => handleRemoveRow(currentPath)}
                disabled={rows.length === 1}
                title="Remove Field"
              >
                <FaTrash />
              </button>
            </td>
          </tr>
          {row.children && row.children.length > 0
            ? renderRows(row.children, currentPath, level + 1)
            : null}
        </React.Fragment>
      );
    });
  };


  const buildJson = (rows) => {
    const obj = {};
    rows.forEach((row) => {
      if (row.name.trim()) {
        obj[row.name] =
          row.children && row.children.length > 0 ? buildJson(row.children) : null;
      }
    });
    return obj;
  };

  
  const handlePublish = async () => {
    if (!documentName.trim()) {
      alert("Please enter a document name.");
      return;
    }

    const jsonData = buildJson(headers);

    try {
      const response = await axios.post("/api/risk/save", {
        documentName,
        jsonData,
      });

      alert("Headers saved successfully!");
      console.log(response.data);

     
      setHeaders([{ name: "", children: [] }]);
      setDocumentName("");
    } catch (err) {
      console.error("Error saving headers:", err);

      if (err.response && err.response.status === 409) {
        alert(err.response.data.message || "Document name already exists.");
      } else if (err.response && err.response.data?.message) {
        alert(`Error: ${err.response.data.message}`);
      } else {
        alert("An unexpected error occurred while saving headers.");
      }
    }
  };

  // Clear all fields
  const handleClear = () => {
    setHeaders([{ name: "", children: [] }]);
    setDocumentName("");
  };

  return (
    <div className="container mt-5">
      <h2 className="text-center mb-4">Risk Headers Management</h2>

   
      <div className="mb-3 row justify-content-center">
        <label className="col-sm-2 col-form-label text-end">
          Document Name:
        </label>
        <div className="col-sm-6">
          <input
            type="text"
            className="form-control"
            value={documentName}
            onChange={(e) => setDocumentName(e.target.value)}
            placeholder="Enter document name"
          />
        </div>
      </div>

      {/* Headers Table */}
      <div className="table-responsive">
        <table className="table table-striped table-bordered align-middle text-center">
          <thead className="table-dark">
            <tr>
              <th style={{ width: "80%" }}>Field Name</th>
              <th style={{ width: "20%" }}>Action</th>
            </tr>
          </thead>
          <tbody>{renderRows(headers)}</tbody>
        </table>
      </div>

      {/* Buttons */}
      <div className="d-flex justify-content-center mt-3 flex-wrap gap-2">
        <button className="btn btn-primary" onClick={() => handleAddRow()}>
          <FaPlus /> Add Field
        </button>
        <button className="btn btn-success" onClick={handlePublish}>
          <FaUpload /> Publish
        </button>
        <button className="btn btn-warning" onClick={handleClear}>
          <FaBroom /> Clear
        </button>
        {/* <button className="btn btn-info" onClick={handleCreateIncident}>
          <FaPlus /> Create Incident
        </button> */}
      </div>
    </div>
  );
}




