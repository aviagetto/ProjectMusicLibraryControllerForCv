import { API_BASE } from "./apiConfig.js";

export async function login(username, password) {
    const userData = { username, password };
    try {
        const response = await fetch(`${API_BASE}/auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(userData)
        });
        if (response.status === 401) {
            return { ok: false, message: "Wrong username or password" };
        }

        if (!response.ok) {
            return { ok: false, message: "Could not sign in. Please try again later." };
        }

        const data = await response.json();
        localStorage.setItem("authToken", data.token);
        return { ok: true };
    } catch (error) {
        return { ok: false, message: "Unable to connect to the server." };
    }
}
export function getToken() {
    return localStorage.getItem("authToken");
}
export function getCurrentUser() {
    const token = getToken();

    if (!token) {
        return null;
    }

    try {
        const payload = JSON.parse(
            atob(
                token
                    .split(".")[1]
                    .replace(/-/g, "+")
                    .replace(/_/g, "/")
            )
        );

        return {
            username: payload[
                "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"
                ],
            role: payload[
                "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
                ]
        };
    } catch (error) {
        console.log("Invalid token:", error);
        return null;
    }
}export async function register(username, password) {
    const userData = { username, password };

    try {
        const response = await fetch(`${API_BASE}/auth/register`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(userData)
        });

        if (response.ok) {
            return true;
        }

        throw new Error("registration failed!");
    } catch (error) {
        console.log("error", error.message);
        return false;
    }
}
export function logout() {
    localStorage.removeItem("authToken");
}
