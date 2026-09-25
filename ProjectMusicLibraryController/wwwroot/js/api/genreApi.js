import {API_BASE} from "./apiConfig.js";
import {getToken} from "./authApi.js";

export async function getGenres() {
    try {
        const response = await fetch(`${API_BASE}/genre`, {
            method: "GET",
            headers: {
                "Accept": "application/json",
                "Authorization": `Bearer ${getToken()}`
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
    }catch(error) {
        console.log("error", error.message);
        return [];
    }
}

export async function getGenreById(id) {
    try {
        const response = await fetch(`${API_BASE}/genre/${id}`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Accept": "application/json"
            }
        });
        if (!response.ok) {
            console.log(`Error fetching genres: ${response.status}`);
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

export async function createGenre(genre) {
    try {
        const response = await fetch(`${API_BASE}/genre`, {
            method: "POST",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Content-type": "application/json"
            },
            body: JSON.stringify(genre)
        });
        if (response.status === 401) {
            alert("You are not authorized to create genre");
            return false;
        }
        if (response.status === 403) {
            alert('You dont have permission create to genre');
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

export async function updateGenre(id, genre) {
    try {
        const response = await fetch(`${API_BASE}/genre/${id}`, {
            method: "PATCH",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Content-type": "application/json"
            },
            body: JSON.stringify(genre)
        });
        if (response.status === 401) {
            alert("You are not authorized to update genre");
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

export async function deleteGenre(id) {
    try {
        const response = await fetch(`${API_BASE}/genre/${id}`, {
            method: "DELETE",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
            }
        });
        if (response.status === 401) {
            alert("You are not authorized to delete genre");
            return false;
        }
        if (response.status === 403) {
            alert('You dont have permission to delete genre');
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