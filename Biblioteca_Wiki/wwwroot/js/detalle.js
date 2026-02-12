document.addEventListener("DOMContentLoaded", () => {
  const modal = document.getElementById("modalFormulario");
  const btnAbrir = document.getElementById("abrirFormulario");
  const btnCerrar = document.getElementById("cerrarModal");
  btnAbrir.addEventListener("click", () => modal.style.display = "flex");
  btnCerrar.addEventListener("click", () => modal.style.display = "none");
  window.addEventListener("click", e => { if (e.target === modal) modal.style.display = "none"; });
  document.getElementById("form-prestamo").addEventListener("submit", e => {
    e.preventDefault();
    alert("Gracias por tu solicitud. ¡Te contactaremos pronto!");
    modal.style.display = "none";
    e.target.reset();
  });
});
document.addEventListener("DOMContentLoaded", () => {
  const modal = document.getElementById("modalFormulario");
  const btnAbrir = document.getElementById("abrirFormulario");
  const btnCerrar = document.getElementById("cerrarModal");

  btnAbrir.addEventListener("click", () => modal.style.display = "flex");
  btnCerrar.addEventListener("click", () => modal.style.display = "none");

  window.addEventListener("click", e => {
    if (e.target === modal) modal.style.display = "none";
  });

  document.getElementById("form-prestamo").addEventListener("submit", e => {
    e.preventDefault();
    alert("Gracias por tu solicitud. ¡Te contactaremos pronto!");
    modal.style.display = "none";
    e.target.reset();
  });
});
document.addEventListener("DOMContentLoaded", function () {
  const params = new URLSearchParams(window.location.search);
  const id = params.get("id");

  const libros = {
    "500": {
      titulo: "Antología Poética",
      autor: "Rafael Alberti",
      editorial: "Losada",
      lugar: "México",
      año: "2012",
      materia: "Literatura / Poesía Española",
      isbn: "950-03-0057-5",
      paginas: "323",
      signatura: "861-A46-A553",
      imagen: "Lib500.jpg"
    },
    "501": {
      titulo: "Rimas, Leyendas y Narraciones",
      autor: "Bécquer",
      editorial: "Porrúa",
      lugar: "México",
      año: "2012",
      materia: "Literatura / Poesía Española",
      isbn: "978-970-07-7248-6",
      paginas: "301",
      signatura: "861-B38-R553-2012",
      imagen: "Lib501.jpg"
    },
    "502": {
      titulo: "Romancero Gitano",
      autor: "Federico García Lorca",
      editorial: "Editorial Juventud",
      lugar: "México",
      año: "2012",
      materia: "Literatura / Poesía Española",
      isbn: "978-607-7633-13-6",
      paginas: "86",
      signatura: "861-G35-R634",
      imagen: "Lib503.jpg"
    }
  };

  const libro = libros[id];
  const contenedor = document.getElementById("contenido-libro");

  if (!libro) {
    contenedor.innerHTML = "<h3 class='text-danger'>Libro no encontrado.</h3>";
    return;
  }

  contenedor.innerHTML = `
    <div class="row mb-4">
      <h2 class="col-12 tm-text-primary">${libro.titulo}</h2>
    </div>
    <div class="row tm-mb-90">
      <div class="col-xl-8 col-lg-7 col-md-6 col-sm-12">
        <img src="img/${libro.imagen}" alt="${libro.titulo}" class="img-fluid">
      </div>
      <div class="col-xl-4 col-lg-5 col-md-6 col-sm-12">
        <div class="tm-bg-gray tm-video-details">
          <p><strong>Autor:</strong> ${libro.autor}</p>
          <p><strong>Editorial:</strong> ${libro.editorial}</p>
          <p><strong>Lugar:</strong> ${libro.lugar}</p>
          <p><strong>Año:</strong> ${libro.año}</p>
          <p><strong>Materia:</strong> ${libro.materia}</p>
          <p><strong>ISBN:</strong> ${libro.isbn}</p>
          <p><strong>Signatura:</strong> ${libro.signatura}</p>
          <p><strong>Páginas:</strong> ${libro.paginas}</p>
          <div class="text-center mb-4">
            <button class="btn btn-success btn-lg" id="abrirFormulario">¡Quiero llevarlo a casa!</button>
          </div>
        </div>
      </div>
    </div>
  `;

  // Modal
  const modal = document.getElementById("modalFormulario");
  document.getElementById("abrirFormulario").addEventListener("click", () => {
    modal.style.display = "flex";
  });
  document.getElementById("cerrarModal").addEventListener("click", () => {
    modal.style.display = "none";
  });
  document.getElementById("form-prestamo").addEventListener("submit", e => {
    e.preventDefault();
    alert("Tu solicitud ha sido enviada. ¡Gracias!");
    modal.style.display = "none";
  });
});
