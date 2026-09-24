import {login} from "./api/authApi.js";
import {register} from "./api/authApi.js";
import {logout} from "./api/authApi.js";

const overlay = document.querySelector("#authOverlay");
const regBtn = document.querySelector("#showRegister");
const logBtn = document.querySelector("#showLogin");
const logForm = document.querySelector("#loginForm");
const regForm = document.querySelector("#registerForm");
const logoutBtn = document.querySelector("#logoutBtn");
window.addEventListener('load', () => {
    const storage = localStorage.getItem("authToken");
    if (storage) {
        overlay.style.display = "none";
        logoutBtn.style.display = "block";
    }
    else {
        overlay.style.display = "block";
        logout.style.display = "none";
    }
})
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
    const sucess = await login(username, password);
    if (sucess) {
        const overlay = document.querySelector("#authOverlay");
        overlay.style.display = "none";
    }
})
regForm.addEventListener("submit", async function(event) {
    event.preventDefault();
    const username = document.getElementById("registerUsername").value;
    const password = document.getElementById("registerPassword").value;
    const sucess = await register(username, password);
    if (sucess) {
        const overlay = document.querySelector("#authOverlay");
        overlay.style.display = "none";
    }
})
logoutBtn.addEventListener("click", () => {
    logout();
    overlay.style.display = "block";
    logoutBtn.style.display = "none";
})

// artist:
// admin: post, delete
// patch: user

