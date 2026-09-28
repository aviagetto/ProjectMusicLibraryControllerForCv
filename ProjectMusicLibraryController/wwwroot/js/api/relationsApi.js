import { API_BASE } from "./apiConfig.js";
import { getToken } from "./authApi.js";

export async function getGenresForArtist(artistId) {
    try {
        const response = await fetch(`${API_BASE}/relations/${artistId}/genres`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Accept": "application/json"
            }
        });
        if (!response.ok) {
            return [];
        }
        return await response.json();
    } catch (error) {
        console.log("error", error.message);
        return [];
    }
}

export async function addGenreToArtist(artistId, genreId) {
    try {
        const response = await fetch(`${API_BASE}/relations/${artistId}/genres/${genreId}`, {
            method: "POST",
            headers: { "Authorization": `Bearer ${getToken()}` }
        });
        if (response.status === 403) {
            alert("You don't have permission to add genres");
            return false;
        }
        if (response.status === 409) {
            alert("This genre is already linked to the artist");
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

export async function removeGenreFromArtist(artistId, genreId) {
    try {
        const response = await fetch(`${API_BASE}/relations/${artistId}/genres/${genreId}`, {
            method: "DELETE",
            headers: { "Authorization": `Bearer ${getToken()}` }
        });
        if (response.status === 403) {
            alert("You don't have permission to remove genres");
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