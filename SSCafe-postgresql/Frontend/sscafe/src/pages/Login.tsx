
import React, { useState } from "react";
import "./Login.css";

export interface LoginUser {
  token: string;
  role: string;
  username: string;
}

interface LoginProps {
  isOpen: boolean;
  onClose: () => void;
  onLogin: (user: LoginUser) => void;
}

// OLD LOCAL API URL (kept for reference)
// const API_URL = "https://localhost:5000/gatewayuser/Auth/login";

// NEW RENDER API URL
const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL ||
  "https://ss-cafemainapi.onrender.com";

const API_URL = `${API_BASE_URL}/gatewayuser/Auth/login`;

const Login: React.FC<LoginProps> = ({
  isOpen,
  onClose,
  onLogin,
}) => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const handleSubmit = async (
    e: React.FormEvent<HTMLFormElement>
  ) => {
    e.preventDefault();

    setLoading(true);
    setError("");

    try {
      const response = await fetch(API_URL, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          email,
          password,
        }),
      });

      const responseText = await response.text();

      let result: any;

      try {
        result = responseText ? JSON.parse(responseText) : {};
      } catch {
        throw new Error("Invalid response received from login API.");
      }

      console.log("Login API Response:", result);

      if (!response.ok) {
        throw new Error(
          result.message ||
            result.Message ||
            "Invalid email or password"
        );
      }

      // Read API response
      const userData = result.data ?? result.Data ?? result;

      const token = userData.token ?? userData.Token;
      const role = (
        userData.role ?? userData.Role ?? ""
      ).trim();

      const username = (
        userData.userName ??
        userData.UserName ??
        userData.username ??
        userData.Username ??
        ""
      ).trim();

      // Validate response
      if (!token) {
        throw new Error("Token not received from API.");
      }

      if (!role) {
        throw new Error("Role is empty in API response.");
      }

      if (!username) {
        throw new Error("Username is empty in API response.");
      }

      // Prepare user details
      const user: LoginUser = {
        token,
        role,
        username,
      };

      // Store login details
      localStorage.setItem("token", token);
      localStorage.setItem("role", role);
      localStorage.setItem("username", username);

      // Notify components about login changes
      window.dispatchEvent(new Event("authChanged"));

      // Send details to Navbar
      onLogin(user);

      // Clear inputs
      setEmail("");
      setPassword("");
      setError("");

    } catch (err) {
      console.error("Login Error:", err);

      setError(
        err instanceof Error
          ? err.message
          : "Something went wrong."
      );
    } finally {
      setLoading(false);
    }
  };

  if (!isOpen) return null;

  return (
    <div className="login-overlay" onClick={onClose}>
      <div
        className="login-popup"
        onClick={(e) => e.stopPropagation()}
      >
        <button
          type="button"
          className="login-close"
          onClick={onClose}
        >
          &times;
        </button>

        <div className="login-header">
          <h2>Welcome Back!</h2>
          <p>Login to SSCafe</p>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="login-input-group">
            <label>Email Address</label>

            <input
              type="email"
              placeholder="Enter your email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
            />
          </div>

          <div className="login-input-group">
            <label>Password</label>

            <input
              type="password"
              placeholder="Enter your password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
            />
          </div>

          {error && (
            <p className="login-error">{error}</p>
          )}

          <button
            type="submit"
            className="login-submit"
            disabled={loading}
          >
            {loading ? "Logging in..." : "Submit"}
          </button>
        </form>
      </div>
    </div>
  );
};

export default Login;
