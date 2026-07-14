const API_REPORTE = "/api/biblioteca/reportes/libros-entrega-dia";

document.addEventListener("DOMContentLoaded", () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    const hoy = new Date().toISOString().split("T")[0];
    document.getElementById("txtFecha").value = hoy;
});

async function consultarReporte() {
    const fecha = document.getElementById("txtFecha").value;

    if (fecha === "") {
        alert("Debe seleccionar una fecha.");
        return;
    }

    const res = await fetch(`${API_REPORTE}?fecha=${fecha}`);
    const datos = await res.json();

    const tabla = document.getElementById("tablaReporte");
    tabla.innerHTML = "";

    let total = 0;

    datos.forEach(r => {
        total += r.subtotal;

        tabla.innerHTML += `
            <tr>
                <td>${r.numeroPrestamo}</td>
                <td>${r.libro}</td>
                <td>${r.cantidad}</td>
                <td>${new Date(r.fechaEntrega).toLocaleDateString()}</td>
                <td>${Number(r.valorUnitario).toFixed(2)}</td>
                <td>${Number(r.subtotal).toFixed(2)}</td>
                <td>${r.estado}</td>
            </tr>
        `;
    });

    document.getElementById("lblTotal").innerText = total.toFixed(2);

    if (datos.length === 0) {
        alert("No existen libros a entregar en la fecha seleccionada.");
    }
}

function limpiarTabla() {
    document.getElementById("tablaReporte").innerHTML = "";
    document.getElementById("lblTotal").innerText = "0.00";
}

function imprimirReporte() {
    window.print();
}