@charset "UTF-8";
/* 1. Botón de la hamburguesa flotante */
.btn-hamburguesa {
  position: fixed !important;
  top: 15px;
  left: 15px;
  z-index: 1001; /* Asegura que siempre esté por encima de todo */
  background: #1e293b;
  color: white;
  border: none;
  font-size: 1.5rem;
  padding: 8px 12px;
  border-radius: 8px;
  cursor: pointer;
}

/* 2. Panel lateral FLOTANTE a la izquierda */
.menu-overlay {
  position: fixed !important; /* El !important evita que algo más lo empuje */
  top: 0;
  left: 0;
  width: 250px;
  height: 100vh;
  background-color: #1e293b;
  color: white;
  box-shadow: 4px 0 15px rgba(0, 0, 0, 0.4);
  padding: 80px 20px 20px 20px; /* Espacio arriba para no tapar con la X */
  transform: translateX(-100%); /* Oculto a la izquierda */
  transition: transform 0.3s ease-in-out;
  z-index: 1000;
}

/* 3. Clase que muestra el menú */
.menu-overlay.abierto {
  transform: translateX(0);
}

/* 4. Ordenar los enlaces en VERTICAL y bonitos */
.menu-overlay nav {
  display: flex;
  flex-direction: column; /* Pone un enlace debajo del otro */
  gap: 15px;
}

.menu-overlay nav a {
  color: #ffffff !important; /* Texto blanco brillante */
  text-decoration: none;
  font-size: 1.1rem;
  padding: 8px 0;
  border-bottom: 1px solid #334155;
  display: block;
}

.menu-overlay nav a:hover {
  color: #38bdf8 !important; /* Cambia a azul claro al pasar el mouse */
}

.caja-reproductor {
  background-color: #1a1a1a;
  border: 2px solid #ff0000;
  padding: 2px;
  margin: 20px auto;
  border-radius: 30px;
  display: inline-block;
  width: auto;
}

.seccion-musical {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 15px;
  margin: 30px auto;
}

.lista-canciones {
  list-style: none;
  padding: 0;
  width: 100%;
  max-width: 400px;
  margin: 15px auto;
}
.lista-canciones .pista {
  background-color: #111;
  color: #fff;
  padding: 12px 20px;
  margin-bottom: 5px;
  border-radius: 8px;
  cursor: pointer !important;
  border-left: 4px solid transparent;
  transition: all 0.2s ease-in-out;
}
.lista-canciones .pista:hover {
  background-color: #222 !important;
  color: #ff0000 !important;
  border-left: 4px solid #ff0000 !important;
}
.lista-canciones .pista.activa {
  background-color: #1a1a1a;
  color: #ff0000;
  border-left: 4px solid #ff0000;
  font-weight: bold;
}

.btn-siguiente {
  background-color: #ff0000;
  color: white;
  border: none;
  padding: 8px 16px;
  border-radius: 20px;
  font-weight: bold;
  cursor: pointer;
  transition: background 0.2s;
}
.btn-siguiente:hover {
  background-color: #b30000;
}

.reproductor-fila {
  display: flex;
  align-items: center;
  gap: 10px;
}

.caja-reproductor {
  background-color: #1a1a1a;
  border: 2px solid #ff0000;
  padding: 1px;
  margin: 20px auto;
  border-radius: 30px;
  display: inline-block;
  width: auto;
}

body {
  font-family: Arial, sans-serif;
  margin: 0;
  padding: 20px;
}

img {
  max-width: 100%;
  height: auto;
  display: block;
}

/* 1. Botón de la hamburguesa flotante */
.btn-hamburguesa {
  position: fixed !important;
  top: 15px;
  left: 15px;
  z-index: 1001; /* Asegura que siempre esté por encima de todo */
  background: #1e293b;
  color: white;
  border: none;
  font-size: 1.5rem;
  padding: 8px 12px;
  border-radius: 8px;
  cursor: pointer;
}

