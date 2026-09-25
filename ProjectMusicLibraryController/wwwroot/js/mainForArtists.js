import {
    getArtists,
    createArtist,
    updateArtist,
    deleteArtist,
    getArtistById
} from "./api/artistApi.js";
import {renderArtists} from "./ui/renderArtists.js";

async function mainForArtists() {
    const artists = await getArtists();
    renderArtists(artists);

}

const form = document.querySelector("#createArtistForm");
let editingArtistId = null;
document.querySelector("#artist-list").addEventListener("click", async function (event) {
    if (event.target.classList.contains("delete-btn")) {
        const id = event.target.dataset.id;
        const success = await deleteArtist(id);
        if (!success) {
            return;
        }
            const artists = await getArtists();
            renderArtists(artists);
    }
    if (event.target.classList.contains("edit-btn")) {
        const id = event.target.dataset.id;
        const artist = await getArtistById(id);
        if (artist === null) {
            return;
        }
        document.querySelector("#newArtistName").value = artist.name;
        document.querySelector("#newArtistCountry").value = artist.country;
        editingArtistId = id;
    }
});
form.addEventListener("submit", async function (event) {
    event.preventDefault();

    const artist = {
        name: document.querySelector("#newArtistName").value,
        country: document.querySelector("#newArtistCountry").value,
    };

    if (editingArtistId === null) {
        const result = await createArtist(artist);
        if (!result) {
            return;
        }
    } else {
        const result = await updateArtist(editingArtistId, artist);
        if (!result) {
            return;
        }
        editingArtistId = null;
    }

    document.querySelector("#newArtistName").value = "";
    document.querySelector("#newArtistCountry").value = "";

    const artists = await getArtists();
    renderArtists(artists);
});

await mainForArtists();