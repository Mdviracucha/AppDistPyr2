function configurarServidor(nombre, color) {

    // Nombre del servidor en la barra superior
    document.getElementById("servidorTexto").innerHTML = nombre;

    // Nombre del servidor en la tabla
    document.getElementById("servidorTabla").innerHTML = nombre;

    // Cambiar color de la barra superior
    document.querySelector(".barra").style.backgroundColor = color;

    // Cambiar color de todos los encabezados de la tabla
    document.querySelectorAll("th").forEach(th => {
        th.style.backgroundColor = color;
    });

    // Cambiar color de todos los botones
    document.querySelectorAll(".botones button").forEach(btn => {
        btn.style.backgroundColor = color;
    });

}