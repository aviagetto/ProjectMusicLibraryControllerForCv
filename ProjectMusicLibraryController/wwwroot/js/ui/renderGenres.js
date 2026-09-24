export function renderGenres(genres) {
    const container = document.querySelector("#genre-list");

    if (!container) return;

    container.innerHTML = "";

    if (!Array.isArray(genres) || genres.length === 0) {
        container.innerHTML = "<p>No genres found.</p>";
        return;
    }

    for (const genre of genres) {
        const div = document.createElement("div");

        div.style.border = "1px solid black";
        div.style.textAlign = "center";
        div.style.padding = "10px";
        div.style.marginBottom = "8px";

        const titleDiv = document.createElement("div");
        titleDiv.innerText = `${genre.name} - ${genre.artistCount} artists`;
        titleDiv.style.marginBottom = "8px";

        const editBtn = document.createElement("button");
        editBtn.textContent = "Edit";
        editBtn.dataset.id = genre.id;
        editBtn.classList.add("edit-btn");
        editBtn.style.marginRight = "5px";

        const deleteBtn = document.createElement("button");
        deleteBtn.textContent = "Delete";
        deleteBtn.dataset.id = genre.id;
        deleteBtn.classList.add("delete-btn");

        div.appendChild(titleDiv);
        div.appendChild(editBtn);
        div.appendChild(deleteBtn);

        container.appendChild(div);
    }
}