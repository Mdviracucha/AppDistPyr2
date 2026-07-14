document.addEventListener("DOMContentLoaded", () => {
    const usuario = localStorage.getItem("usuarioNombre") || "Sin iniciar sesión";
    const rol = localStorage.getItem("usuarioRol") || "Pendiente";
    const tipo = localStorage.getItem("loginTipo") || "Pendiente";

    const header = document.createElement("header");
    header.className = "topbar";

    header.innerHTML = `
        <div class="usuario-box">
            <h3>${usuario}</h3>
            <p>Rol: ${rol}</p>
            <p>Acceso: ${tipo}</p>
        </div>

        <div id="servidorBox" class="servidor-box">
            Consultando servidor...
        </div>
    `;

    document.body.prepend(header);

    consultarServidorGlobal();
    setInterval(consultarServidorGlobal, 5000);
});

async function consultarServidorGlobal() {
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