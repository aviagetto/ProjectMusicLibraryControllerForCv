import {login} from "./api/authApi.js"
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
    await login("testadmin", "somePassword123");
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
        await deleteGenre(id);
        const genres = await getGenres();
        renderGenres(genres);
    }
    if (event.target.classList.contains("edit-btn")) {
        const id = event.target.dataset.id;
        const genre = await getGenreById(id);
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
        await createGenre(genre);
    } else {
        await updateGenre(editingGenreId, genre);
        editingGenreId = null;
    }

    document.querySelector("#newGenreName").value = "";

    const genres = await getGenres();
    renderGenres(genres);
});
mainForGenres();