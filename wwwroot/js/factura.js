const API_CLIENTES = "/api/facturacion/clientes";
const API_PRODUCTOS = "/api/facturacion/productos";
const API_BANCOS = "/api/bancos";
const API_FACTURAS = "/api/facturacion/facturas";

let clientes = [];
let productos = [];
let bancos = [];
let detalle = [];
let idFacturaSeleccionada = null;

document.addEventListener("DOMContentLoaded", async () => {
    validarSesion();

    await cargarClientes();
    await cargarBancos();
    await cargarProductos();
    await listarFacturas();

    mostrarDatosProducto();
});

function validarSesion() {
    const usuario = localStorage.getItem("usuarioNombre");

    if (!usuario) {
        window.location.href = "../login.html";
    }
}

async function cargarClientes() {
    const res = await fetch(API_CLIENTES);
    clientes = await res.json();

    const combo = document.getElementById("cmbCliente");
    combo.innerHTML = "";

    clientes.forEach(c => {
        combo.innerHTML += `
            <option value="${c.idCliente}">
                ${c.cedulaRuc} - ${c.nombres} ${c.apellidos}
            </option>
        `;
    });
}

async function cargarBancos() {
    const res = await fetch(API_BANCOS);
    bancos = await res.json();

    const combo = document.getElementById("cmbBanco");
    combo.innerHTML = "";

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

async function cargarProductos() {
    const res = await fetch(API_PRODUCTOS);
    productos = await res.json();

    const combo = document.getElementById("cmbProducto");
    combo.innerHTML = "";

    productos
        .filter(p => p.estado.toLowerCase() === "activo" && p.stock > 0)
        .forEach(p => {
            combo.innerHTML += `
                <option value="${p.idProducto}">
                    ${p.codigo} - ${p.nombre}
                </option>
            `;
        });
}

function obtenerProductoSeleccionado() {
    const idProducto = Number(document.getElementById("cmbProducto").value);
    return productos.find(p => p.idProducto === idProducto);
}

function mostrarDatosProducto() {
    const producto = obtenerProductoSeleccionado();

    if (!producto) return;

    const cantidad = Number(document.getElementById("txtCantidad").value || 1);
    const subtotal = producto.precioUnitario * cantidad;

    document.getElementById("txtPrecio").value = producto.precioUnitario.toFixed(2);
    document.getElementById("txtStock").value = producto.stock;
    document.getElementById("txtSubtotalLinea").value = subtotal.toFixed(2);
}

document.getElementById("txtCantidad").addEventListener("input", mostrarDatosProducto);

function agregarDetalle() {
    const producto = obtenerProductoSeleccionado();
    const cantidad = Number(document.getElementById("txtCantidad").value);

    if (!producto) {
        alert("Seleccione un producto.");
        return;
    }

    if (cantidad <= 0) {
        alert("La cantidad debe ser mayor a cero.");
        return;
    }

    if (cantidad > producto.stock) {
        alert("No existe stock suficiente.");
        return;
    }

    const existe = detalle.find(d => d.idProducto === producto.idProducto);

    if (existe) {
        alert("Este producto ya fue agregado. Quite la línea y vuelva a agregarla si desea cambiar la cantidad.");
        return;
    }

    detalle.push({
        idProducto: producto.idProducto,
        nombre: producto.nombre,
        cantidad: cantidad,
        precioUnitario: producto.precioUnitario,
        subtotal: producto.precioUnitario * cantidad
    });

    renderDetalle();
}

function renderDetalle() {
    const tabla = document.getElementById("tablaDetalle");
    tabla.innerHTML = "";

    detalle.forEach((d, index) => {
        tabla.innerHTML += `
            <tr>
                <td>${d.nombre}</td>
                <td>${d.cantidad}</td>
                <td>${d.precioUnitario.toFixed(2)}</td>
                <td>${d.subtotal.toFixed(2)}</td>
                <td>
                    <button onclick="quitarDetalle(${index})">Quitar</button>
                </td>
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

async function guardarFactura() {
    if (detalle.length === 0) {
        alert("Debe agregar al menos un producto.");
        return;
    }

    const dto = {
        idCliente: Number(document.getElementById("cmbCliente").value),
        idBanco: Number(document.getElementById("cmbBanco").value),
        formaPago: document.getElementById("cmbFormaPago").value,
        detalle: detalle.map(d => ({
            idProducto: d.idProducto,
            cantidad: d.cantidad
        }))
    };

    const res = await fetch(API_FACTURAS, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(dto)
    });

    const data = await res.json();

    if (res.ok) {
        alert(`Factura guardada correctamente: ${data.numeroFactura}`);

        limpiarFactura();

        await cargarProductos();
        await listarFacturas();
    } else {
        alert(data.mensaje || "No se pudo guardar la factura.");
    }
}

async function listarFacturas() {
    const res = await fetch(API_FACTURAS);
    const facturas = await res.json();

    const tabla = document.getElementById("tablaFacturas");
    tabla.innerHTML = "";

    facturas.forEach(f => {
        tabla.innerHTML += `
            <tr>
                <td>${f.idFactura}</td>
                <td>${f.numeroFactura}</td>
                <td>${f.cliente}</td>
                <td>${new Date(f.fecha).toLocaleString()}</td>
                <td>${f.total.toFixed(2)}</td>
                <td>${f.estado}</td>
                <td>
                    <button onclick="seleccionarFactura(${f.idFactura})">Seleccionar</button>
                </td>
            </tr>
        `;
    });
}

async function seleccionarFactura(id) {
    const res = await fetch(`${API_FACTURAS}/${id}`);

    if (!res.ok) {
        alert("Factura no encontrada.");
        return;
    }

    const factura = await res.json();

    idFacturaSeleccionada = factura.idFactura;

    detalle = factura.detalle.map(d => ({
        idProducto: 0,
        nombre: d.producto,
        cantidad: d.cantidad,
        precioUnitario: d.precioUnitario,
        subtotal: d.subtotal
    }));

    renderDetalle();

    alert(`Factura seleccionada: ${factura.numeroFactura}`);
}

async function buscarFactura() {
    const id = prompt("Ingrese el ID de la factura:");

    if (!id) return;

    await seleccionarFactura(id);
}

async function anularFactura() {
    if (!idFacturaSeleccionada) {
        alert("Seleccione una factura primero.");
        return;
    }

    if (!confirm("¿Está seguro de anular la factura seleccionada?")) return;

    const res = await fetch(`${API_FACTURAS}/${idFacturaSeleccionada}/anular`, {
        method: "PUT"
    });

    const data = await res.json();

    if (res.ok) {
        alert(data.mensaje || "Factura anulada correctamente.");

        limpiarFactura();

        await cargarProductos();
        await listarFacturas();
    } else {
        alert(data.mensaje || "No se pudo anular la factura.");
    }
}

function limpiarFactura() {
    detalle = [];
    idFacturaSeleccionada = null;

    document.getElementById("txtCantidad").value = 1;
    document.getElementById("txtPrecio").value = "";
    document.getElementById("txtStock").value = "";
    document.getElementById("txtSubtotalLinea").value = "";

    renderDetalle();
    mostrarDatosProducto();
}