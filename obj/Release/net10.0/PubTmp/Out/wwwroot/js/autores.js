const API_AUTORES = "/api/biblioteca/autores";

document.addEventListener("DOMContentLoaded", () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    listarAutores();
});

async function listarAutores() {
    const res = await fetch(API_AUTORES);
    const autores = await res.json();

    const tabla = document.getElementById("tablaAutores");
    tabla.innerHTML = "";

    autores.forEach(a => {
        tabla.innerHTML += `
            <tr>
                <td>${a.idAutor}</td>
                <td>${a.nombre}</td>
                <td>${a.apellido}</td>
                <td>
                    <button onclick="seleccionarAutor(${a.idAutor}, '${a.nombre}', '${a.apellido}')">
                        Seleccionar
                    </button>
                </td>
            </tr>
        `;
    });
}

function seleccionarAutor(id, nombre, apellido) {
    document.getElementById("txtIdAutor").value = id;
    document.getElementById("txtNombre").value = nombre;
    document.getElementById("txtApellido").value = apellido;
}

function obtenerAutor() {
    return {
        idAutor: Number(document.getElementById("txtIdAutor").value || 0),
        nombre: document.getElementById("txtNombre").value,
        apellido: document.getElementById("txtApellido").value
    };
}

function validarAutor() {
    const a = obtenerAutor();

    if (a.nombre.trim() === "" || a.apellido.trim() === "") {
        alert("Complete correctamente todos los campos.");
        return false;
    }

    return true;
}

async function guardarAutor() {
    if (!validarAutor()) return;

    const res = await fetch(API_AUTORES, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerAutor())
    });

    if (res.ok) {
        alert("Autor guardado correctamente.");
        limpiarAutor();
        listarAutores();
    }
}

async function modificarAutor() {
    const id = document.getElementById("txtIdAutor").value;

    if (!id) {
        alert("Seleccione un autor.");
        return;
    }

    if (!validarAutor()) return;

    const res = await fetch(`${API_AUTORES}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerAutor())
    });

    if (res.ok) {
        alert("Autor modificado correctamente.");
        limpiarAutor();
        listarAutores();
    }
}

async function eliminarAutor() {
    const id = document.getElementById("txtIdAutor").value;

    if (!id) {
        alert("Seleccione un autor.");
        return;
    }

    if (!confirm("¿Eliminar autor seleccionado?")) return;

    const res = await fetch(`${API_AUTORES}/${id}`, {
        method: "DELETE"
    });

    if (res.ok) {
        alert("Autor eliminado correctamente.");
        limpiarAutor();
        listarAutores();
    } else {
        alert("No se puede eliminar. Puede estar relacionado con libros.");
    }
}

async function buscarAutor() {
    const id = prompt("Ingrese ID del autor:");
    if (!id) return;

    const res = await fetch(`${API_AUTORES}/${id}`);

    if (!res.ok) {
        alert("Autor no encontrado.");
        return;
    }

    const a = await res.json();
    seleccionarAutor(a.idAutor, a.nombre, a.apellido);
}

function limpiarAutor() {
    document.getElementById("txtIdAutor").value = "";
    document.getElementById("txtNombre").value = "";
    document.getElementById("txtApellido").value = "";
}