/* 2. Panel lateral FLOTANTE a la izquierda */
.menu-overlay {
  position: fixed !important; /* El !important evita que algo más lo empuje */
  top: 0;
  left: 0;
  width: 250px;
  height: 100vh;
  background-color: #1e293b;
  color: white;
  box-shadow: 4px 0 15px rgba(0, 0, 0, 0.4);
  padding: 80px 20px 20px 20px; /* Espacio arriba para no tapar con la X */
  transform: translateX(-100%); /* Oculto a la izquierda */
  transition: transform 0.3s ease-in-out;
  z-index: 1000;
}

/* 3. Clase que muestra el menú */
.menu-overlay.abierto {
  transform: translateX(0);
}

/* 4. Ordenar los enlaces en VERTICAL y bonitos */
.menu-overlay nav {
  display: flex;
  flex-direction: column; /* Pone un enlace debajo del otro */
  gap: 15px;
}

.menu-overlay nav a {
  color: #ffffff !important; /* Texto blanco brillante */
  text-decoration: none;
  font-size: 1.1rem;
  padding: 8px 0;
  border-bottom: 1px solid #334155;
  display: block;
}

.menu-overlay nav a:hover {
  color: #38bdf8 !important; /* Cambia a azul claro al pasar el mouse */
}

.caja-reproductor {
  background-color: #1a1a1a;
  border: 2px solid #ff0000;
  padding: 2px;
  margin: 20px auto;
  border-radius: 30px;
  display: inline-block;
  width: auto;
}

.seccion-musical {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 15px;
  margin: 30px auto;
}

.lista-canciones {
  list-style: none;
  padding: 0;
  width: 100%;
  max-width: 400px;
  margin: 15px auto;
}
.lista-canciones .pista {
  background-color: #111;
  color: #fff;
  padding: 12px 20px;
  margin-bottom: 5px;
  border-radius: 8px;
  cursor: pointer !important;
  border-left: 4px solid transparent;
  transition: all 0.2s ease-in-out;
}
.lista-canciones .pista:hover {
  background-color: #222 !important;
  color: #ff0000 !important;
  border-left: 4px solid #ff0000 !important;
}
.lista-canciones .pista.activa {
  background-color: #1a1a1a;
  color: #ff0000;
  border-left: 4px solid #ff0000;
  font-weight: bold;
}

.btn-siguiente {
  background-color: #ff0000;
  color: white;
  border: none;
  padding: 8px 16px;
  border-radius: 20px;
  font-weight: bold;
  cursor: pointer;
  transition: background 0.2s;
}
.btn-siguiente:hover {
  background-color: #b30000;
}

.reproductor-fila {
  display: flex;
  align-items: center;
  gap: 10px;
}

.contenedor {
  display: flex;
  flex-direction: column; /* Todo en una columna vertical */
  gap: 20px;
}

.tarjeta {
  background-color: #f4f4f4;
  padding: 20px;
  border-radius: 8px;
}

img {
  max-width: 100%;
  height: auto;
  display: block;
}

@media (min-width: 768px) {
  .contenedor {
    flex-direction: row; /* Los elementos ahora se ponen uno al lado del otro */
  }
  .tarjeta {
    flex: 1; /* Se reparten el espacio equitativamente */
  }
}
/* From Uiverse.io by dovatgabriel */
.card {
  position: relative;
  width: 11.875em;
  height: 16.5em;
  box-shadow: 0px 1px 13px rgba(0, 0, 0, 0.1);
  cursor: pointer;
  transition: all 120ms;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #fff;
  padding: 0.5em;
  padding-bottom: 3.4em;
}

.card::after {
  content: "Add to Cart";
  padding-top: 1.25em;
  padding-left: 1.25em;
  position: absolute;
  left: 0;
  bottom: -60px;
  background: #00AC7C;
  color: #fff;
  height: 2.5em;
  width: 90%;
  transition: all 80ms;
  font-weight: 600;
  text-transform: uppercase;
  opacity: 0;
}

.card .title {
  font-family: Arial, Helvetica, sans-serif;
  font-size: 0.9em;
  position: absolute;
  left: 0.625em;
  bottom: 1.875em;
  font-weight: 400;
  color: #000;
}

