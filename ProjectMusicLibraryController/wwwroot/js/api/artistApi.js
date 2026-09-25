import {API_BASE} from "./apiConfig.js";
import { getToken} from "./authApi.js";
export async function getArtists() {
    try {
        const response = await fetch(`${API_BASE}/artist`, {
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
export async function getArtistById(id) {
    try {
        const response = await fetch(`${API_BASE}/artist/${id}`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Accept": "application/json"
            }
        });

        const data = await response.json();
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            return null;
        }
        if (!data || Object.keys(data).length === 0) {
            console.log("Empty data from api");
            return null;
        }

        return data;
    } catch (error) {
        console.error("error", error.message);
    }
}
export async function createArtist(artist) {
    try {
        const response = await fetch(`${API_BASE}/artist`, {
            method: "POST",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Content-type": "application/json"
            },
            body: JSON.stringify(artist)
        });
        if (response.status === 401) {
            alert('You are not authorized to create an artist');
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
export async function updateArtist(id, artist) {
    try {
        const response = await fetch(`${API_BASE}/artist/${id}`, {
            method: "PATCH",
            headers: {
                "Authorization": `Bearer ${getToken()}`,
                "Content-type": "application/json"
            },
            body: JSON.stringify(artist)
        });
        if (response.status === 401) {
            alert('You are not authorized to update an artist');
            return false;
        }
        if (response.status === 403) {
            alert('You dont have permission to update an artist');
            return false;
        }
        if (!response.ok) {
            console.log(`Error server: ${response.status}`);
            return false;
        }
        return true;
    }
    catch (error) {
        console.log("error", error.message);
        return false;
    }
}
export async function deleteArtist(id) {
     try {
         const token = getToken();
         const response = await fetch(`${API_BASE}/artist/${id}`, {
             method: "DELETE",
             headers: {
                 "Authorization": `Bearer ${token}`
             }
         });
         if (response.status === 401) {
             alert('You are not authorized to delete an artist');
             return false;
         }
         if (response.status === 403) {
             alert('You dont have permission to delete an artist');
             return false;
         }
         if (!response.ok) {
             console.log(`Error server: ${response.status}`);
             return false;
         }
         return true
     }catch(error) {
         console.log("error", error.message);
         return false;
     }

}

