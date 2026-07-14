const API_BANCOS = "/api/bancos";

document.addEventListener("DOMContentLoaded", () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    listarBancos();
});

async function listarBancos() {
    const res = await fetch(API_BANCOS);
    const bancos = await res.json();

    const tabla = document.getElementById("tablaBancos");
    tabla.innerHTML = "";

    bancos.forEach(b => {
        tabla.innerHTML += `
            <tr>
                <td>${b.idBanco}</td>
                <td>${b.nombreBanco}</td>
                <td>${b.numeroCuenta}</td>
                <td>${b.tipoCuenta}</td>
                <td>${Number(b.saldo).toFixed(2)}</td>
                <td>${b.estado}</td>
                <td>
                    <button onclick="seleccionarBanco(
                        ${b.idBanco},
                        '${b.nombreBanco}',
                        '${b.numeroCuenta}',
                        '${b.tipoCuenta}',
                        ${b.saldo},
                        '${b.estado}'
                    )">Seleccionar</button>
                </td>
            </tr>
        `;
    });
}

function seleccionarBanco(id, nombre, cuenta, tipo, saldo, estado) {
    document.getElementById("txtIdBanco").value = id;
    document.getElementById("txtNombreBanco").value = nombre;
    document.getElementById("txtNumeroCuenta").value = cuenta;
    document.getElementById("cmbTipoCuenta").value = tipo;
    document.getElementById("txtSaldo").value = saldo;
    document.getElementById("cmbEstado").value = estado;
}

function obtenerBanco() {
    return {
        idBanco: Number(document.getElementById("txtIdBanco").value || 0),
        nombreBanco: document.getElementById("txtNombreBanco").value,
        numeroCuenta: document.getElementById("txtNumeroCuenta").value,
        tipoCuenta: document.getElementById("cmbTipoCuenta").value,
        saldo: Number(document.getElementById("txtSaldo").value),
        estado: document.getElementById("cmbEstado").value
    };
}

function validarBanco() {
    const b = obtenerBanco();

    if (b.nombreBanco.trim() === "" || b.numeroCuenta.trim() === "" || b.tipoCuenta === "" || b.saldo < 0) {
        alert("Complete correctamente todos los campos.");
        return false;
    }

    return true;
}

async function guardarBanco() {
    if (!validarBanco()) return;

    const res = await fetch(API_BANCOS, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerBanco())
    });

    if (res.ok) {
        alert("Banco guardado correctamente.");
        limpiarBanco();
        listarBancos();
    }
}

async function modificarBanco() {
    const id = document.getElementById("txtIdBanco").value;

    if (!id) {
        alert("Seleccione un banco.");
        return;
    }

    if (!validarBanco()) return;

    const res = await fetch(`${API_BANCOS}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerBanco())
    });

    if (res.ok) {
        alert("Banco modificado correctamente.");
        limpiarBanco();
        listarBancos();
    }
}

async function eliminarBanco() {
    const id = document.getElementById("txtIdBanco").value;

    if (!id) {
        alert("Seleccione un banco.");
        return;
    }

    if (!confirm("¿Eliminar banco seleccionado?")) return;

    const res = await fetch(`${API_BANCOS}/${id}`, {
        method: "DELETE"
    });

    if (res.ok) {
        alert("Banco eliminado correctamente.");
        limpiarBanco();
        listarBancos();
    } else {
        alert("No se puede eliminar. Puede estar relacionado con movimientos.");
    }
}

async function buscarBanco() {
    const id = prompt("Ingrese ID del banco:");
    if (!id) return;

    const res = await fetch(`${API_BANCOS}/${id}`);

    if (!res.ok) {
        alert("Banco no encontrado.");
        return;
    }

    const b = await res.json();
    seleccionarBanco(b.idBanco, b.nombreBanco, b.numeroCuenta, b.tipoCuenta, b.saldo, b.estado);
}

function limpiarBanco() {
    document.getElementById("txtIdBanco").value = "";
    document.getElementById("txtNombreBanco").value = "";
    document.getElementById("txtNumeroCuenta").value = "";
    document.getElementById("cmbTipoCuenta").value = "";
    document.getElementById("txtSaldo").value = "";
    document.getElementById("cmbEstado").value = "Activo";
}