.card .price {
  font-family: Impact, Haettenschweiler, "Arial Narrow Bold", sans-serif;
  font-size: 0.9em;
  position: absolute;
  left: 0.625em;
  bottom: 0.625em;
  color: #000;
}

.card:hover::after {
  bottom: 0;
  opacity: 1;
}

.card:active {
  transform: scale(0.98);
}

.card:active::after {
  content: "Added !";
  height: 3.125em;
}

.text {
  max-width: 55px;
}

.image {
  background: rgb(241, 241, 241);
  width: 100%;
  height: 100%;
  display: grid;
  place-items: center;
}

.contenedor-productos {
  display: flex;
  gap: 20px;
  justify-content: center;
  flex-wrap: wrap;
}

.contenedor-productos img {
  width: 200px;
  height: 250px;
  object-fit: cover;
  border-radius: 10px;
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2);
}

.tarjeta-producto {
  background: #ffffff;
  padding: 15px;
  border-radius: 10px;
  box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
  text-align: center;
  width: 220px;
}

/* Asegura que el título y precio queden ABAJO de la foto */
.tarjeta-producto, .card {
  display: flex !important;
  flex-direction: column !important; /* <--- Esto manda el texto abajo */
  align-items: center !important;
  justify-content: center;
  text-align: center;
}

.tarjeta-producto img, .card img {
  max-width: 100%;
  height: auto;
  display: block;
}

.footer-principal {
  width: 100%;
  clear: both;
  margin-top: 50px;
  padding: 20px;
  text-align: right;
  font-size: 0.9rem;
  color: #666;
}

.contenedor-contacto {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 75vh;
  padding: 20px;
}
.contenedor-contacto .tarjeta-contacto {
  background-color: #1a1a1a;
  border: 1px solid #333;
  border-radius: 16px;
  padding: 40px;
  width: 100%;
  max-width: 600px;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.5);
  text-align: center;
}
.contenedor-contacto .tarjeta-contacto h1 {
  color: #ff0000;
  font-size: 2.2rem;
  margin-bottom: 15px;
  text-transform: uppercase;
  letter-spacing: 1px;
  border-bottom: 2px solid #ff0000;
  display: inline-block;
  padding-bottom: 8px;
}
.contenedor-contacto .tarjeta-contacto p {
  color: #ccc;
  font-size: 1rem;
  margin-bottom: 25px;
}
.contenedor-contacto .formulario-contacto {
  display: flex;
  flex-direction: column;
  gap: 18px;
  text-align: left;
}
.contenedor-contacto .formulario-contacto .campo {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
.contenedor-contacto .formulario-contacto .campo label {
  color: #fff;
  font-weight: bold;
  font-size: 0.9rem;
}
.contenedor-contacto .formulario-contacto .campo input, .contenedor-contacto .formulario-contacto .campo textarea {
  background-color: #2a2a2a;
  border: 1px solid #444;
  border-radius: 8px;
  padding: 12px;
  color: #fff;
  font-size: 1rem;
  outline: none;
  transition: border-color 0.2s ease;
}
.contenedor-contacto .formulario-contacto .campo input:focus, .contenedor-contacto .formulario-contacto .campo textarea:focus {
  border-color: #ff0000;
}
.contenedor-contacto .formulario-contacto .campo textarea {
  resize: vertical;
}
.contenedor-contacto .formulario-contacto .btn-enviar {
  background-color: #ff0000;
  color: #fff;
  border: none;
  padding: 14px;
  border-radius: 8px;
  font-weight: bold;
  font-size: 1rem;
  cursor: pointer;
  margin-top: 10px;
  transition: background-color 0.2s ease, transform 0.1s ease;
}
.contenedor-contacto .formulario-contacto .btn-enviar:hover {
  background-color: #b30000;
}
.contenedor-contacto .formulario-contacto .btn-enviar:active {
  transform: scale(0.98);
}

body {
  background-color: #000000;
  color: #ffffff;
  font-family: Arial, sans-serif;
  margin: 0;
  padding: 0;
}

/*# sourceMappingURL=main.cs.map */
