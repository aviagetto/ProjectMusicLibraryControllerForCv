export function renderAlbums(albums) {
    const container = document.querySelector("#album-list");
    if (!container) return;

    container.innerHTML = "";

    if (!Array.isArray(albums) || albums.length === 0) {
        container.innerHTML = "<p>There is no any tracks</p>";
        return;
    }

    for (const album of albums) {
        const div = document.createElement("div");
        div.style.border = "1px solid black";
        div.style.textAlign = "center";
        div.style.padding = "10px";
        div.style.marginBottom = "8px";

        // Защита от отсутствующих полей
        const artistName = album.artistName || (album.artist ? album.artist.name : "Неизвестный исполнитель");
        const releaseDate = album.releaseDate ? album.releaseDate.split("T")[0] : "";

        const titleDiv = document.createElement("div");
        titleDiv.textContent = `${album.title} — ${releaseDate} (${artistName}), Artist id - ${album.artistId}`;
        titleDiv.style.marginBottom = "8px";

        const editBtn = document.createElement("button");
        editBtn.textContent = "Edit";
        editBtn.dataset.id = album.id;
        editBtn.classList.add("edit-btn");
        editBtn.style.marginRight = "5px";

        const deleteBtn = document.createElement("button");
        deleteBtn.textContent = "Delete";
        deleteBtn.dataset.id = album.id;
        deleteBtn.classList.add("delete-btn");

        div.appendChild(titleDiv);
        div.appendChild(editBtn);
        div.appendChild(deleteBtn);

        container.appendChild(div);
    }
}