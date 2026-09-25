import {
    getGenres,
    getGenreById,
    deleteGenre,
    updateGenre,
    createGenre,
} from "./api/genreApi.js"
import {renderGenres} from "./ui/renderGenres.js";
import {getArtists} from "./api/artistApi.js"

function renderArtistReference(artists) {
    const container = document.querySelector("#artist-reference-list");
    container.innerHTML = "";
    for (const artist of artists) {
        const div = document.createElement("div");
        div.textContent = `${artist.id} - ${artist.name}`;
        container.appendChild(div);
    }
}

async function mainForGenres() {
    const genres = await getGenres();
    renderGenres(genres);
    const artists = await getArtists();
    renderArtistReference(artists);
}

const form = document.getElementById("createGenresForm");
let editingGenreId = null;

document.querySelector("#genre-list").addEventListener("click", async function (event) {
    if (event.target.classList.contains("delete-btn")) {
        const id = event.target.dataset.id;
        const success = await deleteGenre(id);
        if (!success) {
            return;
        }
        const genres = await getGenres();
        renderGenres(genres);
    }
    if (event.target.classList.contains("edit-btn")) {
        const id = event.target.dataset.id;
        const genre = await getGenreById(id);
        if (genre === null) {
            return
        }
        document.querySelector("#newGenreName").value = genre.name;
        editingGenreId = id;
    }
});
form.addEventListener("submit", async function (event) {
    event.preventDefault();

    const genre = {
        name: document.querySelector("#newGenreName").value
    };

    if (editingGenreId === null) {
        const result = await createGenre(genre);
        if (!result) {
            return;
        }
    } else {
        const result = await updateGenre(editingGenreId, genre);
        if (!result) {
            return;
        }
        editingGenreId = null;
    }

    document.querySelector("#newGenreName").value = "";

    const genres = await getGenres();
    renderGenres(genres);
});
mainForGenres();