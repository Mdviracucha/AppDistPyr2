const API_BANCOS = "/api/bancos";
const API_REPORTE = "/api/bancos/reportes/movimientos-banco";

document.addEventListener("DOMContentLoaded", async () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    await cargarBancos();

    const hoy = new Date().toISOString().split("T")[0];
    document.getElementById("txtDesde").value = hoy.substring(0, 8) + "01";
    document.getElementById("txtHasta").value = hoy;
});

async function cargarBancos() {
    const res = await fetch(API_BANCOS);
    const bancos = await res.json();

    const combo = document.getElementById("cmbBanco");

    combo.innerHTML = `
        <option value="">-- Buscar / Seleccionar banco --</option>
    `;

    bancos.forEach(b => {
        combo.innerHTML += `
            <option value="${b.idBanco}">
                ${b.nombreBanco} - ${b.numeroCuenta}
            </option>
        `;
    });
}

async function consultarReporte() {
    const idBanco = document.getElementById("cmbBanco").value;
    const desde = document.getElementById("txtDesde").value;
    const hasta = document.getElementById("txtHasta").value;

    if (idBanco === "") {
        alert("Debe seleccionar un banco.");
        return;
    }

    if (desde === "" || hasta === "") {
        alert("Debe seleccionar el rango de fechas.");
        return;
    }

    const url = `${API_REPORTE}?idBanco=${idBanco}&desde=${desde}&hasta=${hasta}`;

    const res = await fetch(url);
    const datos = await res.json();

    const tabla = document.getElementById("tablaReporte");
    tabla.innerHTML = "";

    let total = 0;

    datos.forEach(r => {
        total += r.valor;

        tabla.innerHTML += `
            <tr>
                <td>${r.banco}</td>
                <td>${r.origen}</td>
                <td>${r.numeroDocumento}</td>
                <td>${Number(r.valor).toFixed(2)}</td>
                <td>${new Date(r.fecha).toLocaleString()}</td>
                <td>${r.estado}</td>
            </tr>
        `;
    });

    document.getElementById("lblTotal").innerText = total.toFixed(2);

    if (datos.length === 0) {
        alert("No existen movimientos para el banco y rango seleccionado.");
    }
}

function limpiarTabla() {
    document.getElementById("tablaReporte").innerHTML = "";
    document.getElementById("lblTotal").innerText = "0.00";
    document.getElementById("cmbBanco").value = "";
}

function imprimirReporte() {
    window.print();
}