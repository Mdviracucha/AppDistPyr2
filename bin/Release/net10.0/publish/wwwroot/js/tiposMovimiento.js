const API_TIPOS = "/api/bancos/tipos-movimiento";

document.addEventListener("DOMContentLoaded", () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    listarTipos();
});

async function listarTipos() {
    const res = await fetch(API_TIPOS);
    const tipos = await res.json();

    const tabla = document.getElementById("tablaTipos");
    tabla.innerHTML = "";

    tipos.forEach(t => {
        tabla.innerHTML += `
            <tr>
                <td>${t.idTipoMovimiento}</td>
                <td>${t.nombre}</td>
                <td>${t.tipo}</td>
                <td>${t.descripcion}</td>
                <td>${t.estado}</td>
                <td>
                    <button onclick="seleccionarTipo(
                        ${t.idTipoMovimiento},
                        '${t.nombre}',
                        '${t.tipo}',
                        '${t.descripcion}',
                        '${t.estado}'
                    )">Seleccionar</button>
                </td>
            </tr>
        `;
    });
}

function seleccionarTipo(id, nombre, tipo, descripcion, estado) {
    document.getElementById("txtIdTipoMovimiento").value = id;
    document.getElementById("txtNombre").value = nombre;
    document.getElementById("cmbTipo").value = tipo;
    document.getElementById("txtDescripcion").value = descripcion;
    document.getElementById("cmbEstado").value = estado;
}

function obtenerTipo() {
    return {
        idTipoMovimiento: Number(document.getElementById("txtIdTipoMovimiento").value || 0),
        nombre: document.getElementById("txtNombre").value,
        tipo: document.getElementById("cmbTipo").value,
        descripcion: document.getElementById("txtDescripcion").value,
        estado: document.getElementById("cmbEstado").value
    };
}

function validarTipo() {
    const t = obtenerTipo();

    if (t.nombre.trim() === "" || t.tipo === "" || t.descripcion.trim() === "") {
        alert("Complete correctamente todos los campos.");
        return false;
    }

    return true;
}

async function guardarTipo() {
    if (!validarTipo()) return;

    const res = await fetch(API_TIPOS, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerTipo())
    });

    if (res.ok) {
        alert("Tipo de movimiento guardado correctamente.");
        limpiarTipo();
        listarTipos();
    }
}

async function modificarTipo() {
    const id = document.getElementById("txtIdTipoMovimiento").value;

    if (!id) {
        alert("Seleccione un tipo de movimiento.");
        return;
    }

    if (!validarTipo()) return;

    const res = await fetch(`${API_TIPOS}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerTipo())
    });

    if (res.ok) {
        alert("Tipo de movimiento modificado correctamente.");
        limpiarTipo();
        listarTipos();
    }
}

async function eliminarTipo() {
    const id = document.getElementById("txtIdTipoMovimiento").value;

    if (!id) {
        alert("Seleccione un tipo de movimiento.");
        return;
    }

    if (!confirm("¿Eliminar tipo de movimiento seleccionado?")) return;

    const res = await fetch(`${API_TIPOS}/${id}`, {
        method: "DELETE"
    });

    if (res.ok) {
        alert("Tipo de movimiento eliminado correctamente.");
        limpiarTipo();
        listarTipos();
    } else {
        alert("No se puede eliminar. Puede estar relacionado con movimientos.");
    }
}

async function buscarTipo() {
    const id = prompt("Ingrese ID del tipo de movimiento:");
    if (!id) return;

    const res = await fetch(`${API_TIPOS}/${id}`);

    if (!res.ok) {
        alert("Tipo de movimiento no encontrado.");
        return;
    }

    const t = await res.json();
    seleccionarTipo(t.idTipoMovimiento, t.nombre, t.tipo, t.descripcion, t.estado);
}

function limpiarTipo() {
    document.getElementById("txtIdTipoMovimiento").value = "";
    document.getElementById("txtNombre").value = "";
    document.getElementById("cmbTipo").value = "";
    document.getElementById("txtDescripcion").value = "";
    document.getElementById("cmbEstado").value = "Activo";
}