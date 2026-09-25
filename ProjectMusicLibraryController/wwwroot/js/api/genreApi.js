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
        if (response.status === 403) {
            alert('You dont have permission to create');
            return null;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("create genre failed!");
        }
        const data = await response.json();
        return data;
    } catch (error) {
        console.log("error", error.message);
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
        if (response.status === 403) {
            alert('You dont have permission to update');
            return null;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("update genre failed!");
        }
        return true;
    } catch (error) {
        console.log("error", error.message);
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
        if (response.status === 403) {
            alert('You dont have permission to delete');
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            throw new Error("delete genre failed!");
        }
        return true
    } catch (error) {
        console.log("error", error.message);
    }
}