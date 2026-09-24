import {API_BASE} from "./apiConfig.js";
import {getToken} from "./authApi.js";

export async function getAlbums(){
    try {
        const response =await fetch(`${API_BASE}/album`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Accept": "application/json"
            }
        });
        if (!response.ok) {
            console.log(`Error fetching albums: ${response.status}`);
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
export async function getAlbumById(id){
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
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("create album failed!");
        }
        const data = await response.json();
        return data;
    } catch (error) {
        console.log("error", error.message);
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
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("update album failed!");
        }
        return true;
    }
    catch (error) {
        console.log("error", error.message);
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
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("delete album failed!");
        }
        return true
    }
    catch (error) {
        console.log("error", error.message);
    }
}
