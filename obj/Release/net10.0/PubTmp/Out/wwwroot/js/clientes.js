const API_CLIENTES = "/api/facturacion/clientes";

document.addEventListener("DOMContentLoaded", () => {
    validarSesion();
    listarClientes();
});

function validarSesion() {
    const usuario = localStorage.getItem("usuarioNombre");

    if (!usuario) {
        window.location.href = "../login.html";
    }
}

async function listarClientes() {
    const respuesta = await fetch(API_CLIENTES);
    const clientes = await respuesta.json();

    const tabla = document.getElementById("tablaClientes");
    tabla.innerHTML = "";

    clientes.forEach(c => {
        tabla.innerHTML += `
            <tr>
                <td>${c.idCliente}</td>
                <td>${c.cedulaRuc}</td>
                <td>${c.nombres}</td>
                <td>${c.apellidos}</td>
                <td>${c.telefono}</td>
                <td>${c.direccion}</td>
                <td>
                    <button onclick="seleccionarCliente(
                        ${c.idCliente},
                        '${c.cedulaRuc}',
                        '${c.nombres}',
                        '${c.apellidos}',
                        '${c.telefono}',
                        '${c.direccion}'
                    )">
                        Seleccionar
                    </button>
                </td>
            </tr>
        `;
    });
}

function seleccionarCliente(id, cedulaRuc, nombres, apellidos, telefono, direccion) {
    document.getElementById("txtIdCliente").value = id;
    document.getElementById("txtCedulaRuc").value = cedulaRuc;
    document.getElementById("txtNombres").value = nombres;
    document.getElementById("txtApellidos").value = apellidos;
    document.getElementById("txtTelefono").value = telefono;
    document.getElementById("txtDireccion").value = direccion;
}

function obtenerDatosCliente() {
    return {
        idCliente: Number(document.getElementById("txtIdCliente").value || 0),
        cedulaRuc: document.getElementById("txtCedulaRuc").value,
        nombres: document.getElementById("txtNombres").value,
        apellidos: document.getElementById("txtApellidos").value,
        telefono: document.getElementById("txtTelefono").value,
        direccion: document.getElementById("txtDireccion").value
    };
}

function validarFormulario() {
    const cliente = obtenerDatosCliente();

    if (
        cliente.cedulaRuc.trim() === "" ||
        cliente.nombres.trim() === "" ||
        cliente.apellidos.trim() === "" ||
        cliente.telefono.trim() === "" ||
        cliente.direccion.trim() === ""
    ) {
        alert("Debe completar todos los campos.");
        return false;
    }

    return true;
}

async function guardarCliente() {
    if (!validarFormulario()) return;

    const respuesta = await fetch(API_CLIENTES, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(obtenerDatosCliente())
    });

    if (respuesta.ok) {
        alert("Cliente guardado correctamente.");
        limpiarFormulario();
        listarClientes();
    } else {
        alert("No se pudo guardar el cliente.");
    }
}

async function modificarCliente() {
    const id = document.getElementById("txtIdCliente").value;

    if (!id) {
        alert("Seleccione un cliente primero.");
        return;
    }

    if (!validarFormulario()) return;

    const respuesta = await fetch(`${API_CLIENTES}/${id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(obtenerDatosCliente())
    });

    if (respuesta.ok) {
        alert("Cliente modificado correctamente.");
        limpiarFormulario();
        listarClientes();
    } else {
        alert("No se pudo modificar el cliente.");
    }
}

async function eliminarCliente() {
    const id = document.getElementById("txtIdCliente").value;

    if (!id) {
        alert("Seleccione un cliente primero.");
        return;
    }

    const confirmar = confirm("¿Está seguro de eliminar este cliente?");

    if (!confirmar) return;

    const respuesta = await fetch(`${API_CLIENTES}/${id}`, {
        method: "DELETE"
    });

    if (respuesta.ok) {
        alert("Cliente eliminado correctamente.");
        limpiarFormulario();
        listarClientes();
    } else {
        alert("No se pudo eliminar el cliente.");
    }
}

async function buscarCliente() {
    const id = prompt("Ingrese el ID del cliente:");

    if (!id) return;

    const respuesta = await fetch(`${API_CLIENTES}/${id}`);

    if (!respuesta.ok) {
        alert("Cliente no encontrado.");
        return;
    }

    const c = await respuesta.json();

    seleccionarCliente(
        c.idCliente,
        c.cedulaRuc,
        c.nombres,
        c.apellidos,
        c.telefono,
        c.direccion
    );
}

function limpiarFormulario() {
    document.getElementById("txtIdCliente").value = "";
    document.getElementById("txtCedulaRuc").value = "";
    document.getElementById("txtNombres").value = "";
    document.getElementById("txtApellidos").value = "";
    document.getElementById("txtTelefono").value = "";
    document.getElementById("txtDireccion").value = "";
}