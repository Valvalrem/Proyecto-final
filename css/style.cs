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

/*# sourceMappingURL=style.cs.map */
