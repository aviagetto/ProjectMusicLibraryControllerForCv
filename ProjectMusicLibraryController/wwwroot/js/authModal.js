import {
    login,
    register,
    logout,
    getCurrentUser
} from "./api/authApi.js";
const overlay = document.querySelector("#authOverlay");
const regBtn = document.querySelector("#showRegister");
const logBtn = document.querySelector("#showLogin");
const logForm = document.querySelector("#loginForm");
const regForm = document.querySelector("#registerForm");
const logoutBtn = document.querySelector("#logoutBtn");
const usernameToShow = document.querySelector("#us");
window.addEventListener("load", () => {
    const user = getCurrentUser();

    if (user) {
        overlay.style.display = "none";
        logoutBtn.style.display = "block";
        usernameToShow.style.display = "block";
        usernameToShow.innerText = `Welcome, ${user.username}!`;
    } else {
        overlay.style.display = "block";
        logoutBtn.style.display = "none";
        usernameToShow.style.display = "none";
    }
});
regBtn.addEventListener("click", () => {
    const logBox = document.querySelector("#loginBox");
    const regBox = document.querySelector("#registerBox");
    logBox.style.display = "none";
    regBox.style.display = "block";
})
logBtn.addEventListener("click", () => {
    const logBox = document.querySelector("#loginBox");
    const regBox = document.querySelector("#registerBox");
    logBox.style.display = "block";
    regBox.style.display = "none";
})
logForm.addEventListener("submit", async function(event) {
    event.preventDefault();
    const username = document.getElementById("loginUsername").value;
    const password = document.getElementById("loginPassword").value;

    const loginError = document.querySelector("#loginError");
    loginError.textContent = "";

    const result = await login(username, password);

    if (!result.ok) {
        loginError.textContent = result.message;
        return;
    }

    const user = getCurrentUser();

    overlay.style.display = "none";
    logoutBtn.style.display = "block";
    usernameToShow.style.display = "block";
    usernameToShow.innerText = `Welcome, ${user.username}!`;

    const success = await login(username, password);

    if (success) {
        const user = getCurrentUser();

        overlay.style.display = "none";
        logoutBtn.style.display = "block";
        usernameToShow.style.display = "block";
        usernameToShow.innerText = `Welcome, ${user.username}!`;
    }
})
regForm.addEventListener("submit", async function(event) {
    event.preventDefault();

    const username =
        document.getElementById("registerUsername").value;

    const password =
        document.getElementById("registerPassword").value;

    const success = await register(username, password);

    if (success) {
        const logBox = document.querySelector("#loginBox");
        const regBox = document.querySelector("#registerBox");

        regBox.style.display = "none";
        logBox.style.display = "block";

        // overlay НЕ скрываем
        overlay.style.display = "block";
    }
});
logoutBtn.addEventListener("click", () => {
    logout();


    overlay.style.display = "block";
    logoutBtn.style.display = "none";
    usernameToShow.style.display = "none";
});
// artist:
// admin: post, delete
// patch: user

