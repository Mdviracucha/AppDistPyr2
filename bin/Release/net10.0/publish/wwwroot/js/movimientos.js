const API_BANCOS = "/api/bancos";
const API_TIPOS = "/api/bancos/tipos-movimiento";
const API_MOVIMIENTOS = "/api/bancos/movimientos";
const API_SALDOS = "/api/bancos/reportes/saldos";
const API_IMPORTAR_COLA = "/api/bancos/movimientos/importar-cola";
const API_COLA_PENDIENTES = "/api/bancos/movimientos/cola-pendientes";

let bancos = [];
let tipos = [];

document.addEventListener("DOMContentLoaded", async () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    await cargarBancos();
    await cargarTiposMovimiento();
    await listarMovimientos();
    await listarSaldos();
    await consultarPendientesCola();
});

async function cargarBancos() {
    const res = await fetch(API_BANCOS);
    bancos = await res.json();

    const combo = document.getElementById("cmbBanco");

    combo.innerHTML = `
        <option value="">-- Seleccione banco --</option>
    `;

    bancos
        .filter(b => b.estado.toLowerCase() === "activo")
        .forEach(b => {
            combo.innerHTML += `
                <option value="${b.idBanco}">
                    ${b.nombreBanco} - ${b.numeroCuenta}
                </option>
            `;
        });
}

async function cargarTiposMovimiento() {
    const res = await fetch(API_TIPOS);
    tipos = await res.json();

    const combo = document.getElementById("cmbTipoMovimiento");

    combo.innerHTML = `
        <option value="">-- Seleccione tipo movimiento --</option>
    `;

    tipos
        .filter(t => t.estado.toLowerCase() === "activo")
        .forEach(t => {
            combo.innerHTML += `
                <option value="${t.idTipoMovimiento}">
                    ${t.nombre} (${t.tipo})
                </option>
            `;
        });
}

function obtenerMovimiento() {
    return {
        idBanco: Number(document.getElementById("cmbBanco").value),
        idTipoMovimiento: Number(document.getElementById("cmbTipoMovimiento").value),
        origen: document.getElementById("cmbOrigen").value,
        numeroDocumento: document.getElementById("txtNumeroDocumento").value,
        valor: Number(document.getElementById("txtValor").value)
    };
}

function validarMovimiento() {
    const m = obtenerMovimiento();

    if (!m.idBanco) {
        alert("Debe seleccionar un banco.");
        return false;
    }

    if (!m.idTipoMovimiento) {
        alert("Debe seleccionar un tipo de movimiento.");
        return false;
    }

    if (m.origen.trim() === "") {
        alert("Debe seleccionar el origen.");
        return false;
    }

    if (m.numeroDocumento.trim() === "") {
        alert("Debe ingresar el número de documento.");
        return false;
    }

    if (m.valor <= 0) {
        alert("El valor debe ser mayor a cero.");
        return false;
    }

    return true;
}

async function registrarMovimiento() {
    if (!validarMovimiento()) return;

    const res = await fetch(API_MOVIMIENTOS, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(obtenerMovimiento())
    });

    const data = await res.json();

    if (res.ok) {
        alert("Movimiento registrado correctamente.");
        limpiarMovimiento();
        await listarMovimientos();
        await listarSaldos();
    } else {
        alert(data.mensaje || "No se pudo registrar el movimiento.");
    }
}

async function listarMovimientos() {
    const res = await fetch(API_MOVIMIENTOS);
    const movimientos = await res.json();

    const tabla = document.getElementById("tablaMovimientos");
    tabla.innerHTML = "";

    movimientos.forEach(m => {
        tabla.innerHTML += `
            <tr>
                <td>${m.idMovimiento}</td>
                <td>${m.banco}</td>
                <td>${m.tipoMovimiento}</td>
                <td>${m.origen}</td>
                <td>${m.numeroDocumento}</td>
                <td>${Number(m.valor).toFixed(2)}</td>
                <td>${new Date(m.fecha).toLocaleString()}</td>
                <td>${m.estado}</td>
            </tr>
        `;
    });
}

async function listarSaldos() {
    const res = await fetch(API_SALDOS);
    const saldos = await res.json();

    const tabla = document.getElementById("tablaSaldos");
    tabla.innerHTML = "";

    saldos.forEach(s => {
        tabla.innerHTML += `
            <tr>
                <td>${s.idBanco}</td>
                <td>${s.banco}</td>
                <td>${s.numeroCuenta}</td>
                <td>${s.tipoCuenta}</td>
                <td>${Number(s.saldo).toFixed(2)}</td>
                <td>${s.estado}</td>
            </tr>
        `;
    });
}

function limpiarMovimiento() {
    document.getElementById("cmbBanco").value = "";
    document.getElementById("cmbTipoMovimiento").value = "";
    document.getElementById("cmbOrigen").value = "";
    document.getElementById("txtNumeroDocumento").value = "";
    document.getElementById("txtValor").value = "";
}
async function consultarPendientesCola() {
    try {
        const res = await fetch(API_COLA_PENDIENTES);
        const data = await res.json();

        if (!res.ok) {
            throw new Error(
                data.mensaje || "No se pudo consultar la cola."
            );
        }

        document.getElementById(
            "lblPendientesCola"
        ).innerText = data.mensajesPendientes;
    } catch (error) {
        document.getElementById(
            "lblPendientesCola"
        ).innerText = "?";

        console.error(error);
    }
}

async function importarTransacciones() {
    const pendientes = Number(
        document.getElementById(
            "lblPendientesCola"
        ).innerText
    );

    if (pendientes === 0) {
        alert("No existen transacciones pendientes para importar.");
        return;
    }

    const confirmar = confirm(
        `Se importarán ${pendientes} transacción(es) desde RabbitMQ. ¿Desea continuar?`
    );

    if (!confirmar) return;

    try {
        const res = await fetch(API_IMPORTAR_COLA, {
            method: "POST"
        });

        const data = await res.json();

        if (!res.ok) {
            throw new Error(
                data.mensaje ||
                "No se pudo importar las transacciones."
            );
        }

        alert(data.mensaje);

        await consultarPendientesCola();
        await listarMovimientos();
        await listarSaldos();
        await cargarBancos();
    } catch (error) {
        alert(error.message);
    }
}