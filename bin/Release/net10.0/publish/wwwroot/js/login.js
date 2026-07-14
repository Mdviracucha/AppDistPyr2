const API_BASE = "";

// LOGIN LOCAL
document.getElementById("btnLogin").addEventListener("click", async () => {
    const correo = document.getElementById("txtCorreo").value;
    const password = document.getElementById("txtPassword").value;
    const mensaje = document.getElementById("mensaje");

    mensaje.innerText = "";

    if (correo.trim() === "" || password.trim() === "") {
        mensaje.innerText = "Ingrese correo y contraseña.";
        return;
    }

    const respuesta = await fetch(`${API_BASE}/api/login`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            correo: correo,
            password: password
        })
    });

    const data = await respuesta.json();

    if (data.acceso) {
        localStorage.setItem("usuarioNombre", data.nombre);
        localStorage.setItem("usuarioRol", data.rol);
        localStorage.setItem("loginTipo", "Local");

        window.location.href = "menu.html";
    } else {
        mensaje.innerText = data.mensaje;
    }
});

// LOGIN GOOGLE
async function handleCredentialResponse(response) {
    const mensaje = document.getElementById("mensaje");

    mensaje.innerText = "";

    const respuesta = await fetch(`${API_BASE}/api/login/google`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            token: response.credential
        })
    });

    const data = await respuesta.json();

    if (data.acceso) {
        localStorage.setItem("usuarioNombre", data.nombre);
        localStorage.setItem("usuarioRol", data.rol);
        localStorage.setItem("loginTipo", "Google");

        window.location.href = "menu.html";
    } else {
        mensaje.innerText = data.mensaje;
    }
}