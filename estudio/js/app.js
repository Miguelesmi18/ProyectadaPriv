// =====================================================================
//  PROYECTADA · Web de estudio
//  Toda la lógica de la web: rutas, progreso y las pantallas.
//  Usa los datos de js/datos/ y el resaltado de js/resaltado.js.
//  Mismo estilo que el resto del proyecto: bucles for / while y sin
//  salir de un bucle con break, continue ni return.
// =====================================================================
(function () {
  'use strict';

  // ---------------------------------------------------------------
  //  Utilidades
  // ---------------------------------------------------------------

  var principal = document.getElementById('principal');
  var FECHA_ENTREGA = new Date(2026, 11, 20); // 20/12/2026

  function $(sel, raiz) { return (raiz || document).querySelector(sel); }
  function $$(sel, raiz) { return (raiz || document).querySelectorAll(sel); }

  function esc(t) {
    return String(t == null ? '' : t).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
  }

  function sinEtiquetas(html) {
    var div = document.createElement('div');
    div.innerHTML = html || '';
    return div.textContent || '';
  }

  // Minúsculas y sin acentos, para buscar
  function normal(t) {
    return sinEtiquetas(t).toLowerCase().normalize('NFD').replace(/[̀-ͯ]/g, '');
  }

  function barajar(lista) {
    var copia = lista.slice();
    for (var i = copia.length - 1; i > 0; i--) {
      var j = Math.floor(Math.random() * (i + 1));
      var t = copia[i]; copia[i] = copia[j]; copia[j] = t;
    }
    return copia;
  }

  function nombreCorto(ruta) {
    var partes = String(ruta).split('/');
    return partes[partes.length - 1];
  }

  function enc(t) { return encodeURIComponent(t); }

  function aviso(texto, tipo) {
    var caja = document.getElementById('avisos');
    var div = document.createElement('div');
    div.className = 'aviso' + (tipo ? ' ' + tipo : '');
    div.textContent = texto;
    caja.appendChild(div);
    setTimeout(function () { div.remove(); }, 3200);
  }

  function leerLocal(clave, porDefecto) {
    try {
      var t = localStorage.getItem(clave);
      return t ? JSON.parse(t) : porDefecto;
    } catch (e) { return porDefecto; }
  }

  function guardarLocal(clave, valor) {
    try { localStorage.setItem(clave, JSON.stringify(valor)); } catch (e) { }
  }

  function fechaHoy() {
    var d = new Date();
    return d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0');
  }

  function fechaHora(iso) {
    var d = new Date(iso);
    if (isNaN(d)) return '';
    return String(d.getDate()).padStart(2, '0') + '/' + String(d.getMonth() + 1).padStart(2, '0') + ' ' +
      String(d.getHours()).padStart(2, '0') + ':' + String(d.getMinutes()).padStart(2, '0');
  }

  function mmss(seg) {
    var s = Math.max(0, Math.round(seg));
    return Math.floor(s / 60) + ':' + String(s % 60).padStart(2, '0');
  }

  // Markdown de una línea (las tablas de docs/): `código` y **negrita**
  function mdLinea(t) {
    return esc(t).replace(/`([^`]+)`/g, '<code>$1</code>').replace(/\*\*([^*]+)\*\*/g, '<b>$1</b>');
  }

  // ---------------------------------------------------------------
  //  Datos
  // ---------------------------------------------------------------

  var AREAS = window.AREAS || [];
  var AREA = {};
  for (var ia = 0; ia < AREAS.length; ia++) AREA[AREAS[ia].id] = AREAS[ia];

  // Todas las preguntas tipo test (las normales y las de código) con su tipo
  var TEST = [];
  var PREG = {}; // id → pregunta (test, código o abierta)
  (function () {
    var normales = window.PREGUNTAS || [];
    var codigo = window.PREGUNTAS_CODIGO || [];
    var abiertas = window.ABIERTAS || [];
    for (var i = 0; i < normales.length; i++) { normales[i].tipo = 'test'; TEST.push(normales[i]); PREG[normales[i].id] = normales[i]; }
    for (var j = 0; j < codigo.length; j++) { codigo[j].tipo = 'codigo'; TEST.push(codigo[j]); PREG[codigo[j].id] = codigo[j]; }
    for (var k = 0; k < abiertas.length; k++) { abiertas[k].tipo = 'abierta'; PREG[abiertas[k].id] = abiertas[k]; }
  })();
  var ABIERTAS = window.ABIERTAS || [];
  var GLOSARIO = window.GLOSARIO || [];

  function correctaDe(q) { return q.c != null ? q.c : 0; }

  function chipArea(id) {
    var a = AREA[id];
    if (!a) return '';
    return '<span class="chip" style="color:' + a.color + '"><span class="punto"></span>' + esc(a.nombre) + '</span>';
  }

  function chipNivel(n) {
    var textos = { 1: 'Básica', 2: 'Media', 3: 'Difícil' };
    return '<span class="chip">' + (textos[n] || 'Nivel ' + n) + '</span>';
  }

  function enlaceRef(r) {
    if (!r || !r.a) return '';
    var href = '#/codigo?f=' + enc(r.a) + (r.b ? '&b=' + enc(r.b) : '');
    return '<a class="ref" href="' + href + '" title="' + esc(r.a) + '">' + esc(nombreCorto(r.a)) + (r.b ? ' · ' + esc(r.b.length > 40 ? r.b.slice(0, 40) + '…' : r.b) : '') + '</a>';
  }

  function enlacesRefs(q) {
    var html = '';
    var lista = q.r || [];
    for (var i = 0; i < lista.length; i++) html += enlaceRef(lista[i]);
    if (q.frag) html += enlaceRef({ a: q.frag.a, b: q.frag.desde });
    return html ? '<div class="refs">' + html + '</div>' : '';
  }

  // Archivos que cita una pregunta (para «preguntas sobre este archivo» y «Cambios»)
  function archivosDe(q) {
    var lista = [];
    var refs = q.r || [];
    for (var i = 0; i < refs.length; i++) lista.push(refs[i].a);
    if (q.frag) lista.push(q.frag.a);
    return lista;
  }

  function preguntasDeArchivo(ruta) {
    var res = [];
    for (var id in PREG) {
      if (archivosDe(PREG[id]).indexOf(ruta) >= 0) res.push(PREG[id]);
    }
    return res;
  }

  // ---------------------------------------------------------------
  //  Progreso (localStorage «proyectada.progreso»)
  // ---------------------------------------------------------------

  var CLAVE_PROGRESO = 'proyectada.progreso';

  function progresoVacio() { return { p: {}, a: {}, f: {}, hist: [], racha: 0, mejorRacha: 0, xp: 0, dias: [] }; }

  function cargarProgreso() {
    var g = leerLocal(CLAVE_PROGRESO, null);
    var base = progresoVacio();
    if (g && typeof g === 'object') {
      base.p = g.p || {}; base.a = g.a || {}; base.f = g.f || {};
      base.hist = g.hist || []; base.racha = g.racha || 0; base.mejorRacha = g.mejorRacha || 0;
      base.xp = g.xp || 0; base.dias = g.dias || [];
    }
    return base;
  }

  var progreso = cargarProgreso();

  function guardarProgreso() { guardarLocal(CLAVE_PROGRESO, progreso); pintarRacha(); pintarCapsula(); }

  // ---------- Experiencia (XP), niveles y racha de días ----------

  var RANGOS = ['Becario', 'Junior', 'Técnico', 'Analista', 'Desarrollador', 'Arquitecto', 'Jefe de proyecto', 'Listo para el tribunal', 'Leyenda de DAM'];

  // Para pasar del nivel n al n+1 hacen falta 100·n XP (100, 200, 300…)
  function nivelDe(xp) {
    var nivel = 1, desde = 0, hasta = 100;
    while (xp >= hasta) {
      nivel++;
      desde = hasta;
      hasta = desde + 100 * nivel;
    }
    var i = Math.min(nivel - 1, RANGOS.length - 1);
    return {
      nivel: nivel, rango: RANGOS[i], siguiente: nivel < RANGOS.length ? RANGOS[Math.min(nivel, RANGOS.length - 1)] : '',
      desde: desde, hasta: hasta, pct: Math.round((xp - desde) * 100 / (hasta - desde))
    };
  }

  function marcarDia() {
    var hoy = fechaHoy();
    if (progreso.dias.indexOf(hoy) < 0) {
      progreso.dias.push(hoy);
      if (progreso.dias.length > 400) progreso.dias = progreso.dias.slice(progreso.dias.length - 400);
    }
  }

  function textoFecha(d) {
    return d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0');
  }

  // Días seguidos estudiando, contando hasta hoy (o hasta ayer si hoy aún no)
  function rachaDias() {
    var d = new Date();
    if (progreso.dias.indexOf(textoFecha(d)) < 0) d.setDate(d.getDate() - 1);
    var n = 0;
    var sigue = true;
    while (sigue) {
      if (progreso.dias.indexOf(textoFecha(d)) >= 0) { n++; d.setDate(d.getDate() - 1); }
      else sigue = false;
    }
    return n;
  }

  function hoyEstudiado() { return progreso.dias.indexOf(fechaHoy()) >= 0; }

  function ganarXP(cantidad, elemento) {
    if (!cantidad) return;
    var antes = nivelDe(progreso.xp).nivel;
    progreso.xp += cantidad;
    marcarDia();
    guardarProgreso();
    if (elemento) Efectos.flotar('+' + cantidad + ' XP', elemento);
    var ahora = nivelDe(progreso.xp);
    if (ahora.nivel > antes) setTimeout(function () { Efectos.subirNivel(ahora.nivel, ahora.rango, ahora.siguiente); }, 500);
  }

  function pintarCapsula() {
    var el = document.getElementById('capsula');
    if (!el) return;
    var n = nivelDe(progreso.xp);
    var dias = rachaDias();
    el.innerHTML = '<span class="capsula-fila"><span class="capsula-nivel">' + n.nivel + '</span>' +
      '<span class="capsula-texto"><b>' + esc(n.rango) + '</b><small>' + progreso.xp.toLocaleString('es-ES') + ' XP · faltan ' + (n.hasta - progreso.xp) + '</small></span>' +
      '<span class="capsula-llama' + (hoyEstudiado() ? ' encendida' : '') + '" title="' + dias + ' días seguidos">' + Efectos.icono('llama') + '<b>' + dias + '</b></span></span>' +
      '<span class="barra-xp"><span style="width:' + n.pct + '%"></span></span>';
  }

  function registrarTest(id, acierto) {
    var e = progreso.p[id] || { ok: 0, ko: 0, ult: '', marca: false };
    if (acierto) { e.ok++; progreso.racha++; } else { e.ko++; progreso.racha = 0; }
    e.ult = acierto ? 'ok' : 'ko';
    progreso.p[id] = e;
    if (progreso.racha > progreso.mejorRacha) progreso.mejorRacha = progreso.racha;
    guardarProgreso();
  }

  function alternarMarca(id) {
    var e = progreso.p[id] || { ok: 0, ko: 0, ult: '', marca: false };
    e.marca = !e.marca;
    progreso.p[id] = e;
    guardarProgreso();
    return e.marca;
  }

  function registrarAbierta(id, nota) {
    var e = progreso.a[id] || { nota: 0, veces: 0 };
    e.nota = nota; e.veces++;
    progreso.a[id] = e;
    guardarProgreso();
  }

  function registrarFicha(id, estado) { progreso.f[id] = estado; guardarProgreso(); }

  function anotarHistorial(modo, ok, total) {
    progreso.hist.push({ f: new Date().toISOString(), modo: modo, ok: ok, total: total });
    if (progreso.hist.length > 200) progreso.hist = progreso.hist.slice(progreso.hist.length - 200);
    guardarProgreso();
  }

  function estaFallada(id) { return progreso.p[id] && progreso.p[id].ult === 'ko'; }
  function estaMarcada(id) { return progreso.p[id] && progreso.p[id].marca; }

  function pintarRacha() {
    var el = document.getElementById('racha');
    el.innerHTML = progreso.racha > 1 ? Efectos.icono('rayo') + '<b>' + progreso.racha + '</b> seguidas' : '';
    el.classList.toggle('en-combo', progreso.racha >= 3);
  }

  // Cuánto se domina un ámbito: preguntas con el último intento bien
  function dominioArea(idArea) {
    var total = 0, bien = 0, hechas = 0;
    for (var i = 0; i < TEST.length; i++) {
      if (!idArea || TEST[i].area === idArea) {
        total++;
        var e = progreso.p[TEST[i].id];
        if (e && e.ult) hechas++;
        if (e && e.ult === 'ok') bien++;
      }
    }
    return { total: total, bien: bien, hechas: hechas, pct: total ? Math.round(bien * 100 / total) : 0 };
  }

  // ---------------------------------------------------------------
  //  Servidor local (servidor.ps1)
  // ---------------------------------------------------------------

  var SIN_SERVIDOR = location.protocol === 'file:';
  var cacheArchivos = {};
  var listaArchivos = null;

  function pedirTexto(url) {
    return fetch(url, { cache: 'no-store' }).then(function (r) {
      if (!r.ok) throw new Error('HTTP ' + r.status);
      return r.text();
    });
  }

  function pedirJson(url) {
    return fetch(url, { cache: 'no-store' }).then(function (r) {
      if (!r.ok) throw new Error('HTTP ' + r.status);
      return r.json();
    });
  }

  function leerArchivo(ruta) {
    if (cacheArchivos[ruta]) return Promise.resolve(cacheArchivos[ruta]);
    return pedirTexto('/api/archivo?ruta=' + enc(ruta)).then(function (t) {
      var limpio = t.replace(/\r\n/g, '\n').replace(/^﻿/, '');
      cacheArchivos[ruta] = limpio;
      return limpio;
    });
  }

  function listarArchivos() {
    if (listaArchivos) return Promise.resolve(listaArchivos);
    return pedirJson('/api/archivos').then(function (l) {
      listaArchivos = Array.isArray(l) ? l : [l];
      return listaArchivos;
    });
  }

  function comprobarServidor() {
    var el = document.getElementById('estadoServidor');
    if (SIN_SERVIDOR) {
      el.textContent = '● sin servidor (abre iniciar.bat)';
      el.className = 'estado-servidor mal';
      return;
    }
    pedirJson('/api/estado').then(function (d) {
      el.textContent = '● servidor local · ' + d.repositorio;
      el.className = 'estado-servidor ok';
    }).catch(function () {
      el.textContent = '● servidor parado';
      el.className = 'estado-servidor mal';
    });
  }

  function notaSinServidor() {
    if (!SIN_SERVIDOR) return '';
    return '<div class="nota aviso" style="margin-bottom:16px"><b>Abierta sin servidor.</b> Los tests y las tarjetas funcionan, pero el código, los endpoints y el modelo se leen del repositorio: arranca la web con <code>estudio/iniciar.bat</code>.</div>';
  }

  // Busca la línea (índice desde 0) que contiene un texto
  function buscarLinea(lineas, texto, desde) {
    var i = desde || 0;
    var encontrada = -1;
    while (i < lineas.length && encontrada < 0) {
      if (lineas[i].indexOf(texto) >= 0) encontrada = i;
      i++;
    }
    return encontrada;
  }

  // Saca un fragmento de un archivo según frag { a, desde, hasta?, lineas? }
  function extraerFragmento(texto, frag) {
    var lineas = texto.split('\n');
    var ini = buscarLinea(lineas, frag.desde, 0);
    if (ini < 0) return null;
    var fin = ini;
    if (frag.hasta) {
      fin = buscarLinea(lineas, frag.hasta, ini);
      if (fin < 0) fin = Math.min(lineas.length - 1, ini + 20);
    } else if (frag.lineas) {
      fin = Math.min(lineas.length - 1, ini + frag.lineas - 1);
    } else {
      // Bloque { … } completo que empieza en «desde»
      var saldo = 0, empezado = false, j = ini, limite = Math.min(lineas.length, ini + 150);
      var terminado = false;
      while (j < limite && !terminado) {
        var l = lineas[j].replace(/"(?:[^"\\]|\\.)*"/g, '""').replace(/\/\/.*$/, '');
        for (var k = 0; k < l.length; k++) {
          if (l[k] === '{') { saldo++; empezado = true; }
          if (l[k] === '}') saldo--;
        }
        fin = j;
        if (empezado && saldo <= 0) terminado = true;
        j++;
      }
    }
    return { primera: ini + 1, texto: lineas.slice(ini, fin + 1).join('\n'), total: lineas.length };
  }

  function pintarFragmento(contenedor, frag) {
    contenedor.innerHTML = '<div class="nota pequeno">Cargando el código de ' + esc(nombreCorto(frag.a)) + '…</div>';
    if (SIN_SERVIDOR) {
      contenedor.innerHTML = '<div class="nota aviso pequeno">El fragmento se lee del repositorio y hace falta el servidor (iniciar.bat). Archivo: <code>' + esc(frag.a) + '</code></div>';
      return;
    }
    leerArchivo(frag.a).then(function (texto) {
      var f = extraerFragmento(texto, frag);
      if (!f) {
        contenedor.innerHTML = '<div class="nota mal pequeno">No se encuentra «' + esc(frag.desde) + '» en <code>' + esc(frag.a) + '</code>. El código ha cambiado: revisa la pregunta.</div>';
      } else {
        contenedor.innerHTML = '<div class="bloque-codigo corto">' + Resaltado.resaltar(f.texto, { ruta: frag.a, primeraLinea: f.primera }) + '</div>' +
          '<p class="pequeno suave" style="margin-top:6px"><a href="#/codigo?f=' + enc(frag.a) + '&l=' + f.primera + '">' + esc(frag.a) + ' · línea ' + f.primera + '</a></p>';
      }
    }).catch(function () {
      contenedor.innerHTML = '<div class="nota mal pequeno">No se ha podido leer <code>' + esc(frag.a) + '</code>.</div>';
    });
  }

  // ---------------------------------------------------------------
  //  Rutas
  // ---------------------------------------------------------------

  var vista = { temporizadores: [], tecla: null };

  function intervalo(fn, ms) {
    var id = setInterval(fn, ms);
    vista.temporizadores.push(id);
    return id;
  }

  function limpiarVista() {
    for (var i = 0; i < vista.temporizadores.length; i++) clearInterval(vista.temporizadores[i]);
    vista.temporizadores = [];
    vista.tecla = null;
    vista.alSalir = null;
    if (window.speechSynthesis) window.speechSynthesis.cancel();
  }

  function leerRuta() {
    var h = location.hash || '#/inicio';
    var cuerpo = h.slice(2);
    var pos = cuerpo.indexOf('?');
    var nombre = pos >= 0 ? cuerpo.slice(0, pos) : cuerpo;
    var params = {};
    if (pos >= 0) {
      var partes = cuerpo.slice(pos + 1).split('&');
      for (var i = 0; i < partes.length; i++) {
        var kv = partes[i].split('=');
        if (kv[0]) params[decodeURIComponent(kv[0])] = decodeURIComponent((kv.slice(1).join('=') || '').replace(/\+/g, ' '));
      }
    }
    return { nombre: nombre || 'inicio', params: params };
  }

  var RUTAS = {};

  function navegar() {
    // Los anclas internas (#principal, #L12) no son rutas
    if (location.hash && location.hash.indexOf('#/') !== 0) return;
    var ruta = leerRuta();
    var fn = RUTAS[ruta.nombre] || RUTAS.inicio;
    var pintar = function () {
      limpiarVista();
      principal.innerHTML = '';
      fn(ruta.params);
      marcarMenu(RUTAS[ruta.nombre] ? ruta.nombre : 'inicio');
      cerrarMenuMovil();
      window.scrollTo(0, 0);
    };
    if (document.startViewTransition && !document.hidden && !window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
      var transicion = document.startViewTransition(pintar);
      // Si el navegador cancela la animación (pestaña oculta…), la pantalla ya se ha pintado igual
      transicion.ready.catch(function () { });
      transicion.finished.catch(function () { });
    } else {
      pintar();
    }
  }

  function marcarMenu(nombre) {
    var enlaces = $$('#menu a');
    for (var i = 0; i < enlaces.length; i++) {
      var activo = enlaces[i].getAttribute('data-ruta') === nombre;
      enlaces[i].classList.toggle('activo', activo);
      if (activo) enlaces[i].setAttribute('aria-current', 'page'); else enlaces[i].removeAttribute('aria-current');
    }
    var abajo = $$('#navInferior a');
    for (var j = 0; j < abajo.length; j++) abajo[j].classList.toggle('activo', abajo[j].getAttribute('data-ruta') === nombre);
    var activoEl = $('#menu a.activo');
    var titulo = activoEl ? activoEl.lastChild.textContent.trim() : '';
    document.title = (titulo && nombre !== 'inicio' ? titulo + ' · ' : '') + 'Proyectada · Estudio';
  }

  function cabecera(etiqueta, titulo, texto, acciones) {
    return '<header class="cabecera-vista"><div><span class="etiqueta-superior">' + esc(etiqueta) + '</span><h1>' + titulo + '</h1>' +
      (texto ? '<p>' + texto + '</p>' : '') + '</div>' + (acciones ? '<div class="acciones">' + acciones + '</div>' : '') + '</header>';
  }

  // Chips de ámbitos que se pueden pulsar (devuelve el HTML)
  function chipsAreas(elegidas) {
    var html = '<div class="chips" data-grupo="areas">';
    for (var i = 0; i < AREAS.length; i++) {
      var a = AREAS[i];
      html += '<button type="button" class="chip elegible" data-valor="' + a.id + '" aria-pressed="' + (elegidas.indexOf(a.id) >= 0) + '">' +
        '<span class="punto" style="background:' + a.color + ';width:8px;height:8px;border-radius:50%"></span>' + esc(a.nombre) + '</button>';
    }
    return html + '</div>';
  }

  function chipsSimples(grupo, opciones, elegidas) {
    var html = '<div class="chips" data-grupo="' + grupo + '">';
    for (var i = 0; i < opciones.length; i++) {
      html += '<button type="button" class="chip elegible" data-valor="' + esc(opciones[i].v) + '" aria-pressed="' + (elegidas.indexOf(String(opciones[i].v)) >= 0) + '">' + esc(opciones[i].t) + '</button>';
    }
    return html + '</div>';
  }

  // Activa los chips: multiple = varios a la vez; si no, solo uno
  function activarChips(raiz, grupo, multiple) {
    var caja = $('[data-grupo="' + grupo + '"]', raiz);
    if (!caja) return;
    caja.addEventListener('click', function (ev) {
      var b = ev.target.closest('.chip.elegible');
      if (!b) return;
      if (multiple) {
        b.setAttribute('aria-pressed', b.getAttribute('aria-pressed') === 'true' ? 'false' : 'true');
      } else {
        var todos = $$('.chip.elegible', caja);
        for (var i = 0; i < todos.length; i++) todos[i].setAttribute('aria-pressed', todos[i] === b ? 'true' : 'false');
      }
    });
  }

  function valoresChips(raiz, grupo) {
    var res = [];
    var todos = $$('[data-grupo="' + grupo + '"] .chip.elegible', raiz);
    for (var i = 0; i < todos.length; i++) {
      if (todos[i].getAttribute('aria-pressed') === 'true') res.push(todos[i].getAttribute('data-valor'));
    }
    return res;
  }

  // ---------------------------------------------------------------
  //  Inicio
  // ---------------------------------------------------------------

  // Anillos concéntricos (estilo actividad): [{ v: 0-100, color }]
  function anillosSvg(lista) {
    var html = '<svg class="anillos" viewBox="0 0 200 200" role="img" aria-label="Progreso por modo">';
    for (var i = 0; i < lista.length; i++) {
      var r = 86 - i * 22;
      html += '<circle class="anillo-fondo" cx="100" cy="100" r="' + r + '" style="stroke:' + lista[i].color + '"/>' +
        '<circle class="anillo-valor" cx="100" cy="100" r="' + r + '" pathLength="100" data-valor="' + lista[i].v + '" style="stroke:' + lista[i].color + ';--retraso:' + (i * 120) + 'ms"/>';
    }
    return html + '</svg>';
  }

  // Radar de dominio por ámbito
  function radarSvg(datos) {
    var n = datos.length, cx = 160, cy = 150, R = 105;
    function punto(i, f) {
      var ang = -Math.PI / 2 + i * 2 * Math.PI / n;
      return [cx + Math.cos(ang) * R * f, cy + Math.sin(ang) * R * f];
    }
    var html = '<svg class="radar" viewBox="0 0 320 300" role="img" aria-label="Dominio por ámbito">';
    for (var nivel = 1; nivel <= 4; nivel++) {
      var pts = [];
      for (var i = 0; i < n; i++) pts.push(punto(i, nivel / 4).join(','));
      html += '<polygon class="radar-red" points="' + pts.join(' ') + '"/>';
    }
    var valor = [];
    for (var j = 0; j < n; j++) {
      var p = punto(j, 1);
      html += '<line class="radar-eje" x1="' + cx + '" y1="' + cy + '" x2="' + p[0] + '" y2="' + p[1] + '"/>';
      valor.push(punto(j, Math.max(0.04, datos[j].pct / 100)).join(','));
    }
    html += '<polygon class="radar-valor" points="' + valor.join(' ') + '"/>';
    for (var k = 0; k < n; k++) {
      var q = punto(k, Math.max(0.04, datos[k].pct / 100));
      var e = punto(k, 1.2);
      var ancla = Math.abs(e[0] - cx) < 10 ? 'middle' : (e[0] > cx ? 'start' : 'end');
      html += '<circle class="radar-punto" cx="' + q[0] + '" cy="' + q[1] + '" r="4" style="fill:' + datos[k].color + '"/>' +
        '<text x="' + e[0] + '" y="' + (e[1] + 4) + '" text-anchor="' + ancla + '">' + esc(datos[k].corto) + '</text>';
    }
    return html + '</svg>';
  }

  // Lanza las animaciones de los anillos y los contadores de una pantalla recién pintada
  function animarPantalla() {
    var anillos = $$('.anillo-valor', principal);
    requestAnimationFrame(function () {
      requestAnimationFrame(function () {
        for (var i = 0; i < anillos.length; i++) anillos[i].style.strokeDashoffset = 100 - Number(anillos[i].getAttribute('data-valor'));
      });
    });
    var numeros = $$('[data-contar]', principal);
    for (var j = 0; j < numeros.length; j++) Efectos.contar(numeros[j], numeros[j].getAttribute('data-contar'), 1000, numeros[j].getAttribute('data-sufijo') || '');
  }

  function totalFichas() { return GLOSARIO.length + ABIERTAS.length + TEST.length; }
  function fichasSabidas() {
    var s = 0;
    for (var f in progreso.f) if (progreso.f[f] === 'sabida') s++;
    return s;
  }
  function abiertasBien() {
    var s = 0;
    for (var a in progreso.a) if (progreso.a[a].nota === 2) s++;
    return s;
  }

  var CORTOS = { general: 'Proyecto', bd: 'BD', api: 'API', seguridad: 'Seguridad', escritorio: 'Escritorio', movil: 'Móvil', clase: 'Clase', equipo: 'Git', diseno: 'Diseño' };

  RUTAS.inicio = function () {
    var dias = Math.ceil((FECHA_ENTREGA - new Date(new Date().toDateString())) / 86400000);
    var general = dominioArea(null);
    var fallos = [];
    for (var i = 0; i < TEST.length; i++) if (estaFallada(TEST[i].id)) fallos.push(TEST[i]);
    var n = nivelDe(progreso.xp);
    var racha = rachaDias();

    var bien = 0, mal = 0;
    for (var id in progreso.p) { bien += progreso.p[id].ok || 0; mal += progreso.p[id].ko || 0; }
    var acierto = bien + mal ? Math.round(bien * 100 / (bien + mal)) : 0;

    // Misión de hoy: primero los fallos; si no, el ámbito más flojo
    var datosAreas = [];
    var peor = null;
    for (var k = 0; k < AREAS.length; k++) {
      var d = dominioArea(AREAS[k].id);
      datosAreas.push({ area: AREAS[k], pct: d.pct, d: d, color: AREAS[k].color, corto: CORTOS[AREAS[k].id] || AREAS[k].nombre.split(' ')[0] });
      if (d.total > 0 && (peor === null || d.pct < peor.pct || (d.pct === peor.pct && d.hechas < peor.d.hechas))) peor = datosAreas[datosAreas.length - 1];
    }
    var mision;
    if (fallos.length) {
      mision = { titulo: 'Recupera tus ' + fallos.length + ' fallada' + (fallos.length > 1 ? 's' : ''), texto: 'Lo que se falla una vez se vuelve a preguntar. Repásalas antes de seguir.', href: '#/test?fallos=1', boton: 'Repasar fallos', color: 'var(--mal)' };
    } else if (peor && peor.pct < 100) {
      mision = { titulo: peor.area.nombre, texto: 'Tu ámbito más flojo: ' + peor.d.bien + ' de ' + peor.d.total + ' preguntas dominadas. Haz 15 y súbelo de golpe.', href: '#/test?area=' + peor.area.id, boton: 'Empezar misión', color: peor.color };
    } else {
      mision = { titulo: 'Simulacro de mesa', texto: 'Dominas todos los tests. Ahora toca contestar en voz alta con reloj.', href: '#/mesa', boton: 'Ir a la mesa', color: 'var(--en-revision)' };
    }
    var pendientes = general.total - general.bien;
    var ritmo = dias > 0 ? Math.ceil(pendientes / dias) : pendientes;

    var pctMesa = ABIERTAS.length ? Math.round(abiertasBien() * 100 / ABIERTAS.length) : 0;
    var pctFichas = Math.round(fichasSabidas() * 100 / totalFichas());
    // Preparación global: el test pesa más (60 %), luego la mesa (25 %) y las tarjetas (15 %)
    var preparacion = Math.round(general.pct * 0.6 + pctMesa * 0.25 + pctFichas * 0.15);
    function indicador(nombre, valor, color) {
      return '<li style="--c:' + color + '"><span>' + nombre + '</span><span class="barra-progreso fina"><span style="width:' + valor + '%;background:' + color + '"></span></span><b>' + valor + '%</b></li>';
    }

    var archivosExplicados = Object.keys(window.ARCHIVOS || {}).length;
    var modos = [
      { r: 'test', i: 'test', t: 'Test', d: TEST.length + ' preguntas con explicación y enlace al código.', pct: general.pct, m: general.bien + ' / ' + general.total + ' dominadas', c: 'var(--primario)' },
      { r: 'mesa', i: 'mesa', t: 'Simulacro de mesa', d: 'Pregunta abierta, reloj y respuesta modelo.', pct: pctMesa, m: abiertasBien() + ' / ' + ABIERTAS.length + ' bien', c: 'var(--en-revision)' },
      { r: 'tarjetas', i: 'tarjetas', t: 'Tarjetas', d: 'Glosario, abiertas y test para repasar girando.', pct: pctFichas, m: fichasSabidas() + ' / ' + totalFichas() + ' sabidas', c: 'var(--hecho)' },
      { r: 'codigo', i: 'codigo', t: 'Código', d: 'El repositorio con explicaciones y buscador.', pct: -1, m: archivosExplicados + ' archivos explicados', c: 'var(--ambar)' },
      { r: 'guion', i: 'guion', t: 'Guion', d: 'Presentación pública y técnica con cronómetro.', pct: -1, m: 'Ensayo con reloj', c: 'var(--ambar)' },
      { r: 'defensa', i: 'defensa', t: 'Defensa', d: 'Frases preparadas y puntos débiles.', pct: -1, m: (window.PUNTOS_DEBILES || []).length + ' puntos débiles', c: 'var(--bloqueada)' }
    ];
    var htmlModos = '';
    for (var m = 0; m < modos.length; m++) {
      htmlModos += '<a class="tarjeta modo foco" href="#/' + modos[m].r + '" style="--acento:' + modos[m].c + '">' +
        '<span class="icono-modo">' + Efectos.icono(modos[m].i) + '</span><h3>' + modos[m].t + '</h3><p>' + modos[m].d + '</p>' +
        '<span class="modo-pie"><span>' + modos[m].m + '</span>' + Efectos.icono('flecha') + '</span>' +
        (modos[m].pct >= 0 ? '<span class="barra-progreso fina"><span style="width:' + modos[m].pct + '%;background:' + modos[m].c + '"></span></span>' : '') + '</a>';
    }

    var filas = '';
    for (var a = 0; a < datosAreas.length; a++) {
      var x = datosAreas[a];
      filas += '<a class="area-fila" href="#/test?area=' + x.area.id + '">' +
        '<span class="punto" style="background:' + x.color + ';box-shadow:0 0 12px ' + x.color + '"></span>' +
        '<span><b>' + esc(x.area.nombre) + '</b><span class="barra-progreso"><span style="width:' + x.pct + '%;background:' + x.color + '"></span></span></span>' +
        '<span class="pequeno suave">' + x.d.bien + '/' + x.d.total + '</span></a>';
    }

    var htmlFallos = '';
    if (fallos.length === 0) {
      htmlFallos = '<div class="vacio-bonito">' + Efectos.icono('chispa') + '<p>Sin fallos pendientes. Cuando falles alguna, saldrá aquí.</p></div>';
    } else {
      htmlFallos = '<ul class="lista-repaso">';
      for (var f = 0; f < fallos.length && f < 4; f++) {
        htmlFallos += '<li class="mal"><a href="#/preguntas?id=' + fallos[f].id + '">' + fallos[f].p + '</a></li>';
      }
      htmlFallos += '</ul><p style="margin:12px 0 0"><a class="boton ambar" href="#/test?fallos=1">Repasar ' + fallos.length + '</a></p>';
    }

    function dato(icono, valor, sufijo, texto, color) {
      return '<div class="tarjeta dato foco" style="--acento:' + color + '"><span class="dato-icono">' + Efectos.icono(icono) + '</span>' +
        '<span class="dato-valor" data-contar="' + valor + '" data-sufijo="' + (sufijo || '') + '">0</span><span class="dato-texto">' + texto + '</span></div>';
    }

    principal.innerHTML = notaSinServidor() +
      '<section class="hero">' +
      '<div class="hero-cuadricula"></div>' +
      '<div class="hero-texto">' +
      '<span class="lema">Organiza. Colabora. Entrega.</span>' +
      '<h1>Prepárate la defensa de <span class="degradado">Proyectada</span></h1>' +
      '<p>Tests, simulacro de mesa y el código del proyecto en un solo sitio. Cada respuesta enlaza con el archivo y la línea donde está.</p>' +
      '<div class="mision" style="--acento:' + mision.color + '"><span class="mision-etiqueta">' + Efectos.icono('diana') + 'Misión de hoy</span>' +
      '<b>' + esc(mision.titulo) + '</b><span>' + esc(mision.texto) + '</span>' +
      '<a class="boton ambar" href="' + mision.href + '">' + mision.boton + Efectos.icono('flecha') + '</a></div>' +
      '</div>' +
      '<div class="hero-anillos">' + anillosSvg([{ v: preparacion, color: '#FFB547' }]) +
      '<div class="anillos-centro"><b data-contar="' + preparacion + '" data-sufijo="%">0</b><small>preparado</small></div>' +
      '<ul class="indicadores">' +
      indicador('Test', general.pct, '#7088FF') + indicador('Mesa', pctMesa, '#A78BFA') + indicador('Tarjetas', pctFichas, '#4ADE80') +
      '</ul></div>' +
      '<div class="hero-cuenta">' + Efectos.icono('calendario') + (dias >= 0 ? '<span><strong data-contar="' + dias + '">0</strong> días para el 20/12</span><span class="ritmo">Ritmo: <b>' + ritmo + '</b> pregunta' + (ritmo === 1 ? '' : 's') + ' nueva' + (ritmo === 1 ? '' : 's') + ' al día</span>' : '<span><strong>Entregado</strong></span>') + '</div>' +
      '</section>' +
      '<div class="datos">' +
      dato('trofeo', n.nivel, '', 'Nivel · ' + esc(n.rango), 'var(--ambar)') +
      dato('rayo', progreso.xp, ' XP', 'Experiencia total', 'var(--primario)') +
      dato('llama', racha, racha === 1 ? ' día' : ' días', hoyEstudiado() ? 'Racha · hoy ya cuenta' : 'Racha · estudia hoy', 'var(--bloqueada)') +
      dato('diana', acierto, '%', 'Acierto en ' + (bien + mal) + ' respuestas', 'var(--hecho)') +
      '</div>' +
      '<div class="bento">' + htmlModos +
      '<section class="tarjeta ancho"><div class="cabecera-seccion"><h2>Dominio por ámbito</h2><span class="pequeno suave">Pulsa un ámbito para hacer su test</span></div>' +
      '<div class="dominio">' + radarSvg(datosAreas) + '<div class="dominio-lista">' + filas + '</div></div></section>' +
      '<section class="tarjeta"><div class="cabecera-seccion"><h2>Repasar fallos</h2></div>' + htmlFallos + '</section>' +
      '</div>';
    animarPantalla();
  };

  // ---------------------------------------------------------------
  //  Test
  // ---------------------------------------------------------------

  RUTAS.test = function (params) {
    var conf = leerLocal('proyectada.configTest', { areas: [], niveles: ['1', '2', '3'], tipo: 'ambos', numero: '10' });

    // Atajos desde otras pantallas: ?fallos=1, ?marcadas=1, ?area=, ?archivo=, ?ids=
    if (params.fallos || params.marcadas || params.area || params.archivo || params.ids) {
      var lista = [];
      var ids = params.ids ? params.ids.split(',') : null;
      for (var i = 0; i < TEST.length; i++) {
        var q = TEST[i];
        var vale = true;
        if (params.fallos && !estaFallada(q.id)) vale = false;
        if (params.marcadas && !estaMarcada(q.id)) vale = false;
        if (params.area && q.area !== params.area) vale = false;
        if (params.archivo && archivosDe(q).indexOf(params.archivo) < 0) vale = false;
        if (ids && ids.indexOf(q.id) < 0) vale = false;
        if (vale) lista.push(q);
      }
      if (lista.length === 0) {
        principal.innerHTML = cabecera('Test', 'No hay preguntas', 'Con ese filtro no queda ninguna pregunta.', '<a class="boton" href="#/test">Configurar un test</a>');
      } else {
        lista = barajar(lista);
        if (params.area && lista.length > 15) lista = lista.slice(0, 15);
        empezarTest(lista);
      }
      return;
    }

    principal.innerHTML = cabecera('Practicar', 'Test', 'Elige qué quieres repasar. Las opciones salen barajadas y cada respuesta explica por qué, con enlace al código.') +
      '<section class="tarjeta config-test">' +
      '<div class="campo"><span class="titulo-campo">Ámbitos (ninguno = todos)</span>' + chipsAreas(conf.areas) + '</div>' +
      '<div class="campo"><span class="titulo-campo">Nivel</span>' + chipsSimples('niveles', [{ v: '1', t: 'Básica' }, { v: '2', t: 'Media' }, { v: '3', t: 'Difícil' }], conf.niveles) + '</div>' +
      '<div class="campo"><span class="titulo-campo">Tipo</span>' + chipsSimples('tipo', [{ v: 'ambos', t: 'Todas' }, { v: 'test', t: 'Solo teoría' }, { v: 'codigo', t: 'Solo con código' }], [conf.tipo]) + '</div>' +
      '<div class="campo"><span class="titulo-campo">Número de preguntas</span>' + chipsSimples('numero', [{ v: '5', t: '5' }, { v: '10', t: '10' }, { v: '20', t: '20' }, { v: '40', t: '40' }, { v: 'todas', t: 'Todas' }], [conf.numero]) + '</div>' +
      '<div class="campo"><span class="titulo-campo">Solo…</span><div class="chips">' +
      '<label class="chip elegible"><input type="checkbox" id="soloFalladas"> falladas</label>' +
      '<label class="chip elegible"><input type="checkbox" id="soloMarcadas"> marcadas ☆</label>' +
      '<label class="chip elegible"><input type="checkbox" id="soloNuevas"> sin hacer</label></div></div>' +
      '<div class="pie-pregunta"><span class="suave pequeno" id="cuantas"></span><div class="derecha"><button class="boton" id="empezar">Empezar</button></div></div>' +
      '</section>';

    activarChips(principal, 'areas', true);
    activarChips(principal, 'niveles', true);
    activarChips(principal, 'tipo', false);
    activarChips(principal, 'numero', false);

    function filtrar() {
      var areas = valoresChips(principal, 'areas');
      var niveles = valoresChips(principal, 'niveles');
      var tipo = valoresChips(principal, 'tipo')[0] || 'ambos';
      var falladas = $('#soloFalladas').checked, marcadas = $('#soloMarcadas').checked, nuevas = $('#soloNuevas').checked;
      var res = [];
      for (var i = 0; i < TEST.length; i++) {
        var q = TEST[i];
        var vale = (areas.length === 0 || areas.indexOf(q.area) >= 0) &&
          (niveles.length === 0 || niveles.indexOf(String(q.nivel)) >= 0) &&
          (tipo === 'ambos' || q.tipo === tipo);
        if (falladas && !estaFallada(q.id)) vale = false;
        if (marcadas && !estaMarcada(q.id)) vale = false;
        if (nuevas && progreso.p[q.id] && progreso.p[q.id].ult) vale = false;
        if (vale) res.push(q);
      }
      return res;
    }

    function contar() {
      var n = filtrar().length;
      $('#cuantas').textContent = n + ' pregunta' + (n === 1 ? '' : 's') + ' con este filtro';
      $('#empezar').disabled = n === 0;
    }
    var caja = $('.config-test');
    caja.addEventListener('click', function () { setTimeout(contar, 0); });
    caja.addEventListener('change', contar);
    contar();

    $('#empezar').addEventListener('click', function () {
      var c = {
        areas: valoresChips(principal, 'areas'), niveles: valoresChips(principal, 'niveles'),
        tipo: valoresChips(principal, 'tipo')[0] || 'ambos', numero: valoresChips(principal, 'numero')[0] || '10'
      };
      guardarLocal('proyectada.configTest', c);
      var lista = barajar(filtrar());
      if (c.numero !== 'todas') lista = lista.slice(0, parseInt(c.numero, 10));
      empezarTest(lista);
    });
  };

  function empezarTest(lista) {
    var t = { lista: lista, i: 0, respuestas: [], respondida: false, orden: [], xp: 0 };

    function pintarPregunta() {
      var q = t.lista[t.i];
      t.respondida = false;
      var indices = [];
      for (var n = 0; n < q.o.length; n++) indices.push(n);
      t.orden = barajar(indices);
      var pct = Math.round(t.i * 100 / t.lista.length);
      var opciones = '';
      for (var k = 0; k < t.orden.length; k++) {
        opciones += '<li><button class="opcion foco" data-o="' + t.orden[k] + '"><span class="letra">' + (k + 1) + '</span><span>' + q.o[t.orden[k]] + '</span></button></li>';
      }
      principal.innerHTML =
        '<div class="contador-test"><span class="paso-actual"><b>' + (t.i + 1) + '</b><small>/ ' + t.lista.length + '</small></span>' +
        '<div class="barra-progreso gruesa"><span style="width:' + pct + '%"></span></div>' +
        '<span class="combo' + (progreso.racha >= 3 ? ' activo' : '') + '" id="combo">' + Efectos.icono('rayo') + 'COMBO ×<b>' + progreso.racha + '</b></span>' +
        '<span class="xp-sesion" id="xpSesion">' + Efectos.icono('chispa') + '<b>' + t.xp + '</b> XP</span>' +
        '<a class="boton fantasma pequeno" href="#/test">Salir</a></div>' +
        '<div class="test-zona' + (q.frag ? ' con-codigo' : '') + '">' +
        (q.frag ? '<div class="test-codigo"><div class="ide-cabecera"><span class="semaforo"><i></i><i></i><i></i></span><span>' + esc(nombreCorto(q.frag.a)) + '</span></div><div id="fragmento"></div></div>' : '') +
        '<section class="tarjeta test-pregunta" id="tarjetaPregunta">' +
        '<div class="chips" style="margin-bottom:12px">' + chipArea(q.area) + chipNivel(q.nivel) + (q.tipo === 'codigo' ? '<span class="chip">' + Efectos.icono('codigo') + 'Con código</span>' : '') + '</div>' +
        '<div class="pregunta-enunciado">' + q.p + '</div>' +
        '<ul class="opciones">' + opciones + '</ul>' +
        '<div id="explicacion"></div>' +
        '<div class="pie-pregunta"><button class="boton secundario pequeno" id="marcar" aria-pressed="' + !!estaMarcada(q.id) + '">' + Efectos.icono('estrella') + (estaMarcada(q.id) ? 'Marcada' : 'Marcar') + '</button>' +
        '<span class="pequeno suave atajos"><kbd>1</kbd>–<kbd>' + q.o.length + '</kbd> responder · <kbd>Enter</kbd> seguir</span>' +
        '<div class="derecha"><button class="boton" id="siguiente" hidden>' + (t.i + 1 < t.lista.length ? 'Siguiente' : 'Ver resultado') + Efectos.icono('flecha') + '</button></div></div>' +
        '</section></div>';

      if (q.frag) pintarFragmento($('#fragmento'), q.frag);

      $('.opciones').addEventListener('click', function (ev) {
        var b = ev.target.closest('.opcion');
        if (b) responder(parseInt(b.getAttribute('data-o'), 10));
      });
      $('#siguiente').addEventListener('click', siguiente);
      $('#marcar').addEventListener('click', function () {
        var m = alternarMarca(q.id);
        this.innerHTML = Efectos.icono('estrella') + (m ? 'Marcada' : 'Marcar');
        this.setAttribute('aria-pressed', m);
      });
    }

    function responder(elegida) {
      if (t.respondida) return;
      t.respondida = true;
      var q = t.lista[t.i];
      var buena = correctaDe(q);
      var acierto = elegida === buena;
      registrarTest(q.id, acierto);
      t.respuestas.push({ q: q, elegida: elegida, ok: acierto });

      var botones = $$('.opcion');
      var elegido = null;
      for (var i = 0; i < botones.length; i++) {
        var o = parseInt(botones[i].getAttribute('data-o'), 10);
        botones[i].disabled = true;
        if (o === elegida) elegido = botones[i];
        if (o === buena) botones[i].classList.add('correcta');
        else if (o === elegida) botones[i].classList.add('incorrecta');
        else botones[i].classList.add('apagada');
      }
      // Recompensa: 10 XP por acierto, +5 si vas en combo (3 o más seguidas). Fallar también suma 2: se aprende igual
      var tarjeta = $('#tarjetaPregunta');
      tarjeta.classList.add(acierto ? 'pulso-bien' : 'temblor');
      var xp = acierto ? 10 + (progreso.racha >= 3 ? 5 : 0) : 2;
      t.xp += xp;
      ganarXP(xp, elegido);
      Efectos.sonar(acierto ? (progreso.racha >= 3 ? 'combo' : 'acierto') : 'fallo');
      if (!acierto && navigator.vibrate) navigator.vibrate(60);
      var combo = $('#combo');
      combo.classList.toggle('activo', progreso.racha >= 3);
      combo.classList.toggle('sube', acierto && progreso.racha >= 3);
      $('b', combo).textContent = progreso.racha;
      $('#xpSesion b').textContent = t.xp;
      $('#explicacion').innerHTML = '<div class="explicacion ' + (acierto ? 'bien' : 'malo') + '">' +
        '<h4>' + (acierto ? '¡Correcto!' : 'No es esa. La buena: ' + q.o[buena]) + '</h4>' +
        '<p style="margin:0">' + (q.e || '') + '</p>' + enlacesRefs(q) + '</div>';
      var sig = $('#siguiente');
      sig.hidden = false;
      sig.focus({ preventScroll: true });
    }

    function siguiente() {
      if (!t.respondida) return;
      t.i++;
      if (t.i < t.lista.length) {
        pintarPregunta();
        window.scrollTo(0, 0);
      } else {
        pintarResultado();
      }
    }

    function pintarResultado() {
      vista.tecla = null;
      var bien = 0;
      var falladas = [];
      for (var i = 0; i < t.respuestas.length; i++) {
        if (t.respuestas[i].ok) bien++; else falladas.push(t.respuestas[i].q.id);
      }
      var total = t.respuestas.length;
      var pct = total ? Math.round(bien * 100 / total) : 0;
      anotarHistorial('test', bien, total);
      var color = pct >= 80 ? 'var(--ok)' : (pct >= 50 ? 'var(--ambar)' : 'var(--mal)');
      var mensaje = pct >= 80 ? 'Muy bien: esto lo tienes.' : (pct >= 50 ? 'Vas bien, repasa las falladas.' : 'Toca repasar: mira las explicaciones y el código.');

      var repaso = '';
      for (var j = 0; j < t.respuestas.length; j++) {
        var r = t.respuestas[j];
        repaso += '<li class="' + (r.ok ? 'bien' : 'mal') + '"><div style="font-weight:600;margin-bottom:4px">' + r.q.p + '</div>' +
          (r.ok ? '' : '<div class="pequeno"><span class="suave">Tu respuesta:</span> ' + r.q.o[r.elegida] + '</div>') +
          '<div class="pequeno"><span class="suave">Correcta:</span> ' + r.q.o[correctaDe(r.q)] + '</div>' +
          (r.ok ? '' : '<div class="pequeno suave" style="margin-top:4px">' + (r.q.e || '') + '</div>' + enlacesRefs(r.q)) + '</li>';
      }

      // Bonus por terminar: 20 XP, o 50 si es perfecto
      var bonus = total >= 5 ? (pct === 100 ? 50 : 20) : 0;
      if (bonus) { t.xp += bonus; ganarXP(bonus, null); }
      principal.innerHTML = cabecera('Resultado', pct === 100 ? '¡Perfecto!' : 'Test terminado', '') +
        '<section class="tarjeta resultado"><div class="resultado-cabecera">' + anillosSvg([{ v: pct, color: pct >= 80 ? '#22C55E' : (pct >= 50 ? '#FFB547' : '#EF4444') }]).replace('class="anillos"', 'class="anillos solo"') +
        '<div class="resultado-numero"><b data-contar="' + pct + '" data-sufijo="%">0</b><small>' + bien + ' de ' + total + '</small></div>' +
        '<div><h2>' + mensaje + '</h2>' +
        '<div class="chips" style="margin:6px 0 14px"><span class="chip brillante">' + Efectos.icono('chispa') + '+' + t.xp + ' XP</span>' +
        (bonus ? '<span class="chip">' + Efectos.icono('trofeo') + 'Bonus ' + (pct === 100 ? 'perfecto' : 'por terminar') + ' +' + bonus + '</span>' : '') +
        '<span class="chip">' + Efectos.icono('rayo') + 'Mejor racha ' + progreso.mejorRacha + '</span></div>' +
        '<div class="chips">' + (falladas.length ? '<a class="boton ambar" href="#/test?ids=' + falladas.join(',') + '">Repetir las ' + falladas.length + ' falladas</a>' : '') +
        '<a class="boton" href="#/test">Otro test</a><a class="boton secundario" href="#/progreso">Mi progreso</a></div></div></div></section>' +
        '<section class="tarjeta"><h2>Repaso</h2><ul class="lista-repaso">' + repaso + '</ul></section>';
      animarPantalla();
      if (pct >= 80 && total >= 3) setTimeout(function () { Efectos.confeti(); Efectos.sonar('nivel'); }, 450);
    }

    vista.tecla = function (ev) {
      if (!t.lista[t.i]) return;
      var n = parseInt(ev.key, 10);
      if (!t.respondida && n >= 1 && n <= t.orden.length) {
        ev.preventDefault();
        responder(t.orden[n - 1]);
      } else if (ev.key === 'Enter' && t.respondida) {
        ev.preventDefault();
        siguiente();
      }
    };

    pintarPregunta();
  }

  // ---------------------------------------------------------------
  //  Simulacro de mesa
  // ---------------------------------------------------------------

  function leerEnVoz(texto) {
    if (!window.speechSynthesis) { aviso('Este navegador no puede leer en voz alta', 'mal'); return; }
    window.speechSynthesis.cancel();
    var u = new SpeechSynthesisUtterance(texto);
    u.lang = 'es-ES';
    u.rate = 1;
    var voces = window.speechSynthesis.getVoices();
    var i = 0, elegida = null;
    while (i < voces.length && !elegida) {
      if (voces[i].lang && voces[i].lang.indexOf('es') === 0) elegida = voces[i];
      i++;
    }
    if (elegida) u.voice = elegida;
    window.speechSynthesis.speak(u);
  }

  RUTAS.mesa = function (params) {
    var conf = leerLocal('proyectada.configMesa', { areas: [], tiempo: '90' });

    principal.innerHTML = cabecera('Practicar', 'Simulacro de mesa',
      'Una pregunta abierta como las del tribunal. Contesta en voz alta antes de que acabe el reloj, mira la respuesta modelo y puntúate con los puntos clave.') +
      '<section class="tarjeta config-test">' +
      '<div class="campo"><span class="titulo-campo">Ámbitos (ninguno = todos)</span>' + chipsAreas(conf.areas) + '</div>' +
      '<div class="campo"><span class="titulo-campo">Tiempo para contestar</span>' + chipsSimples('tiempo', [{ v: '60', t: '1 min' }, { v: '90', t: '1 min 30' }, { v: '120', t: '2 min' }, { v: '180', t: '3 min' }], [conf.tiempo]) + '</div>' +
      '<div class="campo"><span class="titulo-campo">Preferencia</span><div class="chips">' +
      '<label class="chip elegible"><input type="checkbox" id="soloTrampa"> solo preguntas con truco</label>' +
      '<label class="chip elegible"><input type="checkbox" id="soloFlojas" checked> primero las que no tengo bien</label></div></div>' +
      '<div class="pie-pregunta"><span class="suave pequeno">' + ABIERTAS.length + ' preguntas abiertas</span><div class="derecha"><button class="boton" id="empezar">Empezar</button></div></div></section>';

    activarChips(principal, 'areas', true);
    activarChips(principal, 'tiempo', false);

    if (params.id && PREG[params.id] && PREG[params.id].tipo === 'abierta') {
      empezarMesa([PREG[params.id]], parseInt(conf.tiempo, 10));
      return;
    }

    $('#empezar').addEventListener('click', function () {
      var c = { areas: valoresChips(principal, 'areas'), tiempo: valoresChips(principal, 'tiempo')[0] || '90' };
      guardarLocal('proyectada.configMesa', c);
      var trampa = $('#soloTrampa').checked, flojas = $('#soloFlojas').checked;
      var lista = [];
      for (var i = 0; i < ABIERTAS.length; i++) {
        var q = ABIERTAS[i];
        if ((c.areas.length === 0 || c.areas.indexOf(q.area) >= 0) && (!trampa || q.trampa)) lista.push(q);
      }
      if (lista.length === 0) { aviso('No hay preguntas con ese filtro', 'mal'); return; }
      lista = barajar(lista);
      if (flojas) {
        // Primero las nunca hechas o con nota baja (sort estable: se mantiene el azar entre iguales)
        lista.sort(function (x, y) {
          var nx = progreso.a[x.id] ? progreso.a[x.id].nota + 1 : 0;
          var ny = progreso.a[y.id] ? progreso.a[y.id].nota + 1 : 0;
          return nx - ny;
        });
      }
      empezarMesa(lista, parseInt(c.tiempo, 10));
    });
  };

  function empezarMesa(lista, segundos) {
    var m = { lista: lista, i: 0, restante: segundos, mostrada: false, notas: [] };
    var reloj = null;

    function pintar() {
      var q = m.lista[m.i];
      m.restante = segundos;
      m.mostrada = false;
      principal.innerHTML =
        '<div class="contador-test"><span class="paso-actual"><b>' + (m.i + 1) + '</b><small>/ ' + m.lista.length + '</small></span>' +
        '<div class="barra-progreso gruesa"><span style="width:' + Math.round(m.i * 100 / m.lista.length) + '%"></span></div>' +
        '<span class="xp-sesion">' + Efectos.icono('rayo') + 'Bien +15 · Regular +8 · Mal +3</span>' +
        '<a class="boton fantasma pequeno" href="#/mesa">Salir</a></div>' +
        '<section class="tarjeta mesa escenario">' +
        '<div class="mesa-cabecera"><div class="reloj" id="reloj"><svg viewBox="0 0 120 120" aria-hidden="true"><circle class="reloj-fondo" cx="60" cy="60" r="52"/><circle class="reloj-valor" cx="60" cy="60" r="52" pathLength="100"/></svg><span>' + mmss(segundos) + '<small>para contestar</small></span></div>' +
        '<div><div class="chips">' + chipArea(q.area) + chipNivel(q.nivel) + (q.trampa ? '<span class="chip" style="color:var(--mal)">Con truco</span>' : '') + '</div>' +
        '<p class="mesa-pregunta">' + esc(q.p) + '</p></div></div>' +
        '<div class="puntuar"><button class="boton" id="mostrar">' + Efectos.icono('ojo') + 'Mostrar respuesta <kbd>Enter</kbd></button>' +
        '<button class="boton secundario" id="pausa">' + Efectos.icono('pausa') + '<span>Pausar</span></button>' +
        '<button class="boton secundario" id="voz">' + Efectos.icono('voz') + 'Leer pregunta</button>' +
        '<button class="boton secundario" id="saltar">' + Efectos.icono('saltar') + 'Otra pregunta</button></div>' +
        '<div id="respuesta"></div></section>';

      $('#mostrar').addEventListener('click', mostrar);
      $('#voz').addEventListener('click', function () { leerEnVoz(q.p); });
      $('#saltar').addEventListener('click', function () { pasar(); });
      $('#pausa').addEventListener('click', function () {
        if (reloj) { clearInterval(reloj); reloj = null; $('span', this).textContent = 'Seguir'; }
        else { arrancarReloj(); $('span', this).textContent = 'Pausar'; }
      });
      arrancarReloj();
    }

    function arrancarReloj() {
      reloj = intervalo(function () {
        if (m.restante > 0) m.restante--;
        pintarReloj();
        if (m.restante === 0) { clearInterval(reloj); reloj = null; }
      }, 1000);
    }

    function pintarReloj() {
      var el = $('#reloj');
      if (!el) return;
      var pct = Math.round(m.restante * 100 / segundos);
      $('.reloj-valor', el).style.strokeDashoffset = 100 - pct;
      el.classList.toggle('poco', pct <= 33 && m.restante > 10);
      el.classList.toggle('critico', m.restante <= 10 && m.restante > 0);
      el.classList.toggle('fin', m.restante === 0);
      $('span', el).innerHTML = (m.restante === 0 ? '¡Tiempo!' : mmss(m.restante)) + '<small>' + (m.restante === 0 ? 'cierra la idea' : 'para contestar') + '</small>';
      if (m.restante <= 10 && m.restante > 0) Efectos.sonar('tic');
    }

    function mostrar() {
      if (m.mostrada) return;
      m.mostrada = true;
      if (reloj) { clearInterval(reloj); reloj = null; }
      var q = m.lista[m.i];
      var claves = '';
      var lista = q.claves || [];
      for (var i = 0; i < lista.length; i++) {
        claves += '<li><label><input type="checkbox" data-clave="' + i + '"> <span>' + lista[i] + '</span></label></li>';
      }
      var rep = '';
      var lrep = q.rep || [];
      for (var j = 0; j < lrep.length; j++) rep += '<li>' + esc(lrep[j]) + '</li>';

      $('#respuesta').innerHTML = '<div class="respuesta-modelo">' +
        '<h3>Respuesta modelo</h3>' + q.resp +
        (claves ? '<h4>Marca los puntos clave que has dicho</h4><ul class="claves">' + claves + '</ul>' : '') +
        (rep ? '<h4>Repreguntas que pueden venir</h4><ul class="repreguntas">' + rep + '</ul>' : '') +
        enlacesRefs(q) +
        '<h4 style="margin-top:16px">¿Cómo te ha salido? <span class="suave pequeno" id="sugerencia"></span></h4>' +
        '<div class="puntuar"><button class="boton ok" data-nota="2">Bien <kbd>1</kbd></button><button class="boton ambar" data-nota="1">Regular <kbd>2</kbd></button><button class="boton mal" data-nota="0">Mal <kbd>3</kbd></button>' +
        '<button class="boton secundario" id="vozResp">' + Efectos.icono('sonido') + 'Leer respuesta</button></div></div>';
      // Con la respuesta a la vista ya no tiene sentido mostrarla ni pausar
      $('#mostrar').hidden = true;
      $('#pausa').hidden = true;

      $('#respuesta').addEventListener('change', function () {
        var marcadas = $$('#respuesta input[data-clave]:checked').length;
        var total = lista.length;
        var sugerida = marcadas === total ? 'Bien' : (marcadas * 2 >= total ? 'Regular' : 'Mal');
        $('#sugerencia').textContent = '(' + marcadas + ' de ' + total + ' claves: sugerencia «' + sugerida + '»)';
      });
      $('#respuesta').addEventListener('click', function (ev) {
        var b = ev.target.closest('[data-nota]');
        if (b) puntuar(parseInt(b.getAttribute('data-nota'), 10), b);
      });
      $('#vozResp').addEventListener('click', function () { leerEnVoz(sinEtiquetas(q.resp)); });
    }

    function puntuar(nota, boton) {
      var q = m.lista[m.i];
      registrarAbierta(q.id, nota);
      // Contestar en voz alta siempre suma: 15 bien, 8 regular, 3 mal
      ganarXP([3, 8, 15][nota], boton || $('[data-nota="' + nota + '"]'));
      Efectos.sonar(nota === 2 ? 'acierto' : (nota === 1 ? 'giro' : 'fallo'));
      m.notas.push({ q: q, nota: nota });
      pasar();
    }

    function pasar() {
      if (reloj) { clearInterval(reloj); reloj = null; }
      if (window.speechSynthesis) window.speechSynthesis.cancel();
      m.i++;
      if (m.i < m.lista.length) { pintar(); window.scrollTo(0, 0); }
      else terminar();
    }

    function terminar() {
      vista.tecla = null;
      var bien = 0;
      var filas = '';
      var nombres = ['Mal', 'Regular', 'Bien'];
      for (var i = 0; i < m.notas.length; i++) {
        if (m.notas[i].nota === 2) bien++;
        filas += '<li class="' + (m.notas[i].nota === 2 ? 'bien' : 'mal') + '"><b>' + nombres[m.notas[i].nota] + '</b> · ' + esc(m.notas[i].q.p) +
          ' <a class="pequeno" href="#/mesa?id=' + m.notas[i].q.id + '">repetir</a></li>';
      }
      if (m.notas.length) anotarHistorial('mesa', bien, m.notas.length);
      principal.innerHTML = cabecera('Simulacro', 'Ronda terminada', m.notas.length ? bien + ' de ' + m.notas.length + ' contestadas bien.' : 'No has puntuado ninguna pregunta.',
        '<a class="boton" href="#/mesa">Otra ronda</a>') +
        (filas ? '<section class="tarjeta"><ul class="lista-repaso">' + filas + '</ul></section>' : '');
    }

    vista.tecla = function (ev) {
      if (!m.lista[m.i]) return;
      if (ev.key === 'Enter' && !m.mostrada) { ev.preventDefault(); mostrar(); }
      else if (m.mostrada && (ev.key === '1' || ev.key === '2' || ev.key === '3')) {
        ev.preventDefault();
        puntuar(2 - (parseInt(ev.key, 10) - 1));
      }
    };

    pintar();
  }

  // ---------------------------------------------------------------
  //  Tarjetas (flashcards)
  // ---------------------------------------------------------------

  RUTAS.tarjetas = function (params) {
    var fuente = params.de || 'glosario';
    var area = params.area || '';
    var soloRepasar = params.repasar === '1';

    var pestanas = [{ v: 'glosario', t: 'Glosario (' + GLOSARIO.length + ')' }, { v: 'abiertas', t: 'Preguntas abiertas (' + ABIERTAS.length + ')' }, { v: 'test', t: 'Test (' + TEST.length + ')' }];
    var htmlPest = '<div class="pestanas" role="tablist">';
    for (var i = 0; i < pestanas.length; i++) {
      htmlPest += '<button role="tab" data-de="' + pestanas[i].v + '" aria-selected="' + (pestanas[i].v === fuente) + '">' + pestanas[i].t + '</button>';
    }
    htmlPest += '</div>';

    var opcionesArea = '<option value="">Todos los ámbitos</option>';
    for (var k = 0; k < AREAS.length; k++) opcionesArea += '<option value="' + AREAS[k].id + '"' + (AREAS[k].id === area ? ' selected' : '') + '>' + esc(AREAS[k].nombre) + '</option>';

    // Monta la baraja: { id, delante, detras, area }
    var baraja = [];
    var origen = fuente === 'abiertas' ? ABIERTAS : (fuente === 'test' ? TEST : GLOSARIO);
    for (var j = 0; j < origen.length; j++) {
      var x = origen[j];
      var id = fuente === 'glosario' ? 'glo:' + x.t : x.id;
      if ((!area || x.area === area) && (!soloRepasar || progreso.f[id] !== 'sabida')) {
        if (fuente === 'glosario') baraja.push({ id: id, area: x.area, delante: '<h2>' + esc(x.t) + '</h2><p class="suave">¿Qué es y dónde se usa en Proyectada?</p>', detras: '<h3>' + esc(x.t) + '</h3><p>' + esc(x.d) + '</p>' });
        else if (fuente === 'abiertas') baraja.push({ id: id, area: x.area, delante: '<h2>' + esc(x.p) + '</h2>', detras: x.resp + enlacesRefs(x) });
        else baraja.push({ id: id, area: x.area, delante: '<h2>' + x.p + '</h2>' + (x.frag ? '<p class="suave pequeno">Pregunta sobre <code>' + esc(nombreCorto(x.frag.a)) + '</code></p>' : ''), detras: '<h3>' + x.o[correctaDe(x)] + '</h3><p class="suave">' + (x.e || '') + '</p>' + enlacesRefs(x) });
      }
    }
    baraja = barajar(baraja);
    var pos = 0;

    principal.innerHTML = '<div class="barra-tarjetas"><h1>Tarjetas</h1>' + htmlPest +
      '<select id="filtroArea" aria-label="Ámbito">' + opcionesArea + '</select>' +
      '<label class="chip elegible"><input type="checkbox" id="soloRepasar"' + (soloRepasar ? ' checked' : '') + '> ocultar las que ya sé</label></div>' +
      '<div class="mazo"><span class="pequeno suave" id="cuentaFichas"></span><span class="barra-progreso fina"><span id="barraMazo"></span></span></div>' +
      '<div id="zonaFicha"></div>';

    function irA(de, ar, rep) {
      location.hash = '#/tarjetas?de=' + de + (ar ? '&area=' + ar : '') + (rep ? '&repasar=1' : '');
    }
    $('.pestanas').addEventListener('click', function (ev) {
      var b = ev.target.closest('button[data-de]');
      if (b) irA(b.getAttribute('data-de'), area, soloRepasar);
    });
    $('#filtroArea').addEventListener('change', function () { irA(fuente, this.value, soloRepasar); });
    $('#soloRepasar').addEventListener('change', function () { irA(fuente, area, this.checked); });

    function contarSabidas() {
      var s = 0;
      for (var i = 0; i < baraja.length; i++) if (progreso.f[baraja[i].id] === 'sabida') s++;
      return s;
    }

    function pintar() {
      var zona = $('#zonaFicha');
      if (baraja.length === 0) {
        zona.innerHTML = '<div class="tarjeta vacio">No quedan tarjetas con este filtro. ¡Las sabes todas!</div>';
        $('#cuentaFichas').textContent = '';
        return;
      }
      var f = baraja[pos];
      var estado = progreso.f[f.id];
      zona.innerHTML = '<div class="escena"><div class="ficha foco" id="ficha" tabindex="0" role="button" aria-label="Girar tarjeta">' +
        '<div class="cara delante">' + chipArea(f.area) + f.delante + '<span class="pista">' + Efectos.icono('girar') + '<kbd>Espacio</kbd> para girar</span></div>' +
        '<div class="cara detras">' + f.detras + '</div></div>' +
        '<div class="ficha-controles">' +
        '<button class="boton secundario" id="anterior" aria-label="Anterior"><kbd>←</kbd></button>' +
        '<button class="boton mal" id="repasar">Repasar' + (estado === 'repasar' ? ' ✓' : '') + '</button>' +
        '<button class="boton ok" id="sabida">La sé' + (estado === 'sabida' ? ' ✓' : '') + '</button>' +
        '<button class="boton secundario" id="posterior" aria-label="Siguiente"><kbd>→</kbd></button></div></div>';
      $('#cuentaFichas').innerHTML = '<b>' + (pos + 1) + '</b> / ' + baraja.length + ' · ' + contarSabidas() + ' sabidas';
      $('#barraMazo').style.width = Math.round(contarSabidas() * 100 / baraja.length) + '%';
      $('#ficha').addEventListener('click', function (ev) {
        if (!ev.target.closest('a')) girar();
      });
      $('#anterior').addEventListener('click', function () { mover(-1); });
      $('#posterior').addEventListener('click', function () { mover(1); });
      $('#sabida').addEventListener('click', function () { marcar('sabida'); });
      $('#repasar').addEventListener('click', function () { marcar('repasar'); });
    }

    function girar() { var f = $('#ficha'); if (f) { f.classList.toggle('girada'); Efectos.sonar('giro'); } }
    function mover(d) {
      if (baraja.length === 0) return;
      pos = (pos + d + baraja.length) % baraja.length;
      pintar();
    }
    function marcar(estado) {
      if (estado === 'sabida' && progreso.f[baraja[pos].id] !== 'sabida') ganarXP(3, $('#sabida'));
      Efectos.sonar(estado === 'sabida' ? 'acierto' : 'giro');
      registrarFicha(baraja[pos].id, estado);
      aviso(estado === 'sabida' ? 'Marcada como sabida' : 'Apuntada para repasar', estado === 'sabida' ? 'ok' : '');
      mover(1);
    }

    vista.tecla = function (ev) {
      if (ev.key === ' ') { ev.preventDefault(); girar(); }
      else if (ev.key === 'ArrowRight') mover(1);
      else if (ev.key === 'ArrowLeft') mover(-1);
    };

    pintar();
  };

  // ---------------------------------------------------------------
  //  Banco de preguntas
  // ---------------------------------------------------------------

  RUTAS.preguntas = function (params) {
    var todas = [];
    for (var id in PREG) todas.push(PREG[id]);

    var opcionesArea = '<option value="">Todos los ámbitos</option>';
    for (var k = 0; k < AREAS.length; k++) opcionesArea += '<option value="' + AREAS[k].id + '">' + esc(AREAS[k].nombre) + '</option>';

    principal.innerHTML = cabecera('Practicar', 'Banco de preguntas', todas.length + ' preguntas: ' + (window.PREGUNTAS || []).length + ' de test, ' + (window.PREGUNTAS_CODIGO || []).length + ' con código y ' + ABIERTAS.length + ' abiertas. Ábrelas para ver la respuesta.',
      '<a class="boton secundario" href="#/test?marcadas=1">Test de las marcadas</a>') +
      (params.archivo ? '<div class="nota info" style="margin-bottom:14px">Preguntas que citan <code>' + esc(params.archivo) + '</code> · <a href="#/preguntas">quitar filtro</a> · <a href="#/test?archivo=' + enc(params.archivo) + '">hacer test con ellas</a></div>' : '') +
      '<section class="tarjeta" style="margin-bottom:16px"><div class="rejilla cuatro">' +
      '<div class="campo"><label for="bTexto">Buscar</label><input type="search" id="bTexto" placeholder="texto, archivo, código…" value="' + esc(params.q || '') + '"></div>' +
      '<div class="campo"><label for="bArea">Ámbito</label><select id="bArea">' + opcionesArea + '</select></div>' +
      '<div class="campo"><label for="bTipo">Tipo</label><select id="bTipo"><option value="">Todos</option><option value="test">Test</option><option value="codigo">Con código</option><option value="abierta">Abiertas</option></select></div>' +
      '<div class="campo"><label for="bEstado">Estado</label><select id="bEstado"><option value="">Todas</option><option value="fallada">Falladas</option><option value="marcada">Marcadas ☆</option><option value="nueva">Sin hacer</option><option value="trampa">Con truco</option></select></div>' +
      '</div></section><p class="pequeno suave" id="bCuenta"></p><div id="bLista"></div>';

    function textoBusqueda(q) {
      var t = q.p + ' ' + (q.e || '') + ' ' + (q.resp || '') + ' ' + (q.o ? q.o.join(' ') : '') + ' ' + archivosDe(q).join(' ') + ' ' + q.id;
      return normal(t);
    }

    function filtrar() {
      var texto = normal($('#bTexto').value.trim());
      var area = $('#bArea').value, tipo = $('#bTipo').value, estado = $('#bEstado').value;
      var res = [];
      for (var i = 0; i < todas.length; i++) {
        var q = todas[i];
        var vale = (!area || q.area === area) && (!tipo || q.tipo === tipo);
        if (params.id && q.id !== params.id) vale = false;
        if (params.archivo && archivosDe(q).indexOf(params.archivo) < 0) vale = false;
        if (vale && estado === 'fallada') vale = q.tipo === 'abierta' ? (progreso.a[q.id] && progreso.a[q.id].nota === 0) : estaFallada(q.id);
        if (vale && estado === 'marcada') vale = !!estaMarcada(q.id);
        if (vale && estado === 'nueva') vale = q.tipo === 'abierta' ? !progreso.a[q.id] : !(progreso.p[q.id] && progreso.p[q.id].ult);
        if (vale && estado === 'trampa') vale = !!q.trampa;
        if (vale && texto) vale = textoBusqueda(q).indexOf(texto) >= 0;
        if (vale) res.push(q);
      }
      return res;
    }

    function pintarUna(q) {
      var cuerpo = '';
      var estado = '';
      if (q.tipo === 'abierta') {
        cuerpo = q.resp + (q.claves ? '<p class="pequeno"><b>Claves:</b> ' + q.claves.join(' · ') + '</p>' : '') +
          (q.rep ? '<p class="pequeno"><b>Repreguntas:</b> ' + esc(q.rep.join(' · ')) + '</p>' : '') +
          enlacesRefs(q) + '<p><a class="boton pequeno" href="#/mesa?id=' + q.id + '">Practicarla en la mesa</a></p>';
        if (progreso.a[q.id]) estado = ['Mal', 'Regular', 'Bien'][progreso.a[q.id].nota];
      } else {
        var ops = '';
        for (var i = 0; i < q.o.length; i++) ops += '<li' + (i === correctaDe(q) ? ' style="color:var(--ok);font-weight:600"' : ' class="suave"') + '>' + q.o[i] + '</li>';
        cuerpo = (q.frag ? '<div class="frag-banco" data-id="' + q.id + '"><button class="boton secundario pequeno">Ver el fragmento de código</button></div>' : '') +
          '<ul>' + ops + '</ul><p class="pequeno">' + (q.e || '') + '</p>' + enlacesRefs(q);
        var e = progreso.p[q.id];
        if (e && e.ult) estado = (e.ult === 'ok' ? '✓ ' : '✗ ') + e.ok + ' bien · ' + e.ko + ' mal';
      }
      var etiquetaTipo = { test: 'Test', codigo: 'Con código', abierta: 'Abierta' }[q.tipo];
      return '<details class="tarjeta plana"' + (params.id ? ' open' : '') + '><summary style="cursor:pointer;list-style:none">' +
        '<div class="chips" style="margin-bottom:6px">' + chipArea(q.area) + '<span class="chip">' + etiquetaTipo + '</span>' + chipNivel(q.nivel) +
        (q.trampa ? '<span class="chip" style="color:var(--mal)">Con truco</span>' : '') + (estaMarcada(q.id) ? '<span class="chip">★</span>' : '') +
        (estado ? '<span class="chip">' + estado + '</span>' : '') + '<span class="chip">' + q.id + '</span></div>' +
        '<b>' + (q.tipo === 'abierta' ? esc(q.p) : q.p) + '</b></summary><div style="margin-top:12px">' + cuerpo + '</div></details>';
    }

    function pintar() {
      var lista = filtrar();
      $('#bCuenta').textContent = lista.length + ' de ' + todas.length + ' preguntas';
      var html = '';
      for (var i = 0; i < lista.length; i++) html += pintarUna(lista[i]);
      $('#bLista').innerHTML = html || '<div class="tarjeta vacio">Ninguna pregunta con estos filtros.</div>';
    }

    $('#bLista').addEventListener('click', function (ev) {
      var caja = ev.target.closest('.frag-banco');
      if (caja && ev.target.closest('button')) pintarFragmento(caja, PREG[caja.getAttribute('data-id')].frag);
    });
    var campos = ['#bTexto', '#bArea', '#bTipo', '#bEstado'];
    for (var c = 0; c < campos.length; c++) {
      $(campos[c]).addEventListener('input', pintar);
      $(campos[c]).addEventListener('change', pintar);
    }
    pintar();
  };

  // ---------------------------------------------------------------
  //  Código
  // ---------------------------------------------------------------

  // Convierte la lista de rutas en un árbol { carpetas: {}, archivos: [] }
  function montarArbol(lista) {
    var raiz = { carpetas: {}, archivos: [] };
    for (var i = 0; i < lista.length; i++) {
      var partes = lista[i].ruta.split('/');
      var nodo = raiz;
      for (var j = 0; j < partes.length - 1; j++) {
        if (!nodo.carpetas[partes[j]]) nodo.carpetas[partes[j]] = { carpetas: {}, archivos: [] };
        nodo = nodo.carpetas[partes[j]];
      }
      nodo.archivos.push(lista[i].ruta);
    }
    return raiz;
  }

  function pintarArbol(nodo, prefijo, actual) {
    var html = '';
    var nombres = Object.keys(nodo.carpetas).sort();
    for (var i = 0; i < nombres.length; i++) {
      var ruta = prefijo + nombres[i] + '/';
      var abierta = actual && actual.indexOf(ruta) === 0;
      html += '<details' + (abierta ? ' open' : '') + '><summary>' + esc(nombres[i]) + '</summary>' + pintarArbol(nodo.carpetas[nombres[i]], ruta, actual) + '</details>';
    }
    var archivos = nodo.archivos.slice().sort();
    for (var j = 0; j < archivos.length; j++) {
      var destacado = window.ARCHIVOS && window.ARCHIVOS[archivos[j]] ? ' ★' : '';
      html += '<a href="#/codigo?f=' + enc(archivos[j]) + '" data-ruta="' + esc(archivos[j]) + '"' + (archivos[j] === actual ? ' class="activo"' : '') + ' title="' + esc(archivos[j]) + '">' + esc(nombreCorto(archivos[j])) + destacado + '</a>';
    }
    return html;
  }

  RUTAS.codigo = function (params) {
    var ruta = params.f || '';
    principal.innerHTML = notaSinServidor() + cabecera('Conocer el proyecto', 'Código', 'El código real del repositorio, leído en directo. ★ = archivo con explicación. Pulsa un número de línea para marcarla y copiar el enlace.') +
      '<div class="codigo-vista"><aside class="tarjeta arbol" id="arbol"><input type="search" class="filtro" id="filtroArbol" placeholder="Filtrar archivos…"><div id="arbolLista"><p class="suave pequeno">Cargando…</p></div></aside>' +
      '<div class="visor" id="visor"></div></div>';

    if (SIN_SERVIDOR) { $('#arbolLista').innerHTML = '<p class="suave pequeno">Hace falta el servidor.</p>'; return; }

    listarArchivos().then(function (lista) {
      var el = $('#arbolLista');
      if (!el) return;
      el.innerHTML = pintarArbol(montarArbol(lista), '', ruta);
      var activo = $('#arbol a.activo');
      if (activo) activo.scrollIntoView({ block: 'center' });
      $('#filtroArbol').addEventListener('input', function () {
        var t = this.value.trim().toLowerCase();
        if (!t) { el.innerHTML = pintarArbol(montarArbol(lista), '', ruta); return; }
        var html = '';
        var n = 0;
        for (var i = 0; i < lista.length && n < 200; i++) {
          if (lista[i].ruta.toLowerCase().indexOf(t) >= 0) {
            html += '<a href="#/codigo?f=' + enc(lista[i].ruta) + '" title="' + esc(lista[i].ruta) + '" style="padding-left:8px;white-space:normal;overflow-wrap:anywhere">' + esc(lista[i].ruta) + '</a>';
            n++;
          }
        }
        el.innerHTML = html || '<p class="suave pequeno">Nada.</p>';
      });
    }).catch(function () {
      var el = $('#arbolLista');
      if (el) el.innerHTML = '<p class="suave pequeno">No se ha podido leer la lista de archivos. ¿Está el servidor arrancado?</p>';
    });

    var visor = $('#visor');
    if (!ruta) { pintarPortadaCodigo(visor, params.q || ''); return; }

    var info = window.ARCHIVOS ? window.ARCHIVOS[ruta] : null;
    var puntosInfo = '';
    if (info) for (var p = 0; p < info.puntos.length; p++) puntosInfo += '<li>' + esc(info.puntos[p]) + '</li>';
    var preguntas = preguntasDeArchivo(ruta);
    visor.innerHTML = '<div class="visor-cabecera"><span class="ruta">' + esc(ruta) + '</span><div class="acciones">' +
      '<input type="search" id="buscarEnArchivo" placeholder="Buscar en el archivo" value="' + esc(params.b || '') + '" style="width:200px">' +
      '<button class="boton secundario pequeno" id="copiarRuta">Copiar ruta</button>' +
      (preguntas.length ? '<a class="boton pequeno" href="#/preguntas?archivo=' + enc(ruta) + '">' + preguntas.length + ' pregunta' + (preguntas.length > 1 ? 's' : '') + ' sobre este archivo</a>' : '') +
      '</div></div>' +
      (info ? '<div class="nota info explicacion-archivo"><b>' + esc(info.d) + '</b>' +
        (puntosInfo ? '<ul>' + puntosInfo + '</ul>' : '') +
        (info.v ? '<p class="pequeno suave" style="margin:6px 0 0">Relacionado: ' + esc(info.v) + '</p>' : '') + '</div>' : '') +
      '<div class="bloque-codigo" id="bloqueCodigo"><p style="padding:14px">Cargando…</p></div>';

    $('#copiarRuta').addEventListener('click', function () {
      try { navigator.clipboard.writeText(ruta).then(function () { aviso('Ruta copiada', 'ok'); }); } catch (e) { aviso(ruta); }
    });

    leerArchivo(ruta).then(function (texto) {
      var bloque = $('#bloqueCodigo');
      if (!bloque) return;
      var lineas = texto.split('\n');
      var marcar = [];
      var objetivo = 0;
      if (params.l) {
        var partes = params.l.split('-');
        var a = parseInt(partes[0], 10), b = parseInt(partes[1] || partes[0], 10);
        for (var n = a; n <= b && n <= lineas.length; n++) marcar.push(n);
        objetivo = a;
      } else if (params.b) {
        var idx = buscarLinea(lineas, params.b, 0);
        if (idx < 0) {
          // Si no está tal cual, se prueba sin distinguir mayúsculas
          var i = 0;
          var bajo = params.b.toLowerCase();
          while (i < lineas.length && idx < 0) { if (lineas[i].toLowerCase().indexOf(bajo) >= 0) idx = i; i++; }
        }
        if (idx >= 0) { marcar.push(idx + 1); objetivo = idx + 1; }
        else aviso('No se encuentra «' + params.b + '» en el archivo', 'mal');
      }

      function render(buscar) {
        bloque.innerHTML = Resaltado.resaltar(texto, { ruta: ruta, marcar: marcar, buscar: buscar, enlaces: true });
      }
      render(params.b || '');
      if (objetivo) {
        var fila = document.getElementById('L' + objetivo);
        if (fila) {
          // Se desplaza el bloque y la página para que la línea quede a la vista
          bloque.scrollTop = Math.max(0, fila.offsetTop - 80);
          setTimeout(function () { bloque.scrollIntoView({ block: 'start', behavior: 'smooth' }); }, 50);
        }
      }

      bloque.addEventListener('click', function (ev) {
        var a = ev.target.closest('a[data-linea]');
        if (!a) return;
        ev.preventDefault();
        var num = parseInt(a.getAttribute('data-linea'), 10);
        var marcadas = $$('tr.marcada', bloque);
        for (var i = 0; i < marcadas.length; i++) marcadas[i].classList.remove('marcada');
        document.getElementById('L' + num).classList.add('marcada');
        marcar = [num];
        history.replaceState(null, '', '#/codigo?f=' + enc(ruta) + '&l=' + num);
      });

      var espera = null;
      $('#buscarEnArchivo').addEventListener('input', function () {
        var v = this.value;
        clearTimeout(espera);
        espera = setTimeout(function () {
          render(v);
          var primera = $('mark', bloque);
          if (primera) bloque.scrollTop = Math.max(0, primera.closest('tr').offsetTop - 80);
        }, 200);
      });
    }).catch(function () {
      var bloque = $('#bloqueCodigo');
      if (bloque) bloque.innerHTML = '<p style="padding:14px">No se puede abrir este archivo (no existe, está excluido o el servidor no responde).</p>';
    });
  };

  // Sin archivo elegido: buscador en todo el repositorio y archivos importantes
  function pintarPortadaCodigo(visor, q) {
    var importantes = '';
    var claves = Object.keys(window.ARCHIVOS || {});
    for (var i = 0; i < claves.length; i++) {
      importantes += '<a class="tarjeta plana" style="display:block;text-decoration:none;color:inherit;padding:12px 14px" href="#/codigo?f=' + enc(claves[i]) + '">' +
        '<div class="ref" style="display:inline-block;margin-bottom:4px">' + esc(nombreCorto(claves[i])) + '</div><div class="pequeno suave">' + esc(window.ARCHIVOS[claves[i]].d) + '</div></a>';
    }
    visor.innerHTML = '<section class="tarjeta buscador-global" style="margin-bottom:16px"><h2>Buscar en todo el repositorio</h2>' +
      '<input type="search" id="buscarRepo" placeholder="Por ejemplo: VisErrors, CreaCiclo, BCrypt… (mínimo 2 letras)" value="' + esc(q) + '">' +
      '<p class="pequeno suave" id="cuentaRepo" style="margin:0"></p><ul class="resultados-busqueda" id="resultadosRepo"></ul></section>' +
      '<section class="tarjeta"><h2>Archivos importantes</h2><div class="rejilla dos" style="gap:10px">' + importantes + '</div></section>';

    var espera = null;
    function buscar() {
      var t = $('#buscarRepo').value.trim();
      var lista = $('#resultadosRepo');
      if (t.length < 2) { lista.innerHTML = ''; $('#cuentaRepo').textContent = ''; return; }
      $('#cuentaRepo').textContent = 'Buscando…';
      pedirJson('/api/buscar?q=' + enc(t)).then(function (res) {
        if (!$('#resultadosRepo')) return;
        res = Array.isArray(res) ? res : [res];
        var html = '';
        for (var i = 0; i < res.length; i++) {
          html += '<li><a href="#/codigo?f=' + enc(res[i].ruta) + '&l=' + res[i].linea + '&b=' + enc(t) + '"><div class="r-ruta">' + esc(res[i].ruta) + ':' + res[i].linea + '</div><div class="r-texto">' + esc(res[i].texto) + '</div></a></li>';
        }
        lista.innerHTML = html;
        $('#cuentaRepo').textContent = res.length + (res.length >= 400 ? '+' : '') + ' coincidencias';
        history.replaceState(null, '', '#/codigo?q=' + enc(t));
      }).catch(function () { $('#cuentaRepo').textContent = 'No se ha podido buscar (¿servidor parado?)'; });
    }
    $('#buscarRepo').addEventListener('input', function () { clearTimeout(espera); espera = setTimeout(buscar, 300); });
    if (q) buscar();
  }

  // ---------------------------------------------------------------
  //  Endpoints (se leen de docs/api-endpoints.md)
  // ---------------------------------------------------------------

  var METODOS = ['GET', 'POST', 'PUT', 'PATCH', 'DELETE'];

  function leerEndpoints(md) {
    var lineas = md.replace(/\r\n/g, '\n').split('\n');
    var secciones = [];
    var actual = null;
    var dentro = false;
    for (var i = 0; i < lineas.length; i++) {
      var l = lineas[i];
      if (/^## /.test(l)) dentro = /^## Endpoints/.test(l);
      var m = /^### (.+?)(?: \((\d+)\))?\s*$/.exec(l);
      if (dentro && m) {
        actual = { nombre: m[1], dice: m[2] ? parseInt(m[2], 10) : null, filas: [] };
        secciones.push(actual);
      } else if (dentro && actual && /^\|/.test(l)) {
        var celdas = l.split('|');
        celdas = celdas.slice(1, celdas.length - 1);
        for (var c = 0; c < celdas.length; c++) celdas[c] = celdas[c].trim();
        if (celdas.length >= 4 && METODOS.indexOf(celdas[0]) >= 0) {
          actual.filas.push({
            metodo: celdas[0], ruta: celdas[1].replace(/`/g, ''),
            que: celdas.slice(2, celdas.length - 1).join(' | '), permiso: celdas[celdas.length - 1], seccion: actual.nombre
          });
        }
      }
    }
    return secciones;
  }

  RUTAS.endpoints = function (params) {
    var modo = params.modo || 'tabla';
    principal.innerHTML = notaSinServidor() + cabecera('Conocer el proyecto', 'Endpoints de la API', 'Leídos en directo de <code>docs/api-endpoints.md</code>: si cambia el documento, cambia esta pantalla.') +
      '<div class="pestanas" role="tablist"><button role="tab" data-modo="tabla" aria-selected="' + (modo === 'tabla') + '">Tabla</button>' +
      '<button role="tab" data-modo="juego" aria-selected="' + (modo === 'juego') + '">Adivina el endpoint</button></div><div id="zonaEp"><p class="suave">Cargando…</p></div>';
    $('.pestanas').addEventListener('click', function (ev) {
      var b = ev.target.closest('button[data-modo]');
      if (b) location.hash = '#/endpoints?modo=' + b.getAttribute('data-modo');
    });
    if (SIN_SERVIDOR) { $('#zonaEp').innerHTML = ''; return; }

    leerArchivo('docs/api-endpoints.md').then(function (md) {
      var secciones = leerEndpoints(md);
      var todos = [];
      for (var i = 0; i < secciones.length; i++) todos = todos.concat(secciones[i].filas);
      if (!$('#zonaEp')) return;
      if (modo === 'juego') juegoEndpoints($('#zonaEp'), todos);
      else tablaEndpoints($('#zonaEp'), secciones, todos);
    }).catch(function () { $('#zonaEp').innerHTML = '<div class="nota mal">No se ha podido leer docs/api-endpoints.md.</div>'; });
  };

  function tablaEndpoints(zona, secciones, todos) {
    var avisos = '';
    for (var i = 0; i < secciones.length; i++) {
      var s = secciones[i];
      if (s.dice != null && s.dice !== s.filas.length) avisos += '<li>«' + esc(s.nombre) + ' (' + s.dice + ')» tiene ' + s.filas.length + ' filas</li>';
    }
    var chips = '<button type="button" class="chip elegible" data-m="" aria-pressed="true">Todos</button>';
    for (var m = 0; m < METODOS.length; m++) chips += '<button type="button" class="chip elegible" data-m="' + METODOS[m] + '" aria-pressed="false"><span class="metodo ' + METODOS[m] + '" style="min-width:0">' + METODOS[m] + '</span></button>';

    zona.innerHTML = '<section class="tarjeta" style="margin-bottom:16px"><div class="rejilla dos" style="align-items:end">' +
      '<div class="campo"><label for="epTexto">Buscar</label><input type="search" id="epTexto" placeholder="ruta, código de error, permiso…"></div>' +
      '<div class="chips" id="epMetodos">' + chips + '</div></div>' +
      '<p class="pequeno suave" style="margin:10px 0 0" id="epCuenta"></p>' +
      (avisos ? '<div class="nota aviso pequeno" style="margin-top:10px"><b>Revisar el documento:</b> el número del título no coincide con las filas.<ul style="margin:4px 0 0">' + avisos + '</ul></div>' : '') +
      '</section><div id="epTablas"></div>';

    var metodo = '';
    function pintar() {
      var t = normal($('#epTexto').value.trim());
      var html = '';
      var n = 0;
      for (var i = 0; i < secciones.length; i++) {
        var filas = '';
        var cuenta = 0;
        for (var j = 0; j < secciones[i].filas.length; j++) {
          var f = secciones[i].filas[j];
          var vale = (!metodo || f.metodo === metodo) && (!t || normal(f.ruta + ' ' + f.que + ' ' + f.permiso + ' ' + f.metodo).indexOf(t) >= 0);
          if (vale) {
            cuenta++;
            filas += '<tr><td><span class="metodo ' + f.metodo + '">' + f.metodo + '</span></td><td><code>' + esc(f.ruta) + '</code></td><td>' + mdLinea(f.que) + '</td><td>' + mdLinea(f.permiso) + '</td></tr>';
          }
        }
        n += cuenta;
        if (cuenta) {
          html += '<section class="tarjeta"><h2>' + esc(secciones[i].nombre) + ' <span class="chip">' + secciones[i].filas.length + '</span></h2>' +
            '<div class="tabla-envoltura"><table class="tabla"><thead><tr><th>Método</th><th>Ruta</th><th>Qué hace</th><th>Permiso</th></tr></thead><tbody>' + filas + '</tbody></table></div></section>';
        }
      }
      $('#epTablas').innerHTML = html || '<div class="tarjeta vacio">Ningún endpoint coincide.</div>';
      $('#epCuenta').textContent = n + ' de ' + todos.length + ' endpoints';
    }
    $('#epTexto').addEventListener('input', pintar);
    $('#epMetodos').addEventListener('click', function (ev) {
      var b = ev.target.closest('[data-m]');
      if (!b) return;
      metodo = b.getAttribute('data-m');
      var botones = $$('[data-m]', this);
      for (var i = 0; i < botones.length; i++) botones[i].setAttribute('aria-pressed', botones[i] === b ? 'true' : 'false');
      pintar();
    });
    pintar();
  }

  function juegoEndpoints(zona, todos) {
    var j = { bien: 0, total: 0, respondida: false, buena: null, opciones: [] };

    function nueva() {
      j.respondida = false;
      var mezcla = barajar(todos);
      j.buena = mezcla[0];
      // Tres opciones más, distintas de la buena (mejor si son del mismo recurso)
      var otras = [];
      var i = 1;
      while (i < mezcla.length && otras.length < 3) {
        if (mezcla[i].seccion === j.buena.seccion && (mezcla[i].metodo + mezcla[i].ruta) !== (j.buena.metodo + j.buena.ruta)) otras.push(mezcla[i]);
        i++;
      }
      i = 1;
      while (i < mezcla.length && otras.length < 3) {
        if (mezcla[i].seccion !== j.buena.seccion) otras.push(mezcla[i]);
        i++;
      }
      j.opciones = barajar([j.buena].concat(otras));
      var html = '';
      for (var k = 0; k < j.opciones.length; k++) {
        html += '<li><button class="opcion foco" data-k="' + k + '"><span class="letra">' + (k + 1) + '</span><span><span class="metodo ' + j.opciones[k].metodo + '">' + j.opciones[k].metodo + '</span> <code>' + esc(j.opciones[k].ruta) + '</code></span></button></li>';
      }
      // Se tapa la ruta si aparece en la descripción
      var que = mdLinea(j.buena.que).split(esc(j.buena.ruta)).join('…');
      zona.innerHTML = '<section class="tarjeta"><div class="contador-test"><span class="chip">' + esc(j.buena.seccion) + '</span><span class="chip">Permiso: ' + mdLinea(j.buena.permiso) + '</span>' +
        '<span class="pequeno suave" style="margin-left:auto">' + j.bien + ' / ' + j.total + ' bien</span></div>' +
        '<p class="pregunta-enunciado">¿Qué endpoint hace esto?</p><p>' + que + '</p><ul class="opciones">' + html + '</ul>' +
        '<div class="pie-pregunta"><span class="pequeno suave">Teclas 1–4 · Enter para otra</span><div class="derecha"><button class="boton" id="otraEp" hidden>Otra</button></div></div></section>';
      $('.opciones', zona).addEventListener('click', function (ev) {
        var b = ev.target.closest('.opcion');
        if (b) responder(parseInt(b.getAttribute('data-k'), 10));
      });
      $('#otraEp').addEventListener('click', nueva);
    }

    function responder(k) {
      if (j.respondida) return;
      j.respondida = true;
      j.total++;
      var ok = j.opciones[k] === j.buena;
      if (ok) { j.bien++; progreso.racha++; } else progreso.racha = 0;
      if (progreso.racha > progreso.mejorRacha) progreso.mejorRacha = progreso.racha;
      guardarProgreso();
      if (ok) ganarXP(5, $$('.opcion', zona)[k]);
      Efectos.sonar(ok ? 'acierto' : 'fallo');
      var botones = $$('.opcion', zona);
      for (var i = 0; i < botones.length; i++) {
        botones[i].disabled = true;
        var o = j.opciones[parseInt(botones[i].getAttribute('data-k'), 10)];
        botones[i].classList.add(o === j.buena ? 'correcta' : (i === k ? 'incorrecta' : 'apagada'));
      }
      $('#otraEp').hidden = false;
      $('#otraEp').focus({ preventScroll: true });
    }

    vista.tecla = function (ev) {
      var n = parseInt(ev.key, 10);
      if (!j.respondida && n >= 1 && n <= j.opciones.length) { ev.preventDefault(); responder(n - 1); }
      else if (ev.key === 'Enter' && j.respondida) { ev.preventDefault(); nueva(); }
    };
    vista.alSalir = function () { if (j.total) anotarHistorial('endpoints', j.bien, j.total); };
    nueva();
  }

  // ---------------------------------------------------------------
  //  Modelo de datos (docs/modelo-datos.md + el script SQL)
  // ---------------------------------------------------------------

  function leerTablaMd(lineas, desde, columnas) {
    var filas = [];
    var i = desde;
    var empezada = false, acabada = false;
    while (i < lineas.length && !acabada) {
      var l = lineas[i];
      if (/^\|/.test(l)) {
        empezada = true;
        var celdas = l.split('|');
        celdas = celdas.slice(1, celdas.length - 1);
        for (var c = 0; c < celdas.length; c++) celdas[c] = celdas[c].trim();
        if (celdas.length >= columnas && !/^-+$/.test(celdas[0])) filas.push(celdas);
      } else if (empezada) {
        acabada = true;
      }
      i++;
    }
    return filas.slice(1); // sin la cabecera
  }

  function bloqueSql(sql, inicio) {
    var lineas = sql.split('\n');
    var ini = -1, i = 0;
    while (i < lineas.length && ini < 0) {
      if (lineas[i].indexOf(inicio + ' ') === 0 || lineas[i].indexOf(inicio + '(') === 0 || lineas[i].trim() === inicio) ini = i;
      i++;
    }
    if (ini < 0) return null;
    var fin = ini, acabado = false;
    var j = ini + 1;
    while (j < lineas.length && !acabado) {
      var t = lineas[j].trim();
      if (t.indexOf(');') === 0 || t === 'GO' || /;\s*$/.test(t)) { acabado = true; fin = t === 'GO' ? j - 1 : j; }
      j++;
    }
    return { primera: ini + 1, texto: lineas.slice(ini, fin + 1).join('\n') };
  }

  RUTAS.modelo = function (params) {
    var SQL = 'database/gestion_proyectos.sql';
    principal.innerHTML = notaSinServidor() + cabecera('Conocer el proyecto', 'Modelo de datos', 'Leído de <code>docs/modelo-datos.md</code> y de <code>' + SQL + '</code>. Pulsa una tabla para ver su <code>CREATE TABLE</code>.',
      '<a class="boton secundario" href="#/codigo?f=' + enc(SQL) + '">Abrir el script</a>') + '<div id="zonaModelo"><p class="suave">Cargando…</p></div>';
    if (SIN_SERVIDOR) { $('#zonaModelo').innerHTML = ''; return; }

    Promise.all([leerArchivo('docs/modelo-datos.md'), leerArchivo(SQL)]).then(function (r) {
      var md = r[0], sql = r[1];
      var zona = $('#zonaModelo');
      if (!zona) return;
      var lineas = md.split('\n');
      var iRel = buscarLinea(lineas, '## Modelo relacional', 0);
      var iDec = buscarLinea(lineas, '## Decisiones de diseño', 0);
      var iVis = buscarLinea(lineas, '### Vistas', 0);
      var tablas = iRel >= 0 ? leerTablaMd(lineas, iRel, 3) : [];
      var decisiones = iDec >= 0 ? leerTablaMd(lineas, iDec, 3) : [];

      // Relaciones del diagrama mermaid
      var card = { '||--o{': '1 : N', '||--|{': '1 : N (al menos 1)', '||--o|': '1 : 0..1', '||--||': '1 : 1' };
      var rel = '';
      for (var i = 0; i < lineas.length; i++) {
        var m = /^\s*(\w+) (\S+) (\w+) : "(.+)"/.exec(lineas[i]);
        if (m) rel += '<li><code>' + m[1] + '</code> <span class="chip">' + esc(card[m[2]] || m[2]) + '</span> <code>' + m[3] + '</code> <span class="suave">· ' + esc(m[4]) + '</span></li>';
      }

      var vistas = '';
      var k = iVis + 1;
      var finVistas = false;
      while (iVis >= 0 && k < lineas.length && !finVistas) {
        if (/^- /.test(lineas[k])) vistas += '<li>' + mdLinea(lineas[k].slice(2)) + '</li>';
        else if (/^#/.test(lineas[k])) finVistas = true;
        k++;
      }

      var tarjetas = '';
      for (var t = 0; t < tablas.length; t++) {
        tarjetas += '<article class="tarjeta plana" data-tabla="' + esc(tablas[t][0]) + '" style="cursor:pointer"><h3><code>' + esc(tablas[t][0]) + '</code></h3>' +
          '<p class="pequeno">' + mdLinea(tablas[t][1]) + '</p><p class="pequeno suave" style="margin:0">' + mdLinea(tablas[t][2]) + '</p></article>';
      }
      var filasDec = '';
      for (var d = 0; d < decisiones.length; d++) filasDec += '<tr><td><b>' + mdLinea(decisiones[d][0]) + '</b></td><td>' + mdLinea(decisiones[d][1]) + '</td><td class="suave">' + mdLinea(decisiones[d][2]) + '</td></tr>';

      zona.innerHTML = '<div class="rejilla dos" style="margin-bottom:16px"><section class="tarjeta"><h2>Relaciones</h2><ul class="lista-check">' + rel + '</ul></section>' +
        '<section class="tarjeta"><h2>Vistas</h2><ul>' + vistas + '</ul><div class="chips"><button class="boton secundario pequeno" data-vista="v_tareas_bloqueadas">Ver v_tareas_bloqueadas</button><button class="boton secundario pequeno" data-vista="v_resumen_proyecto">Ver v_resumen_proyecto</button></div></section></div>' +
        '<section class="tarjeta" style="margin-bottom:16px"><h2>Las ' + tablas.length + ' tablas</h2><div id="sqlTabla"></div><div class="rejilla tres" style="margin-top:12px">' + tarjetas + '</div></section>' +
        '<section class="tarjeta"><h2>Decisiones de diseño</h2><div class="tabla-envoltura"><table class="tabla"><thead><tr><th>Tema</th><th>Decisión</th><th>Por qué</th></tr></thead><tbody>' + filasDec + '</tbody></table></div></section>';

      function enseñar(inicio, nombre) {
        var b = bloqueSql(sql, inicio);
        var caja = $('#sqlTabla');
        if (!b) { caja.innerHTML = '<div class="nota mal">No se encuentra <code>' + esc(inicio) + '</code> en el script.</div>'; return; }
        caja.innerHTML = '<div class="visor-cabecera"><span class="ruta">' + esc(nombre) + '</span><div class="acciones"><a class="boton fantasma pequeno" href="#/codigo?f=' + enc(SQL) + '&l=' + b.primera + '">Abrir en el script (línea ' + b.primera + ')</a>' +
          '<a class="boton fantasma pequeno" href="#/preguntas?q=' + enc(nombre) + '">Preguntas</a></div></div>' +
          '<div class="bloque-codigo corto">' + Resaltado.resaltar(b.texto, { ruta: SQL, primeraLinea: b.primera }) + '</div>';
        caja.scrollIntoView({ block: 'nearest', behavior: 'smooth' });
      }
      zona.addEventListener('click', function (ev) {
        var art = ev.target.closest('[data-tabla]');
        var v = ev.target.closest('[data-vista]');
        if (art) enseñar('CREATE TABLE ' + art.getAttribute('data-tabla'), art.getAttribute('data-tabla'));
        if (v) enseñar('CREATE VIEW ' + v.getAttribute('data-vista'), v.getAttribute('data-vista'));
      });
      if (params.t) enseñar('CREATE TABLE ' + params.t, params.t);
    }).catch(function () { $('#zonaModelo').innerHTML = '<div class="nota mal">No se ha podido leer el modelo de datos.</div>'; });
  };

  // ---------------------------------------------------------------
  //  Glosario
  // ---------------------------------------------------------------

  RUTAS.glosario = function (params) {
    var opcionesArea = '<option value="">Todos los ámbitos</option>';
    for (var k = 0; k < AREAS.length; k++) opcionesArea += '<option value="' + AREAS[k].id + '">' + esc(AREAS[k].nombre) + '</option>';
    principal.innerHTML = cabecera('Conocer el proyecto', 'Glosario', GLOSARIO.length + ' términos que pueden salir en la mesa.', '<a class="boton secundario" href="#/tarjetas?de=glosario">Repasar como tarjetas</a>') +
      '<section class="tarjeta" style="margin-bottom:16px"><div class="rejilla dos"><div class="campo"><label for="gTexto">Buscar</label><input type="search" id="gTexto" value="' + esc(params.q || '') + '"></div>' +
      '<div class="campo"><label for="gArea">Ámbito</label><select id="gArea">' + opcionesArea + '</select></div></div></section><div class="glosario" id="gLista"></div>';

    function pintar() {
      var t = normal($('#gTexto').value.trim());
      var area = $('#gArea').value;
      var lista = GLOSARIO.slice().sort(function (a, b) { return a.t.localeCompare(b.t, 'es'); });
      var html = '';
      for (var i = 0; i < lista.length; i++) {
        var g = lista[i];
        if ((!area || g.area === area) && (!t || normal(g.t + ' ' + g.d).indexOf(t) >= 0)) {
          html += '<article class="tarjeta termino"><h3>' + esc(g.t) + ' ' + chipArea(g.area) + '</h3><p style="margin:0">' + esc(g.d) + '</p></article>';
        }
      }
      $('#gLista').innerHTML = html || '<div class="tarjeta vacio">Ningún término.</div>';
    }
    $('#gTexto').addEventListener('input', pintar);
    $('#gArea').addEventListener('change', pintar);
    pintar();
  };

  // ---------------------------------------------------------------
  //  Guion de presentación
  // ---------------------------------------------------------------

  RUTAS.guion = function (params) {
    var G = window.GUION || {};
    var cual = params.p || 'publica';
    principal.innerHTML = cabecera('Presentar', 'Guion de presentación', 'Ensaya con el cronómetro: el paso en el que deberías estar se ilumina.') +
      '<div class="nota aviso" style="margin-bottom:16px"><b>Propuesta.</b> Las duraciones y el reparto no salen en los enunciados: ajustadlos cuando los profesores digan el formato.</div>' +
      '<div class="pestanas" role="tablist"><button role="tab" data-p="publica" aria-selected="' + (cual === 'publica') + '">Pública</button>' +
      '<button role="tab" data-p="tecnica" aria-selected="' + (cual === 'tecnica') + '">Técnica</button>' +
      '<button role="tab" data-p="demo" aria-selected="' + (cual === 'demo') + '">Lista para la demo</button></div><div id="zonaGuion"></div>';
    $('.pestanas').addEventListener('click', function (ev) {
      var b = ev.target.closest('button[data-p]');
      if (b) location.hash = '#/guion?p=' + b.getAttribute('data-p');
    });
    var zona = $('#zonaGuion');

    if (cual === 'demo') {
      var hechos = leerLocal('proyectada.demo', {});
      var items = '';
      var lista = G.demo || [];
      for (var i = 0; i < lista.length; i++) items += '<li><label><input type="checkbox" data-i="' + i + '"' + (hechos[i] ? ' checked' : '') + '> <span>' + esc(lista[i]) + '</span></label></li>';
      zona.innerHTML = '<section class="tarjeta"><h2>Antes de empezar la demo</h2><ul class="lista-check">' + items + '</ul>' +
        '<p style="margin-top:14px"><button class="boton secundario pequeno" id="limpiarDemo">Desmarcar todo</button></p></section>';
      zona.addEventListener('change', function (ev) {
        var c = ev.target.closest('input[data-i]');
        if (!c) return;
        hechos[c.getAttribute('data-i')] = c.checked;
        guardarLocal('proyectada.demo', hechos);
      });
      $('#limpiarDemo').addEventListener('click', function () { guardarLocal('proyectada.demo', {}); navegar(); });
      return;
    }

    var g = G[cual];
    if (!g) { zona.innerHTML = '<div class="tarjeta vacio">No hay guion.</div>'; return; }
    var pasos = '';
    for (var p = 0; p < g.pasos.length; p++) {
      var s = g.pasos[p];
      var puntos = '';
      for (var q = 0; q < s.puntos.length; q++) puntos += '<li>' + esc(s.puntos[q]) + '</li>';
      pasos += '<li class="paso"><span class="minuto">' + String(s.min).replace('.', ',') + '′</span><div class="tarjeta" data-paso="' + p + '">' +
        '<h3 style="display:flex;gap:8px;flex-wrap:wrap;align-items:center">' + esc(s.titulo) + ' <span class="chip">' + esc(s.quien) + '</span><span class="chip">' + String(s.dur).replace('.', ',') + ' min</span></h3>' +
        '<ul>' + puntos + '</ul>' + (s.frase ? '<div class="frase">«' + esc(s.frase) + '»</div>' : '') + '</div></li>';
    }
    zona.innerHTML = '<section class="tarjeta" style="margin-bottom:16px"><h2>' + esc(g.titulo) + ' · ' + g.minutos + ' min</h2><p class="suave">' + esc(g.resumen) + '</p>' +
      '<div class="cronometro"><span class="tiempo" id="tiempo">0:00</span><span class="suave" id="vasPor"></span>' +
      '<button class="boton" id="crono">Empezar ensayo</button><button class="boton secundario" id="reiniciarCrono">Reiniciar</button></div>' +
      '<div class="barra-progreso" style="margin-top:12px"><span id="barraCrono" style="width:0%"></span></div></section>' +
      '<ol class="linea-tiempo">' + pasos + '</ol>';

    var seg = 0, reloj = null, ultimoPaso = -1;
    function pintarCrono() {
      $('#tiempo').textContent = mmss(seg);
      $('#tiempo').style.color = seg > g.minutos * 60 ? 'var(--mal)' : '';
      $('#barraCrono').style.width = Math.min(100, seg * 100 / (g.minutos * 60)) + '%';
      var actual = -1;
      for (var i = 0; i < g.pasos.length; i++) {
        var ini = g.pasos[i].min * 60, fin = (g.pasos[i].min + g.pasos[i].dur) * 60;
        var el = $('[data-paso="' + i + '"]');
        var es = seg > 0 && seg >= ini && seg < fin;
        if (es) actual = i;
        el.style.borderColor = es ? 'var(--primario)' : '';
        el.style.boxShadow = es ? '0 0 0 3px color-mix(in srgb, var(--primario) 25%, transparent)' : '';
      }
      $('#vasPor').textContent = actual >= 0 ? 'Ahora: ' + g.pasos[actual].titulo + ' (' + g.pasos[actual].quien + ')' : (seg > g.minutos * 60 ? 'Te has pasado de tiempo' : '');
      // Al entrar en un paso nuevo, se lleva a la vista
      if (actual >= 0 && actual !== ultimoPaso) $('[data-paso="' + actual + '"]').scrollIntoView({ block: 'center', behavior: 'smooth' });
      ultimoPaso = actual;
    }
    $('#crono').addEventListener('click', function () {
      if (reloj) { clearInterval(reloj); reloj = null; this.textContent = 'Seguir'; }
      else {
        reloj = intervalo(function () { seg++; pintarCrono(); }, 1000);
        this.textContent = 'Pausar';
      }
    });
    $('#reiniciarCrono').addEventListener('click', function () {
      if (reloj) { clearInterval(reloj); reloj = null; }
      seg = 0;
      ultimoPaso = -1;
      $('#crono').textContent = 'Empezar ensayo';
      pintarCrono();
    });
  };

  // ---------------------------------------------------------------
  //  Frases y puntos débiles
  // ---------------------------------------------------------------

  RUTAS.defensa = function () {
    var frases = '';
    var D = window.DEFENSA || [];
    for (var i = 0; i < D.length; i++) frases += '<article class="tarjeta plana"><h3>' + esc(D[i].tema) + '</h3><div class="frase" style="margin-top:0">«' + esc(D[i].frase) + '»</div></article>';
    var debiles = '';
    var P = window.PUNTOS_DEBILES || [];
    for (var j = 0; j < P.length; j++) debiles += '<article class="tarjeta plana"><h3>' + esc(P[j].tema) + '</h3><p style="margin:0">' + esc(P[j].resp) + '</p></article>';
    var trampas = '';
    for (var k = 0; k < ABIERTAS.length; k++) {
      if (ABIERTAS[k].trampa) {
        trampas += '<details class="tarjeta plana"><summary style="cursor:pointer"><b>' + esc(ABIERTAS[k].p) + '</b></summary><div style="margin-top:10px">' + ABIERTAS[k].resp + enlacesRefs(ABIERTAS[k]) +
          '<p><a class="boton pequeno" href="#/mesa?id=' + ABIERTAS[k].id + '">Practicarla con reloj</a></p></div></details>';
      }
    }
    principal.innerHTML = cabecera('Presentar', 'Frases y puntos débiles', 'Lo que es distinto de clase, con la frase para defenderlo, y los puntos flojos con una respuesta honesta y la mejora.') +
      '<h2>Frases para defender lo que no es como en clase</h2><div class="rejilla dos" style="margin-bottom:24px">' + frases + '</div>' +
      '<h2>Puntos débiles</h2><div class="rejilla dos" style="margin-bottom:24px">' + debiles + '</div>' +
      '<h2>Preguntas con truco</h2><div class="rejilla" style="gap:10px">' + (trampas || '<p class="suave">No hay.</p>') + '</div>';
  };

  // ---------------------------------------------------------------
  //  Mi progreso
  // ---------------------------------------------------------------

  RUTAS.progreso = function () {
    var g = dominioArea(null);
    var bien = 0, mal = 0, marcadas = 0;
    for (var id in progreso.p) {
      bien += progreso.p[id].ok || 0;
      mal += progreso.p[id].ko || 0;
      if (progreso.p[id].marca) marcadas++;
    }
    var sabidas = 0, repasar = 0;
    for (var f in progreso.f) { if (progreso.f[f] === 'sabida') sabidas++; else repasar++; }
    var abiertasHechas = Object.keys(progreso.a).length;
    var abiertasBien = 0;
    for (var a in progreso.a) if (progreso.a[a].nota === 2) abiertasBien++;
    var pctAcierto = bien + mal ? Math.round(bien * 100 / (bien + mal)) : 0;

    var filas = '';
    for (var k = 0; k < AREAS.length; k++) {
      var d = dominioArea(AREAS[k].id);
      filas += '<div class="area-fila"><span class="punto" style="background:' + AREAS[k].color + '"></span><span><b>' + esc(AREAS[k].nombre) + '</b> <span class="pequeno suave">· ' + d.hechas + ' hechas</span>' +
        '<span class="barra-progreso"><span style="width:' + d.pct + '%;background:' + AREAS[k].color + '"></span></span></span><span class="pequeno">' + d.pct + '%</span></div>';
    }

    var hist = '';
    var nombres = { test: 'Test', mesa: 'Mesa', endpoints: 'Endpoints' };
    for (var h = progreso.hist.length - 1; h >= 0 && h >= progreso.hist.length - 20; h--) {
      var e = progreso.hist[h];
      var pct = e.total ? Math.round(e.ok * 100 / e.total) : 0;
      hist += '<tr><td>' + fechaHora(e.f) + '</td><td>' + (nombres[e.modo] || e.modo) + '</td><td>' + e.ok + ' / ' + e.total + '</td><td><span class="barra-progreso" style="display:block;min-width:80px"><span style="width:' + pct + '%"></span></span></td></tr>';
    }

    function dato(valor, texto) { return '<div class="tarjeta"><div style="font:800 1.8rem var(--fuente-titulo)">' + valor + '</div><div class="suave pequeno">' + texto + '</div></div>'; }

    principal.innerHTML = cabecera('Seguimiento', 'Mi progreso', 'Se guarda solo en este navegador. Exporta el archivo para pasarlo a otro ordenador.',
      '<button class="boton secundario" id="exportar">Exportar</button><label class="boton secundario" style="cursor:pointer">Importar<input type="file" id="importar" accept="application/json,.json" hidden></label><button class="boton mal" id="reiniciar">Reiniciar</button>') +
      '<div class="rejilla cuatro" style="margin-bottom:16px">' +
      '<div class="tarjeta" style="display:flex;gap:14px;align-items:center"><div class="anillo" style="--valor:' + g.pct + '" data-texto="' + g.pct + '%"></div><div class="suave pequeno">' + g.bien + ' de ' + g.total + ' preguntas de test dominadas</div></div>' +
      dato(pctAcierto + '%', (bien + mal) + ' respuestas · ' + bien + ' bien') +
      dato(progreso.mejorRacha, 'mejor racha (ahora ' + progreso.racha + ')') +
      dato(abiertasBien + ' / ' + abiertasHechas, 'abiertas bien de las practicadas') +
      dato(sabidas, 'tarjetas sabidas · ' + repasar + ' por repasar') +
      dato(marcadas, '<a href="#/test?marcadas=1">preguntas marcadas ☆</a>') +
      '</div>' +
      '<div class="rejilla dos"><section class="tarjeta"><h2>Por ámbito</h2>' + filas + '</section>' +
      '<section class="tarjeta"><h2>Últimas sesiones</h2>' + (hist ? '<div class="tabla-envoltura"><table class="tabla"><thead><tr><th>Cuándo</th><th>Modo</th><th>Bien</th><th></th></tr></thead><tbody>' + hist + '</tbody></table></div>' : '<p class="suave">Todavía no has terminado ningún test ni simulacro.</p>') + '</section></div>';

    $('#exportar').addEventListener('click', function () {
      var blob = new Blob([JSON.stringify(progreso, null, 2)], { type: 'application/json' });
      var a = document.createElement('a');
      a.href = URL.createObjectURL(blob);
      a.download = 'proyectada-progreso-' + fechaHoy() + '.json';
      document.body.appendChild(a);
      a.click();
      a.remove();
      setTimeout(function () { URL.revokeObjectURL(a.href); }, 1000);
    });
    $('#importar').addEventListener('change', function () {
      var archivo = this.files[0];
      if (!archivo) return;
      var lector = new FileReader();
      lector.onload = function () {
        try {
          var d = JSON.parse(lector.result);
          if (!d || typeof d.p !== 'object') throw new Error('formato');
          guardarLocal(CLAVE_PROGRESO, d);
          progreso = cargarProgreso();
          pintarRacha();
          aviso('Progreso importado', 'ok');
          navegar();
        } catch (e) { aviso('El archivo no es un progreso válido', 'mal'); }
      };
      lector.readAsText(archivo);
    });
    // Sin confirm(): el primer clic pide confirmación en el propio botón
    var confirmando = false;
    $('#reiniciar').addEventListener('click', function () {
      if (!confirmando) {
        confirmando = true;
        this.textContent = '¿Seguro? Pulsa otra vez';
        var boton = this;
        setTimeout(function () { confirmando = false; boton.textContent = 'Reiniciar'; }, 4000);
        return;
      }
      progreso = progresoVacio();
      guardarProgreso();
      aviso('Progreso borrado');
      navegar();
    });
  };

  // ---------------------------------------------------------------
  //  Cambios y revisión
  // ---------------------------------------------------------------

  // Todas las referencias de las preguntas: { q, a, b, tipo }
  function todasLasReferencias() {
    var refs = [];
    for (var id in PREG) {
      var q = PREG[id];
      var r = q.r || [];
      for (var i = 0; i < r.length; i++) if (r[i].a) refs.push({ q: q, a: r[i].a, b: r[i].b || '', tipo: 'r' });
      if (q.frag) {
        refs.push({ q: q, a: q.frag.a, b: q.frag.desde, tipo: 'desde' });
        if (q.frag.hasta) refs.push({ q: q, a: q.frag.a, b: q.frag.hasta, tipo: 'hasta' });
      }
    }
    var arch = Object.keys(window.ARCHIVOS || {});
    for (var j = 0; j < arch.length; j++) refs.push({ q: null, a: arch[j], b: '', tipo: 'archivo' });
    return refs;
  }

  RUTAS.cambios = function () {
    principal.innerHTML = notaSinServidor() + cabecera('Seguimiento', 'Cambios y revisión', 'Los últimos commits del repositorio y qué preguntas tocan los archivos cambiados. «Comprobar referencias» busca cada texto citado en el código actual.',
      '<button class="boton" id="comprobar">Comprobar referencias</button>') +
      '<div id="resultadoRefs"></div><div id="zonaCambios"><p class="suave">Cargando commits…</p></div>';

    $('#comprobar').addEventListener('click', comprobarReferencias);
    if (SIN_SERVIDOR) { $('#zonaCambios').innerHTML = ''; return; }

    pedirJson('/api/cambios').then(function (d) {
      var zona = $('#zonaCambios');
      if (!zona) return;
      var commits = d.commits ? (Array.isArray(d.commits) ? d.commits : [d.commits]) : [];
      var html = '';
      for (var i = 0; i < commits.length; i++) {
        var c = commits[i];
        var archivos = c.archivos ? (Array.isArray(c.archivos) ? c.archivos : [c.archivos]) : [];
        var lista = '';
        var afectadas = 0;
        for (var j = 0; j < archivos.length; j++) {
          var n = preguntasDeArchivo(archivos[j]).length;
          afectadas += n;
          lista += '<li><a href="#/codigo?f=' + enc(archivos[j]) + '"><code>' + esc(archivos[j]) + '</code></a>' +
            (n ? ' · <a class="pequeno" href="#/preguntas?archivo=' + enc(archivos[j]) + '">' + n + ' pregunta' + (n > 1 ? 's' : '') + '</a>' : '') + '</li>';
        }
        html += '<details class="tarjeta plana"' + (i === 0 ? ' open' : '') + '><summary style="cursor:pointer;list-style:none"><div class="chips" style="margin-bottom:4px"><span class="chip"><code>' + esc(c.hash) + '</code></span><span class="chip">' + esc(c.fecha) + '</span><span class="chip">' + esc(c.autor) + '</span>' +
          '<span class="chip">' + archivos.length + ' archivos</span>' + (afectadas ? '<span class="chip" style="color:var(--ambar)">' + afectadas + ' preguntas a revisar</span>' : '') + '</div><b style="overflow-wrap:anywhere">' + esc(c.mensaje) + '</b></summary>' +
          '<ul class="pequeno" style="margin-top:10px">' + lista + '</ul></details>';
      }
      zona.innerHTML = '<h2>Últimos commits <span class="chip">rama ' + esc(d.rama || '?') + '</span></h2><div class="rejilla" style="gap:10px">' + (html || '<p class="suave">No hay commits.</p>') + '</div>';
    }).catch(function () { $('#zonaCambios').innerHTML = '<div class="nota mal">No se ha podido leer el historial de Git.</div>'; });
  };

  function comprobarReferencias() {
    var caja = $('#resultadoRefs');
    if (SIN_SERVIDOR) { caja.innerHTML = '<div class="nota aviso" style="margin-bottom:16px">Hace falta el servidor para leer el código.</div>'; return; }
    var refs = todasLasReferencias();
    var rutas = [];
    for (var i = 0; i < refs.length; i++) if (rutas.indexOf(refs[i].a) < 0) rutas.push(refs[i].a);
    caja.innerHTML = '<div class="nota info" style="margin-bottom:16px">Comprobando ' + refs.length + ' referencias en ' + rutas.length + ' archivos…</div>';

    var textos = {};
    var promesas = [];
    for (var j = 0; j < rutas.length; j++) {
      (function (ruta) {
        promesas.push(leerArchivo(ruta).then(function (t) { textos[ruta] = t; }).catch(function () { textos[ruta] = null; }));
      })(rutas[j]);
    }
    Promise.all(promesas).then(function () {
      var fallos = [];
      for (var k = 0; k < refs.length; k++) {
        var r = refs[k];
        var t = textos[r.a];
        var motivo = '';
        if (t == null) motivo = 'el archivo no existe o no se puede abrir';
        else if (r.b && t.indexOf(r.b) < 0) motivo = 'no aparece el texto «' + r.b + '»';
        if (motivo) fallos.push({ r: r, motivo: motivo });
      }
      var html;
      if (fallos.length === 0) {
        html = '<div class="nota info" style="margin-bottom:16px;border-left:4px solid var(--ok)"><b>Todo bien:</b> las ' + refs.length + ' referencias de ' + rutas.length + ' archivos siguen existiendo en el código.</div>';
      } else {
        var lista = '';
        for (var m = 0; m < fallos.length; m++) {
          var f = fallos[m];
          lista += '<li class="mal"><b>' + (f.r.q ? esc(f.r.q.id) : 'archivos.js') + '</b> · <code>' + esc(f.r.a) + '</code> · ' + esc(f.motivo) +
            (f.r.q ? ' · <a href="#/preguntas?id=' + f.r.q.id + '">ver pregunta</a>' : '') + '</li>';
        }
        html = '<section class="tarjeta" style="margin-bottom:16px"><h2 style="color:var(--mal)">' + fallos.length + ' referencia' + (fallos.length > 1 ? 's' : '') + ' rota' + (fallos.length > 1 ? 's' : '') + ' de ' + refs.length + '</h2>' +
          '<p class="suave pequeno">El código ha cambiado: actualiza el texto <code>b</code> (o <code>desde</code> / <code>hasta</code>) de la pregunta en <code>estudio/js/datos/</code>.</p><ul class="lista-repaso">' + lista + '</ul></section>';
      }
      var caja2 = $('#resultadoRefs');
      if (caja2) caja2.innerHTML = html;
      window.__resultadoReferencias = { total: refs.length, archivos: rutas.length, fallos: fallos.length };
    });
  }

  // ---------------------------------------------------------------
  //  Paleta Ctrl+K
  // ---------------------------------------------------------------

  var paleta = document.getElementById('paleta');
  var paletaTexto = document.getElementById('paletaTexto');
  var paletaLista = document.getElementById('paletaLista');
  var paletaSel = 0;
  var paletaItems = [];

  function elementosPaleta() {
    var items = [];
    var enlaces = $$('#menu a');
    for (var i = 0; i < enlaces.length; i++) items.push({ tipo: 'Pantalla', texto: enlaces[i].lastChild.textContent.trim(), href: enlaces[i].getAttribute('href') });
    for (var id in PREG) items.push({ tipo: PREG[id].tipo === 'abierta' ? 'Abierta' : 'Pregunta', texto: sinEtiquetas(PREG[id].p), href: '#/preguntas?id=' + id });
    for (var g = 0; g < GLOSARIO.length; g++) items.push({ tipo: 'Glosario', texto: GLOSARIO[g].t, href: '#/glosario?q=' + enc(GLOSARIO[g].t) });
    if (listaArchivos) for (var f = 0; f < listaArchivos.length; f++) items.push({ tipo: 'Archivo', texto: listaArchivos[f].ruta, href: '#/codigo?f=' + enc(listaArchivos[f].ruta) });
    return items;
  }

  function filtrarPaleta() {
    var t = normal(paletaTexto.value.trim());
    var todos = elementosPaleta();
    paletaItems = [];
    for (var i = 0; i < todos.length && paletaItems.length < 40; i++) {
      if (!t || normal(todos[i].texto + ' ' + todos[i].tipo).indexOf(t) >= 0) {
        if (t || todos[i].tipo === 'Pantalla') paletaItems.push(todos[i]);
      }
    }
    paletaSel = 0;
    pintarPaleta();
  }

  function pintarPaleta() {
    var html = '';
    for (var i = 0; i < paletaItems.length; i++) {
      html += '<li role="option"' + (i === paletaSel ? ' class="activo" aria-selected="true"' : '') + '><a href="' + esc(paletaItems[i].href) + '"><span class="tipo">' + paletaItems[i].tipo + '</span><span class="texto">' + esc(paletaItems[i].texto) + '</span></a></li>';
    }
    paletaLista.innerHTML = html || '<li class="suave" style="padding:12px">Nada coincide.</li>';
    var activo = $('li.activo', paletaLista);
    if (activo) activo.scrollIntoView({ block: 'nearest' });
  }

  function abrirPaleta() {
    if (paleta.open) return;
    if (!listaArchivos && !SIN_SERVIDOR) listarArchivos().then(function () { if (paleta.open) filtrarPaleta(); }).catch(function () { });
    paletaTexto.value = '';
    filtrarPaleta();
    paleta.showModal();
    paletaTexto.focus();
  }

  paletaTexto.addEventListener('input', filtrarPaleta);
  paletaTexto.addEventListener('keydown', function (ev) {
    switch (ev.key) {
      case 'ArrowDown':
        ev.preventDefault();
        paletaSel = Math.min(paletaItems.length - 1, paletaSel + 1);
        pintarPaleta();
        break;
      case 'ArrowUp':
        ev.preventDefault();
        paletaSel = Math.max(0, paletaSel - 1);
        pintarPaleta();
        break;
      case 'Enter':
        ev.preventDefault();
        if (paletaItems[paletaSel]) { paleta.close(); location.hash = paletaItems[paletaSel].href; }
        break;
    }
  });
  paletaLista.addEventListener('click', function (ev) { if (ev.target.closest('a')) paleta.close(); });
  paleta.addEventListener('click', function (ev) { if (ev.target === paleta) paleta.close(); });
  document.getElementById('abrirPaleta').addEventListener('click', abrirPaleta);

  // ---------------------------------------------------------------
  //  Menú móvil, tema y teclado
  // ---------------------------------------------------------------

  var lateral = document.getElementById('lateral');
  var velo = document.getElementById('velo');

  function cerrarMenuMovil() { lateral.classList.remove('abierto'); velo.hidden = true; }
  function abrirMenuMovil() {
    lateral.classList.add('abierto');
    velo.hidden = false;
  }
  document.getElementById('abrirMenu').addEventListener('click', abrirMenuMovil);
  document.getElementById('abrirMenuInferior').addEventListener('click', abrirMenuMovil);
  velo.addEventListener('click', cerrarMenuMovil);

  // Sonido: empieza apagado; el botón lo enciende y lo recuerda
  var botonSonido = document.getElementById('cambiarSonido');
  function pintarSonido() {
    var si = Efectos.sonidoActivo();
    botonSonido.setAttribute('aria-pressed', si);
    botonSonido.innerHTML = Efectos.icono(si ? 'sonido' : 'silencio');
    botonSonido.title = si ? 'Sonido activado' : 'Sonido desactivado';
  }
  botonSonido.addEventListener('click', function () {
    Efectos.activarSonido(!Efectos.sonidoActivo());
    pintarSonido();
    aviso(Efectos.sonidoActivo() ? 'Sonido activado' : 'Sonido desactivado');
  });
  pintarSonido();

  document.getElementById('cambiarTema').addEventListener('click', function () {
    var actual = document.documentElement.getAttribute('data-theme');
    if (!actual) actual = window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
    var nuevo = actual === 'dark' ? 'light' : 'dark';
    document.documentElement.setAttribute('data-theme', nuevo);
    try { localStorage.setItem('proyectada.tema', nuevo); } catch (e) { }
  });

  document.addEventListener('keydown', function (ev) {
    if ((ev.ctrlKey || ev.metaKey) && (ev.key === 'k' || ev.key === 'K')) { ev.preventDefault(); abrirPaleta(); return; }
    if (ev.key === 'Escape') cerrarMenuMovil();
    if (paleta.open) return;
    var escribiendo = ev.target.closest && ev.target.closest('input, textarea, select, [contenteditable]');
    if (escribiendo || ev.ctrlKey || ev.altKey || ev.metaKey) return;
    // Enter sobre un botón o enlace con el foco ya lo gestiona el navegador
    if (ev.key === 'Enter' && ev.target.closest('button, a')) return;
    if (vista.tecla) vista.tecla(ev);
  });

  // Al cambiar de ruta se avisa a la vista que se va (por ejemplo, el juego de endpoints guarda su sesión)
  window.addEventListener('hashchange', function () {
    if (vista.alSalir) { var f = vista.alSalir; vista.alSalir = null; f(); }
    navegar();
  });

  // ---------------------------------------------------------------
  //  Arranque
  // ---------------------------------------------------------------

  comprobarServidor();
  pintarRacha();
  pintarCapsula();
  if (!location.hash || location.hash.indexOf('#/') !== 0) history.replaceState(null, '', '#/inicio');
  navegar();
})();
