import { login } from "./api/authApi.js";
import {
    getAlbums,
    createAlbum,
    deleteAlbum,
    updateAlbum,
    getAlbumById
} from "./api/albumApi.js";
import { renderAlbums } from "./ui/renderAlbums.js";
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
    await login("testadmin", "somePassword123");
    const albums = await getAlbums();
    renderAlbums(albums);
    const artists = await getArtists();          // добавить
    renderArtistReference(artists);                // добавить
}
const form = document.querySelector("#createAlbumForm");
let editingAlbumId = null;
document.querySelector("#album-list").addEventListener("click", async function(event) {
    if (event.target.classList.contains("delete-btn")) {
        const id = event.target.dataset.id;
        await deleteAlbum(id);
        const albums = await getAlbums();
        renderAlbums(albums);    }
    if (event.target.classList.contains("edit-btn")) {
        const id = event.target.dataset.id;
        const album = await getAlbumById(id);
        document.querySelector("#newAlbumTitle").value = album.title;
        document.querySelector("#newAlbumReleaseDate").value =
            album.releaseDate.split("T")[0];
        document.querySelector("#artistId").value = album.artistId;
        editingAlbumId = id;
    }
});
form.addEventListener("submit", async function(event) {
    event.preventDefault();
    const album = {
        artistId: document.querySelector("#artistId").value,
        title: document.querySelector("#newAlbumTitle").value,
        releaseDate: document.querySelector("#newAlbumReleaseDate").value
    };

    if (editingAlbumId === null) {
        await createAlbum(album);
    } else {
        await updateAlbum(editingAlbumId, album);
        editingAlbumId = null;
    }
    document.querySelector("#artistId").value = "";
    document.querySelector("#newAlbumTitle").value = "";
    document.querySelector("#newAlbumReleaseDate").value = "";
    const albums = await getAlbums();
    renderAlbums(albums);
});

mainForAlbums();