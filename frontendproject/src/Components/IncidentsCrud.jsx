
import React, { useState } from "react";
import axios from "axios";

export default function RiskPublisher() {
  const [azureDevOpsId, setAzureDevOpsId] = useState("");
  const [riskName, setRiskName] = useState("");
  const [tasks, setTasks] = useState([{ action: "", severity: "Medium", date: "", assignedTo: "" }]);
  const [loading, setLoading] = useState(false);

  const severityOptions = ["Critical", "High", "Medium", "Low"];

 
  const addTask = () => setTasks([...tasks, { action: "", severity: "Medium", date: "", assignedTo: "" }]);

  const deleteTask = (index) => {
    if (tasks.length === 1) return;
    setTasks(tasks.filter((_, i) => i !== index));
  };

  const handleTaskChange = (index, field, value) => {
    const updated = [...tasks];
    updated[index][field] = value;
    setTasks(updated);
  };


  const handlePublish = async () => {
    if (!azureDevOpsId.trim()) {
      alert("Please enter Azure DevOps ID.");
      return;
    }

    if (!riskName.trim()) {
      alert("Please enter a Risk Name.");
      return;
    }

    const invalidTasks = tasks.filter(t => !t.action.trim() || !t.severity || !t.assignedTo.trim());
    if (invalidTasks.length > 0) {
      alert("Please fill out all fields for every task.");
      return;
    }

    setLoading(true);
    try {
      const payload = {
        AzureDevOpsId: azureDevOpsId,
        RiskName: riskName,
        Tasks: tasks.map(t => ({
          Action: t.action,
          Severity: t.severity.toLowerCase(), 
          Date: t.date,
          AssignedTo: t.assignedTo
        }))
      };

      await axios.post("/api/incidents/publish", payload);
      alert("✅ Risk and tasks created successfully in Azure DevOps!");

      // Reset form
      setAzureDevOpsId("");
      setRiskName("");
      setTasks([{ action: "", severity: "Medium", date: "", assignedTo: "" }]);
    } catch (err) {
      const msg = err.response?.data?.message || err.message;
      alert("❌ Failed: " + msg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container mt-5">
      <div className="card shadow">
        <div className="card-header bg-primary text-white text-center">
          <h2>Risk Management - Azure DevOps Integration</h2>
        </div>
        <div className="card-body">
        
          <div className="mb-4">
            <label className="form-label fw-bold">AzureDevOpsId *</label>
            <input
              type="text"
              className="form-control"
              placeholder="Enter Azure DevOps ID (ex: AD1001)"
              value={azureDevOpsId}
              onChange={(e) => setAzureDevOpsId(e.target.value)}
            />
          </div>

          
          <div className="mb-4">
            <label className="form-label fw-bold">Risk Name (User Story Title) *</label>
            <input
              type="text"
              className="form-control form-control-lg"
              placeholder="Describe the risk..."
              value={riskName}
              onChange={(e) => setRiskName(e.target.value)}
            />
          </div>

          
          <div className="mb-4">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h4>Mitigation Tasks</h4>
              <button className="btn btn-success" onClick={addTask}>+ Add Task</button>
            </div>

            <div className="row">
              {tasks.map((task, index) => (
                <div key={index} className="col-md-6 col-lg-4 mb-3">
                  <div className="card h-100 border-primary">
                    <div className="card-header bg-light d-flex justify-content-between align-items-center">
                      <strong>Task {index + 1}</strong>
                      <button
                        className="btn btn-danger btn-sm"
                        onClick={() => deleteTask(index)}
                        disabled={tasks.length === 1}
                      >✕</button>
                    </div>
                    <div className="card-body">
                      <div className="mb-3">
                        <label className="form-label small fw-bold">Action *</label>
                        <input
                          type="text"
                          className="form-control"
                          placeholder="What needs to be done?"
                          value={task.action}
                          onChange={(e) => handleTaskChange(index, "action", e.target.value)}
                        />
                      </div>

                      <div className="mb-3">
                        <label className="form-label small fw-bold">Severity *</label>
                        <select
                          className="form-select"
                          value={task.severity}
                          onChange={(e) => handleTaskChange(index, "severity", e.target.value)}
                        >
                          {severityOptions.map(s => <option key={s}>{s}</option>)}
                        </select>
                      </div>

                      <div className="mb-3">
                        <label className="form-label small fw-bold">Resolve / Action Date</label>
                        <input
                          type="date"
                          className="form-control"
                          value={task.date}
                          onChange={(e) => handleTaskChange(index, "date", e.target.value)}
                        />
                      </div>

                      <div className="mb-3">
                        <label className="form-label small fw-bold">Assigned To (Email) *</label>
                        <input
                          type="email"
                          className="form-control"
                          placeholder="user@company.com"
                          value={task.assignedTo}
                          onChange={(e) => handleTaskChange(index, "assignedTo", e.target.value)}
                        />
                      </div>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="d-flex justify-content-end mt-4">
            <button className="btn btn-primary btn-lg px-5" onClick={handlePublish} disabled={loading}>
              {loading ? (
                <>
                  <span className="spinner-border spinner-border-sm me-2"></span>
                  Creating in Azure DevOps...
                </>
              ) : (
                "📋 Publish to Azure DevOps"
              )}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
