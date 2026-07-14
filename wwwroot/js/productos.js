const API_PRODUCTOS = "/api/facturacion/productos";

document.addEventListener("DOMContentLoaded", () => {
    validarSesion();
    listarProductos();
});

function validarSesion() {
    const usuario = localStorage.getItem("usuarioNombre");

    if (!usuario) {
        window.location.href = "../login.html";
    }
}

async function listarProductos() {
    const respuesta = await fetch(API_PRODUCTOS);
    const productos = await respuesta.json();

    const tabla = document.getElementById("tablaProductos");
    tabla.innerHTML = "";

    productos.forEach(p => {
        tabla.innerHTML += `
            <tr>
                <td>${p.idProducto}</td>
                <td>${p.codigo}</td>
                <td>${p.nombre}</td>
                <td>${p.precioUnitario}</td>
                <td>${p.stock}</td>
                <td>${p.estado}</td>
                <td>
                    <button onclick="seleccionarProducto(
                        ${p.idProducto},
                        '${p.codigo}',
                        '${p.nombre}',
                        ${p.precioUnitario},
                        ${p.stock},
                        '${p.estado}'
                    )">
                        Seleccionar
                    </button>
                </td>
            </tr>
        `;
    });
}

function seleccionarProducto(id, codigo, nombre, precio, stock, estado) {
    document.getElementById("txtIdProducto").value = id;
    document.getElementById("txtCodigo").value = codigo;
    document.getElementById("txtNombre").value = nombre;
    document.getElementById("txtPrecioUnitario").value = precio;
    document.getElementById("txtStock").value = stock;
    document.getElementById("cmbEstado").value = estado;
}

function obtenerDatosProducto() {
    return {
        idProducto: Number(document.getElementById("txtIdProducto").value || 0),
        codigo: document.getElementById("txtCodigo").value,
        nombre: document.getElementById("txtNombre").value,
        precioUnitario: Number(document.getElementById("txtPrecioUnitario").value),
        stock: Number(document.getElementById("txtStock").value),
        estado: document.getElementById("cmbEstado").value
    };
}

function validarFormulario() {
    const producto = obtenerDatosProducto();

    if (
        producto.codigo.trim() === "" ||
        producto.nombre.trim() === "" ||
        producto.precioUnitario <= 0 ||
        producto.stock < 0
    ) {
        alert("Complete correctamente todos los campos.");
        return false;
    }

    return true;
}

async function guardarProducto() {
    if (!validarFormulario()) return;

    const respuesta = await fetch(API_PRODUCTOS, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerDatosProducto())
    });

    if (respuesta.ok) {
        alert("Producto guardado correctamente.");
        limpiarFormulario();
        listarProductos();
    } else {
        alert("No se pudo guardar el producto.");
    }
}

async function modificarProducto() {
    const id = document.getElementById("txtIdProducto").value;

    if (!id) {
        alert("Seleccione un producto primero.");
        return;
    }

    if (!validarFormulario()) return;

    const respuesta = await fetch(`${API_PRODUCTOS}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerDatosProducto())
    });

    if (respuesta.ok) {
        alert("Producto modificado correctamente.");
        limpiarFormulario();
        listarProductos();
    } else {
        alert("No se pudo modificar el producto.");
    }
}

async function eliminarProducto() {
    const id = document.getElementById("txtIdProducto").value;

    if (!id) {
        alert("Seleccione un producto primero.");
        return;
    }

    if (!confirm("¿Está seguro de eliminar este producto?")) return;

    const respuesta = await fetch(`${API_PRODUCTOS}/${id}`, {
        method: "DELETE"
    });

    if (respuesta.ok) {
        alert("Producto eliminado correctamente.");
        limpiarFormulario();
        listarProductos();
    } else {
        alert("No se pudo eliminar el producto.");
    }
}

async function buscarProducto() {
    const id = prompt("Ingrese el ID del producto:");

    if (!id) return;

    const respuesta = await fetch(`${API_PRODUCTOS}/${id}`);

    if (!respuesta.ok) {
        alert("Producto no encontrado.");
        return;
    }

    const p = await respuesta.json();

    seleccionarProducto(
        p.idProducto,
        p.codigo,
        p.nombre,
        p.precioUnitario,
        p.stock,
        p.estado
    );
}

function limpiarFormulario() {
    document.getElementById("txtIdProducto").value = "";
    document.getElementById("txtCodigo").value = "";
    document.getElementById("txtNombre").value = "";
    document.getElementById("txtPrecioUnitario").value = "";
    document.getElementById("txtStock").value = "";
    document.getElementById("cmbEstado").value = "activo";
}