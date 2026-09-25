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
            return [];
        }
        const data = await response.json();
        if (!data || Object.keys(data).length === 0) {
            return [];
        }
        if (!data || Object.keys(data).length === 0) {
            return [];
        }
        return data;
    } catch (error) {
        console.log("error", error.message);
        return [];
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
        return null;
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
        if (response.status === 401) {
            alert("You are not authorized to create track.");
            return false;
        }
        if (response.status === 403) {
            alert('You dont have permission to create');
            return false;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            return false;
        }
        return await response.json();
    } catch (error) {
        console.log("error", error.message);
        return false;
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
        if (response.status === 401) {
            alert("You are not authorized to update track.");
            return false;
        }
        if (response.status === 403) {
            alert('You dont have permission to update');
            return false;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            return false;
        }
        return true;
    } catch (error) {
        console.log("error", error.message);
        return false;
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
        if (response.status === 401) {
            alert("You are not authorized to delete track.");
            return false;
        }
        if (response.status === 403) {
            alert('You dont have permission to delete');
            return false;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            return false;
        }
        return true
    } catch (error) {
        console.log("error", error.message);
        return false;
    }
}
