import {
    getAlbums,
    createAlbum,
    deleteAlbum,
    updateAlbum,
    getAlbumById
} from "./api/albumApi.js";
import {renderAlbums} from "./ui/renderAlbums.js";
import {getArtists} from "./api/artistApi.js";

function renderArtistReference(artists) {
    const container = document.querySelector("#artist-reference-list");
    container.innerHTML = "";
    for (const artist of artists) {
        const div = document.createElement("div");
        div.textContent = `${artist.id} — ${artist.name}`;
        container.appendChild(div);
    }
}

async function mainForAlbums() {
    const albums = await getAlbums();
    renderAlbums(albums);
    const artists = await getArtists();
    renderArtistReference(artists);
}

const form = document.querySelector("#createAlbumForm");
let editingAlbumId = null;
document.querySelector("#album-list").addEventListener("click", async function (event) {
    if (event.target.classList.contains("delete-btn")) {
        const id = event.target.dataset.id;
        const success = await deleteAlbum(id);
        if (!success) {
            return;
        }
        const albums = await getAlbums();
        renderAlbums(albums);
    }
    if (event.target.classList.contains("edit-btn")) {
        const id = event.target.dataset.id;
        const album = await getAlbumById(id);
        if (album === null) {
            return;
        }
        document.querySelector("#newAlbumTitle").value = album.title;
        document.querySelector("#newAlbumReleaseDate").value =
            album.releaseDate.split("T")[0];
        document.querySelector("#artistId").value = album.artistId;
        editingAlbumId = id;
    }
});
form.addEventListener("submit", async function (event) {
    event.preventDefault();
    const album = {
        artistId: Number(document.querySelector("#artistId").value),
        title: document.querySelector("#newAlbumTitle").value,
        releaseDate: document.querySelector("#newAlbumReleaseDate").value
    };

    if (editingAlbumId === null) {
        const result = await createAlbum(album);
        if (!result) {
            return;
        }
    } else {
        const result = await updateAlbum(editingAlbumId, album);
        if (!result) {
            return;
        }
        editingAlbumId = null;
    }
    document.querySelector("#artistId").value = "";
    document.querySelector("#newAlbumTitle").value = "";
    document.querySelector("#newAlbumReleaseDate").value = "";
    const albums = await getAlbums();
    renderAlbums(albums);
});

mainForAlbums();