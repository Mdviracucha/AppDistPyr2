const API_LIBROS = "/api/biblioteca/libros";
const API_BANCOS = "/api/bancos";
const API_PRESTAMOS = "/api/biblioteca/prestamos";

let libros = [];
let bancos = [];
let detalle = [];

document.addEventListener("DOMContentLoaded", async () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    await cargarBancos();
    await cargarLibros();
    await listarPrestamos();

    const hoy = new Date().toISOString().split("T")[0];
    document.getElementById("txtFechaEntrega").value = hoy;

    mostrarDatosLibro();
});

async function cargarBancos() {
    const res = await fetch(API_BANCOS);
    bancos = await res.json();

    const combo = document.getElementById("cmbBanco");
    combo.innerHTML = `<option value="">-- Seleccione banco --</option>`;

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

async function cargarLibros() {
    const res = await fetch(API_LIBROS);
    libros = await res.json();

    const combo = document.getElementById("cmbLibro");
    combo.innerHTML = `<option value="">-- Seleccione libro --</option>`;

    libros
        .filter(l => l.estado.toLowerCase() === "activo" && l.stock > 0)
        .forEach(l => {
            combo.innerHTML += `
                <option value="${l.idLibro}">
                    ${l.isbn} - ${l.titulo}
                </option>
            `;
        });
}

function obtenerLibroSeleccionado() {
    const idLibro = Number(document.getElementById("cmbLibro").value);
    return libros.find(l => l.idLibro === idLibro);
}

function mostrarDatosLibro() {
    const libro = obtenerLibroSeleccionado();

    if (!libro) {
        document.getElementById("txtValorPrestamo").value = "";
        document.getElementById("txtStock").value = "";
        document.getElementById("txtSubtotalLinea").value = "";
        return;
    }

    const cantidad = Number(document.getElementById("txtCantidad").value || 1);
    const subtotal = libro.valorPrestamo * cantidad;

    document.getElementById("txtValorPrestamo").value = Number(libro.valorPrestamo).toFixed(2);
    document.getElementById("txtStock").value = libro.stock;
    document.getElementById("txtSubtotalLinea").value = subtotal.toFixed(2);
}

document.getElementById("txtCantidad").addEventListener("input", mostrarDatosLibro);

function agregarDetalle() {
    const libro = obtenerLibroSeleccionado();
    const cantidad = Number(document.getElementById("txtCantidad").value);
    const fechaEntrega = document.getElementById("txtFechaEntrega").value;

    if (!libro) {
        alert("Debe seleccionar un libro.");
        return;
    }

    if (cantidad <= 0) {
        alert("La cantidad debe ser mayor a cero.");
        return;
    }

    if (cantidad > libro.stock) {
        alert("No existe stock suficiente.");
        return;
    }

    if (fechaEntrega === "") {
        alert("Debe seleccionar la fecha de entrega.");
        return;
    }

    const existe = detalle.find(d => d.idLibro === libro.idLibro);

    if (existe) {
        alert("Este libro ya fue agregado.");
        return;
    }

    detalle.push({
        idLibro: libro.idLibro,
        titulo: libro.titulo,
        cantidad: cantidad,
        fechaEntrega: fechaEntrega,
        valorUnitario: Number(libro.valorPrestamo),
        subtotal: Number(libro.valorPrestamo) * cantidad
    });

    renderDetalle();
}

function renderDetalle() {
    const tabla = document.getElementById("tablaDetalle");
    tabla.innerHTML = "";

    detalle.forEach((d, index) => {
        tabla.innerHTML += `
            <tr>
                <td>${d.titulo}</td>
                <td>${d.cantidad}</td>
                <td>${d.fechaEntrega}</td>
                <td>${d.valorUnitario.toFixed(2)}</td>
                <td>${d.subtotal.toFixed(2)}</td>
                <td><button onclick="quitarDetalle(${index})">Quitar</button></td>
            </tr>
        `;
    });

    calcularTotales();
}

function quitarDetalle(index) {
    detalle.splice(index, 1);
    renderDetalle();
}

function calcularTotales() {
    const subtotal = detalle.reduce((acc, item) => acc + item.subtotal, 0);
    const iva = subtotal * 0.15;
    const total = subtotal + iva;

    document.getElementById("lblSubtotal").innerText = subtotal.toFixed(2);
    document.getElementById("lblIva").innerText = iva.toFixed(2);
    document.getElementById("lblTotal").innerText = total.toFixed(2);
}

async function guardarPrestamo() {
    const descripcion = document.getElementById("txtDescripcion").value;
    const idBanco = document.getElementById("cmbBanco").value;

    if (descripcion.trim() === "") {
        alert("Debe ingresar una descripción.");
        return;
    }

    if (idBanco === "") {
        alert("Debe seleccionar un banco.");
        return;
    }

    if (detalle.length === 0) {
        alert("Debe agregar al menos un libro.");
        return;
    }

    const dto = {
        descripcion: descripcion,
        idBanco: Number(idBanco),
        detalle: detalle.map(d => ({
            idLibro: d.idLibro,
            cantidad: d.cantidad,
            fechaEntrega: d.fechaEntrega
        }))
    };

    const res = await fetch(API_PRESTAMOS, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(dto)
    });

    const data = await res.json();

    if (res.ok) {
        alert(`Préstamo guardado correctamente: ${data.numeroPrestamo}`);

        limpiarPrestamo();

        await cargarLibros();
        await listarPrestamos();
    } else {
        alert(data.mensaje || "No se pudo guardar el préstamo.");
    }
}

async function listarPrestamos() {
    const res = await fetch(API_PRESTAMOS);
    const prestamos = await res.json();

    const tabla = document.getElementById("tablaPrestamos");
    tabla.innerHTML = "";

    prestamos.forEach(p => {
        const banco = bancos.find(b => b.idBanco === p.idBanco);
        const nombreBanco = banco ? banco.nombreBanco : p.idBanco;

        tabla.innerHTML += `
            <tr>
                <td>${p.idPrestamo}</td>
                <td>${p.numeroPrestamo}</td>
                <td>${new Date(p.fechaPrestamo).toLocaleString()}</td>
                <td>${p.descripcion}</td>
                <td>${nombreBanco}</td>
                <td>${Number(p.total).toFixed(2)}</td>
                <td>${p.estado}</td>
            </tr>
        `;
    });
}

function limpiarPrestamo() {
    detalle = [];

    document.getElementById("txtDescripcion").value = "";
    document.getElementById("cmbBanco").value = "";
    document.getElementById("cmbLibro").value = "";
    document.getElementById("txtCantidad").value = 1;

    const hoy = new Date().toISOString().split("T")[0];
    document.getElementById("txtFechaEntrega").value = hoy;

    document.getElementById("txtValorPrestamo").value = "";
    document.getElementById("txtStock").value = "";
    document.getElementById("txtSubtotalLinea").value = "";

    renderDetalle();
}