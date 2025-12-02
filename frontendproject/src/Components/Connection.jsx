import React, { useState } from "react";
import axios from "axios";

export default function Connection() {
  const [organization, setOrganization] = useState("");
  const [project, setProject] = useState("");
  const [pat, setPat] = useState("");
  const [azureDevOpsId, setAzureDevOpsId] = useState("");
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [results, setResults] = useState([]);

  
  const clearForm = () => {
    setOrganization("");
    setProject("");
    setPat("");
    setAzureDevOpsId("");
  };

  
  const handlePost = async () => {
    if (!organization || !project || !pat || !azureDevOpsId) {
      alert("Please fill in all fields for POST.");
      return;
    }

    setLoading(true);
    setMessage("");

    try {
      const res = await axios.post(
        `/api/AzureDevOpsConfig?pat=${encodeURIComponent(pat)}`,
        {
          AzureDevOpsId: azureDevOpsId,
          Organization: organization,
          Project: project,
        }
      );

      setMessage("Created successfully!");
      setResults([res.data]);
      clearForm(); 
    } catch (err) {
      console.error(err);
      setMessage(err.response?.data || "Error creating Azure DevOps config.");
    } finally {
      setLoading(false);
    }
  };

 
  const handleGetAll = async () => {
    setLoading(true);
    setMessage("");
    setResults([]);

    try {
      const res = await axios.get("/api/AzureDevOpsConfig");
      setResults(res.data);
      setMessage("Fetched all configs!");
    } catch (err) {
      console.error(err);
      setMessage("Error fetching configs.");
    } finally {
      setLoading(false);
    }
  };

  const handleGetById = async () => {
    if (!azureDevOpsId) {
      alert("Please enter AzureDevOpsId to fetch.");
      return;
    }

    setLoading(true);
    setMessage("");
    setResults([]);

    try {
      const res = await axios.get(
        `/api/AzureDevOpsConfig/by-azuredevopsid/${azureDevOpsId}`
      );

      if (res.data) {
        setResults([res.data]); 
        setMessage("Fetched config!");
      } else {
        setMessage("No config found for this AzureDevOpsId.");
      }
    } catch (err) {
      console.error(err);
      setMessage("Error fetching Azure DevOps config by ID.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container mt-5">
      <h2 className="text-center mb-4">Azure DevOps Connection</h2>

      <div className="col-md-6 mx-auto">
       
        <div className="mb-3">
          <label className="form-label fw-bold">AzureDevOpsId</label>
          <input
            type="text"
            className="form-control"
            placeholder="Enter Azure DevOps ID (ex: AD1001)"
            value={azureDevOpsId}
            onChange={(e) => setAzureDevOpsId(e.target.value)}
          />
        </div>

      
        <div className="mb-3">
          <label className="form-label fw-bold">Organization Name</label>
          <input
            type="text"
            className="form-control"
            placeholder="Enter organization name"
            value={organization}
            onChange={(e) => setOrganization(e.target.value)}
          />
        </div>

        
        <div className="mb-3">
          <label className="form-label fw-bold">Project Name</label>
          <input
            type="text"
            className="form-control"
            placeholder="Enter project name"
            value={project}
            onChange={(e) => setProject(e.target.value)}
          />
        </div>

       
        <div className="mb-3">
          <label className="form-label fw-bold">PAT Token</label>
          <input
            type="password"
            className="form-control"
            placeholder="Enter your PAT token"
            value={pat}
            onChange={(e) => setPat(e.target.value)}
          />
        </div>

       
        <button
          className="btn btn-primary w-100 mb-3"
          onClick={handlePost}
          disabled={loading}
        >
          {loading ? "Connecting..." : "POST Config"}
        </button>

        <hr />

        
        <button
          className="btn btn-success w-100 mb-3"
          onClick={handleGetAll}
          disabled={loading}
        >
          {loading ? "Loading..." : "GET All Configs"}
        </button>

       
        <button
          className="btn btn-info w-100 mb-3"
          onClick={handleGetById}
          disabled={loading}
        >
          {loading ? "Loading..." : "GET by AzureDevOpsId"}
        </button>

       
        {message && (
          <div
            className={`alert mt-3 ${
              message.toLowerCase().includes("error")
                ? "alert-danger"
                : "alert-success"
            }`}
          >
            {message}
          </div>
        )}

      
        {results.length > 0 && (
          <div className="mt-3">
            <h5>Results:</h5>
            {results.map((item, index) => (
              <pre key={index}>{JSON.stringify(item, null, 2)}</pre>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
