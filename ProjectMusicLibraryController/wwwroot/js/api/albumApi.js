import {API_BASE} from "./apiConfig.js";
import {getToken} from "./authApi.js";

export async function getAlbums() {
    try {
        const response = await fetch(`${API_BASE}/album`, {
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
        return data;
    } catch (error) {
        console.log("error", error.message);
        return [];
    }
}

export async function getAlbumById(id) {
    try {
        const response = await fetch(`${API_BASE}/album/${id}`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Accept": "application/json"
            }
        });
        if (!response.ok) {
            console.log(`Error fetching album: ${response.status}`);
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

export async function createAlbum(album) {
    try {
        const response = await fetch(`${API_BASE}/album`, {
            method: "POST",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Content-type": "application/json"
            },
            body: JSON.stringify(album)
        });
        if (response.status === 401) {
            alert("You are not authorized to create album.");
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

export async function updateAlbum(id, album) {
    try {
        const response = await fetch(`${API_BASE}/album/${id}`, {
            method: "PATCH",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Content-type": "application/json"
            },
            body: JSON.stringify(album)
        });
        if (response.status === 401) {
            alert("You are not authorized to update album.");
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

export async function deleteAlbum(id) {
    try {
        const response = await fetch(`${API_BASE}/album/${id}`, {
            method: "DELETE",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
            }
        });
        if (response.status === 401) {
            alert("You are not authorized to delete album.");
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
