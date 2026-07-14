const API_REPORTE = "/api/biblioteca/reportes/libros-autores";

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

    const res = await fetch(`${API_REPORTE}?desde=${desde}&hasta=${hasta}`);
    const datos = await res.json();

    const tabla = document.getElementById("tablaReporte");
    tabla.innerHTML = "";

    let total = 0;

    datos.forEach(r => {
        total += r.totalGenerado;

        tabla.innerHTML += `
            <tr>
                <td>${r.autor}</td>
                <td>${r.libro}</td>
                <td>${r.cantidadPrestada}</td>
                <td>${Number(r.totalGenerado).toFixed(2)}</td>
            </tr>
        `;
    });

    document.getElementById("lblTotal").innerText = total.toFixed(2);

    if (datos.length === 0) {
        alert("No existen préstamos en el rango seleccionado.");
    }
}

function limpiarTabla() {
    document.getElementById("tablaReporte").innerHTML = "";
    document.getElementById("lblTotal").innerText = "0.00";
}

function imprimirReporte() {
    window.print();
}