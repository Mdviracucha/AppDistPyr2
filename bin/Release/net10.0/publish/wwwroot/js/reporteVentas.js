const API_CLIENTES = "/api/facturacion/clientes";
const API_REPORTE = "/api/facturacion/reportes/ventas-cliente";

document.addEventListener("DOMContentLoaded", async () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    await cargarClientes();

    const hoy = new Date().toISOString().split("T")[0];
    document.getElementById("txtDesde").value = hoy.substring(0, 8) + "01";
    document.getElementById("txtHasta").value = hoy;
});

async function cargarClientes() {
    const res = await fetch(API_CLIENTES);
    const clientes = await res.json();

    const combo = document.getElementById("cmbCliente");

    combo.innerHTML = `
        <option value="">-- Buscar / Seleccionar cliente --</option>
    `;

    clientes.forEach(c => {
        combo.innerHTML += `
            <option value="${c.idCliente}">
                ${c.cedulaRuc} - ${c.nombres} ${c.apellidos}
            </option>
        `;
    });
}

async function consultarReporte() {
    const idCliente = document.getElementById("cmbCliente").value;
    const desde = document.getElementById("txtDesde").value;
    const hasta = document.getElementById("txtHasta").value;

    if (idCliente === "") {
        alert("Debe seleccionar un cliente.");
        return;
    }

    if (desde === "" || hasta === "") {
        alert("Debe seleccionar el rango de fechas.");
        return;
    }

    const url = `${API_REPORTE}?idCliente=${idCliente}&desde=${desde}&hasta=${hasta}`;

    const res = await fetch(url);
    const datos = await res.json();

    const tabla = document.getElementById("tablaReporte");
    tabla.innerHTML = "";

    let total = 0;

    datos.forEach(r => {
        total += r.total;

        tabla.innerHTML += `
            <tr>
                <td>${r.idFactura}</td>
                <td>${r.numeroFactura}</td>
                <td>${r.cliente}</td>
                <td>${new Date(r.fecha).toLocaleString()}</td>
                <td>${r.subtotal.toFixed(2)}</td>
                <td>${r.iva.toFixed(2)}</td>
                <td>${r.total.toFixed(2)}</td>
                <td>${r.estado}</td>
            </tr>
        `;
    });

    document.getElementById("lblTotal").innerText = total.toFixed(2);

    if (datos.length === 0) {
        alert("No existen ventas para el cliente y rango seleccionado.");
    }
}

function limpiarTabla() {
    document.getElementById("tablaReporte").innerHTML = "";
    document.getElementById("lblTotal").innerText = "0.00";
    document.getElementById("cmbCliente").value = "";
}

function imprimirReporte() {
    window.print();
}