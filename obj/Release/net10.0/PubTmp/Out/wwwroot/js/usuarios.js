const API = "/api/usuarios";

document.addEventListener("DOMContentLoaded", () => {
    const rol = localStorage.getItem("usuarioRol");

    if (rol !== "Administrador") {
        alert("No tiene permisos para acceder a usuarios.");
        window.location.href = "../menu.html";
        return;
    }

    listarUsuarios();
});

async function listarUsuarios() {
    const res = await fetch(API);
    const usuarios = await res.json();

    const tabla = document.getElementById("tablaUsuarios");
    tabla.innerHTML = "";

    usuarios.forEach(u => {
        tabla.innerHTML += `
            <tr>
                <td>${u.idUsuario}</td>
                <td>${u.nombre}</td>
                <td>${u.correo}</td>
                <td>${u.rol}</td>
                <td>
                    <button onclick="seleccionarUsuario(${u.idUsuario}, '${u.nombre}', '${u.correo}', '${u.password}', '${u.rol}')">
                        Seleccionar
                    </button>
                </td>
            </tr>
        `;
    });
}

function seleccionarUsuario(id, nombre, correo, password, rol) {
    document.getElementById("txtIdUsuario").value = id;
    document.getElementById("txtNombre").value = nombre;
    document.getElementById("txtCorreo").value = correo;
    document.getElementById("txtPassword").value = password;
    document.getElementById("cmbRol").value = rol;
}

async function guardarUsuario() {
    const usuario = obtenerDatos();

    const res = await fetch(API, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(usuario)
    });

    if (res.ok) {
        alert("Usuario guardado correctamente.");
        limpiar();
        listarUsuarios();
    } else {
        alert("No se pudo guardar el usuario.");
    }
}

async function modificarUsuario() {
    const id = document.getElementById("txtIdUsuario").value;

    if (!id) {
        alert("Seleccione un usuario.");
        return;
    }

    const res = await fetch(`${API}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerDatos())
    });

    if (res.ok) {
        alert("Usuario modificado correctamente.");
        limpiar();
        listarUsuarios();
    }
}

async function eliminarUsuario() {
    const id = document.getElementById("txtIdUsuario").value;

    if (!id) {
        alert("Seleccione un usuario.");
        return;
    }

    const res = await fetch(`${API}/${id}`, {
        method: "DELETE"
    });

    if (res.ok) {
        alert("Usuario eliminado correctamente.");
        limpiar();
        listarUsuarios();
    }
}

async function buscarUsuario() {
    const id = prompt("Ingrese el ID del usuario:");

    if (!id) return;

    const res = await fetch(`${API}/${id}`);

    if (!res.ok) {
        alert("Usuario no encontrado.");
        return;
    }

    const u = await res.json();
    seleccionarUsuario(u.idUsuario, u.nombre, u.correo, u.password, u.rol);
}

function obtenerDatos() {
    return {
        idUsuario: Number(document.getElementById("txtIdUsuario").value || 0),
        nombre: document.getElementById("txtNombre").value,
        correo: document.getElementById("txtCorreo").value,
        password: document.getElementById("txtPassword").value,
        rol: document.getElementById("cmbRol").value
    };
}

function limpiar() {
    document.getElementById("txtIdUsuario").value = "";
    document.getElementById("txtNombre").value = "";
    document.getElementById("txtCorreo").value = "";
    document.getElementById("txtPassword").value = "";
    document.getElementById("cmbRol").value = "Usuario";
}

function volverMenu() {
    window.location.href = "../menu.html";
}