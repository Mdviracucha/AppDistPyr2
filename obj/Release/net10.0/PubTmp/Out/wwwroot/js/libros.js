const API_LIBROS = "/api/biblioteca/libros";
const API_AUTORES = "/api/biblioteca/autores";

let autores = [];

document.addEventListener("DOMContentLoaded", async () => {
    if (!localStorage.getItem("usuarioNombre")) {
        window.location.href = "../login.html";
        return;
    }

    await cargarAutores();
    await listarLibros();
});

async function cargarAutores() {
    const res = await fetch(API_AUTORES);
    autores = await res.json();

    const combo = document.getElementById("cmbAutor");
    combo.innerHTML = `<option value="">-- Seleccione autor --</option>`;

    autores.forEach(a => {
        combo.innerHTML += `
            <option value="${a.idAutor}">
                ${a.nombre} ${a.apellido}
            </option>
        `;
    });
}

async function listarLibros() {
    const res = await fetch(API_LIBROS);
    const libros = await res.json();

    const tabla = document.getElementById("tablaLibros");
    tabla.innerHTML = "";

    libros.forEach(l => {
        const autor = autores.find(a => a.idAutor === l.idAutor);
        const nombreAutor = autor ? `${autor.nombre} ${autor.apellido}` : "Autor no encontrado";

        tabla.innerHTML += `
            <tr>
                <td>${l.idLibro}</td>
                <td>${l.isbn}</td>
                <td>${l.titulo}</td>
                <td>${nombreAutor}</td>
                <td>${Number(l.valorPrestamo).toFixed(2)}</td>
                <td>${l.stock}</td>
                <td>${l.estado}</td>
                <td>
                    <button onclick="seleccionarLibro(
                        ${l.idLibro},
                        '${l.isbn}',
                        '${l.titulo}',
                        ${l.idAutor},
                        ${l.valorPrestamo},
                        ${l.stock},
                        '${l.estado}'
                    )">Seleccionar</button>
                </td>
            </tr>
        `;
    });
}

function seleccionarLibro(id, isbn, titulo, idAutor, valor, stock, estado) {
    document.getElementById("txtIdLibro").value = id;
    document.getElementById("txtISBN").value = isbn;
    document.getElementById("txtTitulo").value = titulo;
    document.getElementById("cmbAutor").value = idAutor;
    document.getElementById("txtValorPrestamo").value = valor;
    document.getElementById("txtStock").value = stock;
    document.getElementById("cmbEstado").value = estado;
}

function obtenerLibro() {
    return {
        idLibro: Number(document.getElementById("txtIdLibro").value || 0),
        isbn: document.getElementById("txtISBN").value,
        titulo: document.getElementById("txtTitulo").value,
        idAutor: Number(document.getElementById("cmbAutor").value),
        valorPrestamo: Number(document.getElementById("txtValorPrestamo").value),
        stock: Number(document.getElementById("txtStock").value),
        estado: document.getElementById("cmbEstado").value
    };
}

function validarLibro() {
    const l = obtenerLibro();

    if (
        l.isbn.trim() === "" ||
        l.titulo.trim() === "" ||
        !l.idAutor ||
        l.valorPrestamo <= 0 ||
        l.stock < 0
    ) {
        alert("Complete correctamente todos los campos.");
        return false;
    }

    return true;
}

async function guardarLibro() {
    if (!validarLibro()) return;

    const res = await fetch(API_LIBROS, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerLibro())
    });

    if (res.ok) {
        alert("Libro guardado correctamente.");
        limpiarLibro();
        await listarLibros();
    } else {
        alert("No se pudo guardar el libro.");
    }
}

async function modificarLibro() {
    const id = document.getElementById("txtIdLibro").value;

    if (!id) {
        alert("Seleccione un libro.");
        return;
    }

    if (!validarLibro()) return;

    const res = await fetch(`${API_LIBROS}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(obtenerLibro())
    });

    if (res.ok) {
        alert("Libro modificado correctamente.");
        limpiarLibro();
        await listarLibros();
    } else {
        alert("No se pudo modificar el libro.");
    }
}

async function eliminarLibro() {
    const id = document.getElementById("txtIdLibro").value;

    if (!id) {
        alert("Seleccione un libro.");
        return;
    }

    if (!confirm("¿Eliminar libro seleccionado?")) return;

    const res = await fetch(`${API_LIBROS}/${id}`, {
        method: "DELETE"
    });

    if (res.ok) {
        alert("Libro eliminado correctamente.");
        limpiarLibro();
        await listarLibros();
    } else {
        alert("No se puede eliminar. Puede estar relacionado con préstamos.");
    }
}

async function buscarLibro() {
    const id = prompt("Ingrese ID del libro:");
    if (!id) return;

    const res = await fetch(`${API_LIBROS}/${id}`);

    if (!res.ok) {
        alert("Libro no encontrado.");
        return;
    }

    const l = await res.json();

    seleccionarLibro(
        l.idLibro,
        l.isbn,
        l.titulo,
        l.idAutor,
        l.valorPrestamo,
        l.stock,
        l.estado
    );
}

function limpiarLibro() {
    document.getElementById("txtIdLibro").value = "";
    document.getElementById("txtISBN").value = "";
    document.getElementById("txtTitulo").value = "";
    document.getElementById("cmbAutor").value = "";
    document.getElementById("txtValorPrestamo").value = "";
    document.getElementById("txtStock").value = "";
    document.getElementById("cmbEstado").value = "Activo";
}