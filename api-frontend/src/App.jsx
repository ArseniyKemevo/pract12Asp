import { useState } from "react";
import "./App.css";

const API_URL = "http://localhost:5111";

export default function App() {
  const [mode, setMode] = useState("login");
  const [username, setUsername] = useState("customer1");
  const [password, setPassword] = useState("User123!");
  const [token, setToken] = useState(() => localStorage.getItem("jwt_token") || "");
  const [user, setUser] = useState(() => {
    const saved = localStorage.getItem("jwt_user");
    return saved ? JSON.parse(saved) : null;
  });

  const [orderId, setOrderId] = useState("1");
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);

  const callApi = async (method, path, { body = null, useAuth = true } = {}) => {
    setLoading(true);
    try {
      const headers = {};
      if (body !== null) headers["Content-Type"] = "application/json";
      if (useAuth && token) headers["Authorization"] = `Bearer ${token}`;

      const res = await fetch(`${API_URL}${path}`, {
        method,
        headers,
        body: body !== null ? JSON.stringify(body) : undefined,
      });

      const text = await res.text();
      let data = text;
      try {
        data = text ? JSON.parse(text) : "(empty body)";
      } catch {
        // leave as text
      }

      setResult({
        ok: res.ok,
        status: `${res.status} ${res.statusText}`,
        endpoint: `${method} ${path}`,
        data,
      });
      return { res, data };
    } catch (err) {
      setResult({
        ok: false,
        status: "CORS / NETWORK ERROR",
        endpoint: `${method} ${path}`,
        data: `Запрос с origin ${window.location.origin} заблокирован браузером (${err.message}). Проверь Cors:AllowedOrigins в appsettings.json или запуск сервера ${API_URL}.`,
      });
      return null;
    } finally {
      setLoading(false);
    }
  };

  const handleAuth = async (e) => {
    e.preventDefault();
    const path = mode === "login" ? "/api/auth/login" : "/api/auth/register";
    const out = await callApi("POST", path, {
      body: { username, password },
      useAuth: false,
    });

    if (out?.res.ok && out.data?.accessToken) {
      localStorage.setItem("jwt_token", out.data.accessToken);
      const userInfo = {
        userId: out.data.userId,
        username: out.data.username,
        role: out.data.role,
      };
      localStorage.setItem("jwt_user", JSON.stringify(userInfo));
      setToken(out.data.accessToken);
      setUser(userInfo);
    }
  };

  const logout = () => {
    localStorage.removeItem("jwt_token");
    localStorage.removeItem("jwt_user");
    setToken("");
    setUser(null);
    setResult(null);
  };

  const testRateLimit = async () => {
    setLoading(true);
    const statuses = [];
    for (let i = 1; i <= 6; i++) {
      try {
        const res = await fetch(`${API_URL}/api/auth/login`, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ username: "wrong", password: "wrong" }),
        });
        statuses.push(`#${i}: HTTP ${res.status}`);
      } catch (err) {
        statuses.push(`#${i}: CORS/Network error (${err.message})`);
        break;
      }
    }
    setResult({
      ok: false,
      status: "RATE LIMIT TEST (6x)",
      endpoint: "POST /api/auth/login",
      data: statuses,
    });
    setLoading(false);
  };

  return (
    <div className="wrap">
      <div className="header-line">
        <strong>ApiPracticWork Test Client</strong> | Origin: {window.location.origin} → API: {API_URL}
      </div>

      <fieldset>
        <legend>Auth ({mode})</legend>
        <div className="row">
          <button type="button" onClick={() => { setUsername("admin"); setPassword("Admin123!"); }}>
            admin
          </button>
          <button type="button" onClick={() => { setUsername("customer1"); setPassword("User123!"); }}>
            customer1
          </button>
          <button type="button" onClick={() => { setUsername("customer2"); setPassword("User123!"); }}>
            customer2
          </button>
          <button type="button" onClick={() => setMode(mode === "login" ? "register" : "login")}>
            Режим: {mode === "login" ? "Вход (перекл. на регистрацию)" : "Регистрация (перекл. на вход)"}
          </button>
        </div>

        <form className="row" onSubmit={handleAuth}>
          <input
            placeholder="Username"
            value={username}
            onChange={(e) => setUsername(e.target.value)}
            required
          />
          <input
            type="password"
            placeholder="Password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />
          <button type="submit" disabled={loading}>
            {mode === "login" ? "Login" : "Register"}
          </button>
        </form>

        <div className="status-line">
          {user ? (
            <>
              <span>
                User: <b>{user.username}</b> | Id: {user.userId} | Role: <b>{user.role}</b>
              </span>
              <button type="button" onClick={logout}>Logout</button>
            </>
          ) : (
            <span>Токен отсутствует (не авторизован)</span>
          )}
        </div>
      </fieldset>

      <fieldset>
        <legend>Endpoints & Role Policies</legend>
        <div className="row">
          <button disabled={loading} onClick={() => callApi("GET", "/api/products", { useAuth: false })}>
            GET /api/products (Public)
          </button>
          <button disabled={loading} onClick={() => callApi("GET", "/api/auth/me", { useAuth: true })}>
            GET /api/auth/me (Auth)
          </button>
          <button disabled={loading} onClick={() => callApi("GET", "/api/users", { useAuth: true })}>
            GET /api/users (AdminOnly)
          </button>
          <button disabled={loading} onClick={() => callApi("GET", "/api/orders/my", { useAuth: true })}>
            GET /api/orders/my (My Orders)
          </button>
          <button disabled={loading} onClick={() => callApi("GET", "/api/orders", { useAuth: true })}>
            GET /api/orders (AdminOnly)
          </button>
        </div>
      </fieldset>

      <fieldset>
        <legend>Resource-Based Policy (OrderOwnerOrAdmin)</legend>
        <div className="row">
          <label>
            Order ID:{" "}
            <input
              type="number"
              min="1"
              value={orderId}
              onChange={(e) => setOrderId(e.target.value)}
              style={{ width: "70px" }}
            />
          </label>
          <button disabled={loading} onClick={() => callApi("GET", `/api/orders/${orderId}`, { useAuth: true })}>
            GET /api/orders/{orderId}
          </button>
          <button disabled={loading} onClick={() => callApi("DELETE", `/api/orders/${orderId}`, { useAuth: true })}>
            DELETE /api/orders/{orderId}
          </button>
        </div>
      </fieldset>

      <fieldset>
        <legend>Rate Limiting</legend>
        <div className="row">
          <button disabled={loading} onClick={testRateLimit}>
            POST /api/auth/login x6 (→ 429)
          </button>
        </div>
      </fieldset>

      <fieldset className={result ? (result.ok ? "ok" : "err") : ""}>
        <legend>
          Response {result ? `— ${result.endpoint} → ${result.status}` : ""}
        </legend>
        <pre>
          {result
            ? typeof result.data === "string"
              ? result.data
              : JSON.stringify(result.data, null, 2)
            : "Нет данных"}
        </pre>
      </fieldset>
    </div>
  );
}