import {login} from "./api/authApi.js"
import {
    getTracks,
    createTrack,
    deleteTrack,
    updateTrack,
    getTrackById
} from "./api/trackApi.js";
import {renderTracks} from "./ui/renderTracks.js";
import {getAlbums} from "./api/albumApi.js";

function renderAlbumReference(albums) {
    const container = document.querySelector("#album-reference-list");
    container.innerHTML = "";
    for (const album of albums) {
        const div = document.createElement("div");
        div.textContent = `${album.id} - ${album.title}`;
        container.appendChild(div);
    }
}
async function mainForTracks() {
    await login("testadmin", "somePassword123");
    const tracks = await getTracks();
    renderTracks(tracks);
    const albums = await getAlbums();
    renderAlbumReference(albums);
}
const form = document.querySelector("#createTrackForm");
let editingTrackId = null;

document.querySelector("#track-list").addEventListener("click", async function(event) {
    if (event.target.classList.contains("delete-btn")) {
        const id = event.target.dataset.id;
        await deleteTrack(id);
        const tracks = await getTracks();
        renderTracks(tracks);
    }
    if (event.target.classList.contains("edit-btn")) {
        const id = event.target.dataset.id;
        const track = await getTrackById(id);
        document.querySelector("#newTrackTitle").value = track.title;
        document.querySelector("#newTrackNumber").value = track.number;
        document.querySelector("#newTrackDuration").value = track.duration;
        document.querySelector("#newTrackAlbumId").value = track.albumId;
        editingTrackId = id;
    }
});
form.addEventListener("submit", async function(event) {
    event.preventDefault();
    const track = {
        title: document.querySelector("#newTrackTitle").value,
        duration: document.querySelector("#newTrackDuration").value,
        trackNumber: document.querySelector("#newTrackNumber").value,
        albumId: document.querySelector("#newTrackAlbumId").value
    };
    if (editingTrackId === null) {
        await createTrack(track);
    } else {
        await updateTrack(editingTrackId,track);
        editingTrackId = null;
    }
    document.querySelector("#newTrackTitle").value = "";
    document.querySelector("#newTrackNumber").value = "";
    document.querySelector("#newTrackAlbumId").value ="";
    const tracks =await getTracks();
    renderTracks(tracks);
});
mainForTracks();