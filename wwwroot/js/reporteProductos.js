const API_REPORTE = "/api/facturacion/reportes/productos-vendidos";

document.addEventListener("DOMContentLoaded", () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    const hoy = new Date().toISOString().split("T")[0];
    document.getElementById("txtDesde").value = hoy.substring(0, 8) + "01";
    document.getElementById("txtHasta").value = hoy;
});

async function consultarReporte() {
    const desde = document.getElementById("txtDesde").value;
    const hasta = document.getElementById("txtHasta").value;

    if (desde === "" || hasta === "") {
        alert("Debe seleccionar el rango de fechas.");
        return;
    }

    const url = `${API_REPORTE}?desde=${desde}&hasta=${hasta}`;

    const res = await fetch(url);
    const datos = await res.json();

    const tabla = document.getElementById("tablaReporte");
    tabla.innerHTML = "";

    let totalGeneral = 0;

    datos.forEach(r => {
        totalGeneral += r.totalVendido;

        tabla.innerHTML += `
            <tr>
                <td>${r.idProducto}</td>
                <td>${r.producto}</td>
                <td>${r.cantidadVendida}</td>
                <td>${r.totalVendido.toFixed(2)}</td>
            </tr>
        `;
    });

    document.getElementById("lblTotal").innerText = totalGeneral.toFixed(2);

    if (datos.length === 0) {
        alert("No existen productos vendidos en el rango seleccionado.");
    }
}

function limpiarTabla() {
    document.getElementById("tablaReporte").innerHTML = "";
    document.getElementById("lblTotal").innerText = "0.00";
}

function imprimirReporte() {
    window.print();
}