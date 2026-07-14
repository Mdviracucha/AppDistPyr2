const usuario = localStorage.getItem("usuarioNombre");
const rol = localStorage.getItem("usuarioRol");
const tipo = localStorage.getItem("loginTipo");

if (!usuario) {
    window.location.href = "login.html";
}

document.getElementById("usuarioNombre").innerText = usuario;
document.getElementById("usuarioRol").innerText = "Rol: " + rol;
document.getElementById("usuarioTipo").innerText = "Acceso: " + tipo;

if (rol !== "Administrador") {
    document.getElementById("areaAdmin").style.display = "none";
}

async function consultarServidor() {
    try {
        const respuesta = await fetch("/api/erp/estado");
        const data = await respuesta.json();

        const servidorBox = document.getElementById("servidorBox");

        let color = "#6c757d";
        let nombreServidor = "Servidor desconocido";

        if (data.instanciaConfigurada === "5001") {
            color = "#198754";
            nombreServidor = "SERVIDOR 01 - VERDE";
        } else if (data.instanciaConfigurada === "5002") {
            color = "#0d6efd";
            nombreServidor = "SERVIDOR 02 - AZUL";
        } else if (data.instanciaConfigurada === "5003") {
            color = "#ffc107";
            nombreServidor = "SERVIDOR 03 - AMARILLO";
        } else if (data.instanciaConfigurada === "5000") {
            color = "#6f42c1";
            nombreServidor = "SERVIDOR LOCAL - 5000";
        }

        servidorBox.style.background = color;
        servidorBox.innerHTML = `
            Servidor activo por balanceador<br>
            ${nombreServidor}<br>
            <small>${data.horaServidor}</small>
        `;
    } catch {
        const servidorBox = document.getElementById("servidorBox");
        servidorBox.style.background = "#dc3545";
        servidorBox.innerText = "Servidor no disponible";
    }
}

function irFacturacion() {
    window.location.href = "facturacion/index.html";
}

function irBancos() {
    window.location.href = "bancos/index.html";
}

function irBiblioteca() {
    window.location.href = "biblioteca/index.html";
}

function irUsuarios() {
    window.location.href = "seguridad/usuarios.html";
}

function cerrarSesion() {
    localStorage.clear();
    window.location.href = "login.html";
}

consultarServidor();
setInterval(consultarServidor, 5000);