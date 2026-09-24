export function renderTracks(tracks) {
    const container = document.querySelector("#track-list");
    if (!container) return;
    container.innerHTML = "";
    if (!Array.isArray(tracks) || tracks.length === 0) {
        container.innerHTML = "<p>There is no any tracks</p>";
        return;
    }
    for (const track of tracks) {
        const div = document.createElement("div");
        div.style.border = "1px solid black";
        div.style.textAlign = "center";
        div.style.padding = "10px";
        div.style.marginBottom = "8px";

        const albumTitle = track.albumTitle || (track.album ? track.album.title : "Unknown Album");
            const titleDiv = document.createElement("div");
        titleDiv.textContent = `${track.title} - ${track.duration}(${albumTitle}), Album id - ${track.albumId}`;
        titleDiv.style.marginBottom = "8px";

        const editBtn = document.createElement("button");
        editBtn.textContent = "Edit";
        editBtn.dataset.id = track.id;
        editBtn.classList.add("edit-btn");
        editBtn.style.marginRight = "5px";

        const deleteBtn = document.createElement("button");
        deleteBtn.textContent = "Delete";
        deleteBtn.dataset.id = track.id;
        deleteBtn.classList.add("delete-btn");

        div.appendChild(titleDiv);
        div.appendChild(editBtn);
        div.appendChild(deleteBtn);

        container.appendChild(div);
    }
}