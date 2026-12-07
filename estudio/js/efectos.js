// =====================================================================
//  Efectos visuales y de sonido de la web de estudio (sin librerías).
//    Efectos.sonar('acierto' | 'fallo' | 'nivel' | 'tic' | 'giro')
//    Efectos.confeti()             lluvia de confeti con los colores de la marca
//    Efectos.flotar(texto, elem)   «+10 XP» que sube desde un elemento
//    Efectos.contar(elem, hasta)   número que sube poco a poco
//    Efectos.icono(nombre)         <svg> del sprite de index.html
//  Respeta «reducir movimiento» del sistema y el sonido empieza apagado.
// =====================================================================
(function () {
  'use strict';

  var COLORES = ['#3D5AFE', '#FFB547', '#8B5CF6', '#22C55E', '#F4F5FA', '#7088FF'];
  var quieto = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  function icono(nombre, clase) {
    return '<svg class="ic' + (clase ? ' ' + clase : '') + '" aria-hidden="true"><use href="#i-' + nombre + '"/></svg>';
  }

  // ---------- Sonido (Web Audio, sin archivos) ----------

  var contexto = null;
  var sonidoActivo = false;
  try { sonidoActivo = localStorage.getItem('proyectada.sonido') === '1'; } catch (e) { }

  function ctx() {
    if (!contexto) {
      var Clase = window.AudioContext || window.webkitAudioContext;
      if (Clase) contexto = new Clase();
    }
    if (contexto && contexto.state === 'suspended') contexto.resume();
    return contexto;
  }

  // Una nota: frecuencia, cuándo empieza (s), cuánto dura (s), tipo de onda y volumen
  function nota(f, inicio, dura, tipo, vol) {
    var c = ctx();
    if (!c) return;
    var t = c.currentTime + inicio;
    var osc = c.createOscillator();
    var gan = c.createGain();
    osc.type = tipo || 'sine';
    osc.frequency.setValueAtTime(f, t);
    gan.gain.setValueAtTime(0.0001, t);
    gan.gain.exponentialRampToValueAtTime(vol || 0.12, t + 0.012);
    gan.gain.exponentialRampToValueAtTime(0.0001, t + dura);
    osc.connect(gan);
    gan.connect(c.destination);
    osc.start(t);
    osc.stop(t + dura + 0.05);
  }

  function sonar(tipo) {
    if (!sonidoActivo) return;
    switch (tipo) {
      case 'acierto':
        nota(659.25, 0, 0.16, 'sine', 0.11);
        nota(987.77, 0.08, 0.26, 'sine', 0.1);
        break;
      case 'combo':
        nota(783.99, 0, 0.12, 'triangle', 0.1);
        nota(987.77, 0.07, 0.12, 'triangle', 0.1);
        nota(1318.5, 0.14, 0.3, 'triangle', 0.09);
        break;
      case 'fallo':
        nota(196, 0, 0.22, 'triangle', 0.12);
        nota(155.56, 0.11, 0.3, 'triangle', 0.1);
        break;
      case 'nivel':
        var notas = [523.25, 659.25, 783.99, 1046.5, 1318.5];
        for (var i = 0; i < notas.length; i++) nota(notas[i], i * 0.09, 0.35, 'triangle', 0.09);
        break;
      case 'tic':
        nota(1200, 0, 0.04, 'square', 0.03);
        break;
      case 'giro':
        nota(420, 0, 0.08, 'sine', 0.05);
        nota(620, 0.04, 0.1, 'sine', 0.04);
        break;
    }
  }

  function activarSonido(si) {
    sonidoActivo = !!si;
    try { localStorage.setItem('proyectada.sonido', si ? '1' : '0'); } catch (e) { }
    if (si) { ctx(); sonar('acierto'); }
  }

  // ---------- Confeti ----------

  function confeti(cantidad) {
    if (quieto) return;
    var lienzo = document.createElement('canvas');
    lienzo.className = 'lienzo-confeti';
    var ancho = lienzo.width = window.innerWidth * (window.devicePixelRatio || 1);
    var alto = lienzo.height = window.innerHeight * (window.devicePixelRatio || 1);
    document.body.appendChild(lienzo);
    var g = lienzo.getContext('2d');
    var escala = window.devicePixelRatio || 1;
    var piezas = [];
    var n = cantidad || 160;
    for (var i = 0; i < n; i++) {
      var desdeIzquierda = i % 2 === 0;
      piezas.push({
        x: desdeIzquierda ? ancho * 0.1 : ancho * 0.9,
        y: alto * 0.75,
        vx: (desdeIzquierda ? 1 : -1) * (4 + Math.random() * 9) * escala,
        vy: -(11 + Math.random() * 12) * escala,
        r: Math.random() * Math.PI,
        vr: (Math.random() - 0.5) * 0.4,
        w: (6 + Math.random() * 7) * escala,
        h: (3 + Math.random() * 5) * escala,
        color: COLORES[i % COLORES.length]
      });
    }
    var inicio = performance.now();
    function paso(ahora) {
      var t = ahora - inicio;
      g.clearRect(0, 0, ancho, alto);
      for (var i = 0; i < piezas.length; i++) {
        var p = piezas[i];
        p.vy += 0.35 * escala;
        p.vx *= 0.99;
        p.x += p.vx;
        p.y += p.vy;
        p.r += p.vr;
        g.save();
        g.globalAlpha = Math.max(0, 1 - t / 2600);
        g.translate(p.x, p.y);
        g.rotate(p.r);
        g.fillStyle = p.color;
        g.fillRect(-p.w / 2, -p.h / 2, p.w, p.h * Math.abs(Math.cos(p.r * 2)) + 1);
        g.restore();
      }
      if (t < 2700) requestAnimationFrame(paso); else lienzo.remove();
    }
    requestAnimationFrame(paso);
  }

  // ---------- «+10 XP» que flota ----------

  function flotar(texto, elemento, clase) {
    if (!elemento) return;
    var r = elemento.getBoundingClientRect();
    var span = document.createElement('span');
    span.className = 'flota' + (clase ? ' ' + clase : '');
    span.textContent = texto;
    span.style.left = (r.left + r.width * 0.82) + 'px';
    span.style.top = (r.top + r.height / 2) + 'px';
    document.body.appendChild(span);
    setTimeout(function () { span.remove(); }, 1300);
  }

  // ---------- Contador animado ----------

  function contar(elemento, hasta, ms, sufijo) {
    if (!elemento) return;
    var fin = Number(hasta) || 0;
    var s = sufijo || '';
    if (quieto || fin === 0) { elemento.textContent = fin.toLocaleString('es-ES') + s; return; }
    var dura = ms || 900;
    var inicio = performance.now();
    function paso(ahora) {
      var p = Math.min(1, (ahora - inicio) / dura);
      var suave = 1 - Math.pow(1 - p, 3);
      elemento.textContent = Math.round(fin * suave).toLocaleString('es-ES') + s;
      if (p < 1) requestAnimationFrame(paso);
    }
    requestAnimationFrame(paso);
  }

  // ---------- Foco que sigue al ratón (bordes que se iluminan) ----------

  document.addEventListener('pointermove', function (ev) {
    var el = ev.target.closest && ev.target.closest('.foco');
    if (!el) return;
    var r = el.getBoundingClientRect();
    el.style.setProperty('--mx', (ev.clientX - r.left) + 'px');
    el.style.setProperty('--my', (ev.clientY - r.top) + 'px');
  }, { passive: true });

  // ---------- Celebración de subida de nivel ----------

  function subirNivel(nivel, rango, siguiente) {
    var capa = document.createElement('div');
    capa.className = 'subida-nivel';
    capa.setAttribute('role', 'alertdialog');
    capa.setAttribute('aria-label', 'Has subido de nivel');
    capa.innerHTML = '<div class="subida-caja">' +
      '<div class="subida-rayos"></div>' +
      '<div class="subida-insignia">' + icono('trofeo') + '<b>' + nivel + '</b></div>' +
      '<p class="etiqueta-superior">¡Nuevo nivel!</p>' +
      '<h2>' + rango + '</h2>' +
      '<p class="suave">' + (siguiente ? 'Siguiente rango: ' + siguiente : 'Has llegado al rango más alto') + '</p>' +
      '<button class="boton ambar" type="button">¡A por más!</button></div>';
    document.body.appendChild(capa);
    sonar('nivel');
    confeti(220);
    var boton = capa.querySelector('button');
    boton.focus();
    function cerrar() { capa.classList.add('saliendo'); setTimeout(function () { capa.remove(); }, 250); }
    boton.addEventListener('click', cerrar);
    capa.addEventListener('click', function (ev) { if (ev.target === capa) cerrar(); });
    setTimeout(function () { if (document.body.contains(capa)) cerrar(); }, 6000);
  }

  window.Efectos = {
    sonar: sonar,
    activarSonido: activarSonido,
    sonidoActivo: function () { return sonidoActivo; },
    confeti: confeti,
    flotar: flotar,
    contar: contar,
    icono: icono,
    subirNivel: subirNivel,
    quieto: quieto
  };
})();
