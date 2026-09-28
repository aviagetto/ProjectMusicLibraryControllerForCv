import {
    getArtists,
    createArtist,
    updateArtist,
    deleteArtist,
    getArtistById
} from "./api/artistApi.js";
import {renderArtists} from "./ui/renderArtists.js";
import {getGenresForArtist, addGenreToArtist, removeGenreFromArtist} from "./api/relationsApi.js";
import {deleteGenre, getGenres} from "./api/genreApi.js";

async function loadGenresForAllArtists() {
    const allGenres = await getGenres();   // один раз загружаем полный список жанров

    const genreBlocks = document.querySelectorAll(".artist-genres");
    for (const block of genreBlocks) {
        const artistId = block.dataset.artistId;
        const artistGenres = await getGenresForArtist(artistId);
        renderArtistGenres(block, artistId, artistGenres, allGenres);
    }
}

async function mainForArtists() {
    const artists = await getArtists();
    renderArtists(artists);
    await loadGenresForAllArtists();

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

function renderArtistGenres(container, artistId, artistGenres, allGenres) {
    container.innerHTML = "";
    for (const genre of artistGenres) {
        const div = document.createElement("div");
        div.style.border = "1px solid black";
        div.style.textAlign = "center";
        div.style.padding = "10px";
        div.style.marginBottom = "8px";
        div.textContent = genre.name;
        const removeBtn = document.createElement("button");
        removeBtn.textContent = "x";
        removeBtn.classList.add("x-btn");
        removeBtn.dataset.genreId = genre.id;
        removeBtn.dataset.artistId = artistId;
        div.appendChild(removeBtn);
        container.appendChild(div);
    }
    const selectBtn = document.createElement("select");
    for (const g of allGenres) {
        const optionBtn = document.createElement("option");
        optionBtn.textContent = g.name;
        optionBtn.value = g.id;
        selectBtn.appendChild(optionBtn);
    }
    container.append(selectBtn);
    const addBtn = document.createElement("button");
    addBtn.textContent = "Add Genre";
    addBtn.classList.add("addGenre-btn");
    addBtn.dataset.artistId = artistId;
    container.append(addBtn);
}
document.querySelector("#artist-list").addEventListener("click", async function (event) {
    if (event.target.classList.contains("x-btn")) {
        const genreId = event.target.dataset.genreId;
        const artistId = event.target.dataset.artistId;
        const success = await removeGenreFromArtist(artistId, genreId);
        if (!success) {
            return;
        }
        const updatedGenres = await getGenresForArtist(artistId);
        const allGenres = await getGenres();
        const block = document.querySelector(`.artist-genres[data-artist-id="${artistId}"]`);
        renderArtistGenres(block, artistId, updatedGenres, allGenres);
    }
    if (event.target.classList.contains("addGenre-btn")) {
        const artistId = event.target.dataset.artistId;
        const select = event.target.previousElementSibling;
        const genreId = select.value
        const success = await addGenreToArtist(artistId, genreId);
        if (!success) {
            return;
        }
        const updatedGenres = await getGenresForArtist(artistId);
        const allGenres = await getGenres();
        const block = document.querySelector(`.artist-genres[data-artist-id="${artistId}"]`);
        renderArtistGenres(block, artistId, updatedGenres, allGenres);
    }
})

await mainForArtists();