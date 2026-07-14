const API_REPORTE = "/api/bancos/reportes/saldos";

document.addEventListener("DOMContentLoaded", () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }
});

async function consultarReporte() {
    const res = await fetch(API_REPORTE);
    const datos = await res.json();

    const tabla = document.getElementById("tablaReporte");
    tabla.innerHTML = "";

    let total = 0;

    datos.forEach(r => {
        total += r.saldo;

        tabla.innerHTML += `
            <tr>
                <td>${r.idBanco}</td>
                <td>${r.banco}</td>
                <td>${r.numeroCuenta}</td>
                <td>${r.tipoCuenta}</td>
                <td>${Number(r.saldo).toFixed(2)}</td>
                <td>${r.estado}</td>
            </tr>
        `;
    });

    document.getElementById("lblTotal").innerText = total.toFixed(2);

    if (datos.length === 0) {
        alert("No existen bancos registrados.");
    }
}

function limpiarTabla() {
    document.getElementById("tablaReporte").innerHTML = "";
    document.getElementById("lblTotal").innerText = "0.00";
}

function imprimirReporte() {
    window.print();
}