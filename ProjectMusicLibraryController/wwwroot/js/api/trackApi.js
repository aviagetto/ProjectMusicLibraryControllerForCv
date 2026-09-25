import {API_BASE} from "./apiConfig.js";
import {getToken} from "./authApi.js";

export async function getTracks() {
    try {
        const response = await fetch(`${API_BASE}/track`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Accept": "application/json"
            }
        });
        if (!response.ok) {
            console.log(`Error fetching tracks: ${response.status}`);
            return null;
        }
        const data = await response.json();
        if (!data || Object.keys(data).length === 0) {
            console.log(`Empty data from api: ${response.status}`);
            return null;
        }
        return data;
    } catch (error) {
        console.log("error", error.message);
    }
}

export async function getTrackById(id) {
    try {
        const response = await fetch(`${API_BASE}/track/${id}`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Accept": "application/json"
            }
        });
        if (!response.ok) {
            console.log(`Error fetching tracks: ${response.status}`);
            return null;
        }
        const data = await response.json();
        if (!data || Object.keys(data).length === 0) {
            console.log(`Empty data from api: ${response.status}`);
            return null;
        }
        return data;
    } catch (error) {
        console.log("error", error.message);
    }
}

export async function createTrack(track) {
    try {
        const response = await fetch(`${API_BASE}/track`, {
            method: "POST",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Content-type": "application/json"
            },
            body: JSON.stringify(track)
        });
        if (response.status === 403) {
            alert('You dont have permission to create');
            return null;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("create track failed!");
        }
        const data = await response.json();
        return data;
    } catch (error) {
        console.log("error", error.message);
    }
}
export async function updateTrack(id, track) {
    try {
        const response = await fetch(`${API_BASE}/track/${id}`, {
            method: "PATCH",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Content-type": "application/json"
            },
            body: JSON.stringify(track)
        });
        if (response.status === 403) {
            alert('You dont have permission to update');
            return null;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("update track failed!");
        }
        return true;
    }
    catch (error) {
        console.log("error", error.message);
    }
}
export async function deleteTrack(id) {
    try {
        const response = await fetch(`${API_BASE}/track/${id}`, {
            method: "DELETE",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
            }
        });
        if (response.status === 403) {
            alert('You dont have permission to delete');
            return null;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("delete track failed!");
        }
        return true
    }
    catch (error) {
        console.log("error", error.message);
    }
}
