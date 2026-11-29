export function renderArtists(artists) {

    const container = document.querySelector("#artist-list");
    container.innerHTML = "";
    for (const artist of artists) {
        const div = document.createElement("div");
        div.style.border = "1px solid black";
        div.style.textAlign = "center";

        div.style.padding = "10px";
        div.style.marginBottom = "8px";
        div.textContent = `${artist.name} — ${artist.country} `;

        const deleteBtn = document.createElement("button");
        deleteBtn.textContent = "Delete";
        deleteBtn.dataset.id = artist.id;
        deleteBtn.classList.add("delete-btn")
        deleteBtn.style.marginRight = "5px";

        const editBtn = document.createElement("button");
        editBtn.textContent = "Edit";
        editBtn.dataset.id = artist.id;
        editBtn.classList.add("edit-btn")
        editBtn.style.marginRight = "5px";
        const genresDiv = document.createElement("div");
        genresDiv.classList.add("artist-genres");
        genresDiv.dataset.artistId = artist.id;
        genresDiv.textContent = "Loading genres...";
        div.appendChild(editBtn);

        div.appendChild(deleteBtn);
        div.appendChild(genresDiv);
        container.appendChild(div);
    }
    async function refreshArtists() {
        const artists = await getArtists();
        renderArtists(artists);
        await loadGenresForAllArtists();
    }
}

