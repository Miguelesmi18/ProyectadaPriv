// =====================================================================
//  Resaltado de código sin librerías externas (funciona sin Internet).
//  Convierte un texto en una tabla de líneas con números y colores.
// =====================================================================
(function () {
  'use strict';

  var PALABRAS = {
    cs: 'abstract as async await base bool break byte case catch char class const continue decimal default delegate do double else enum event explicit false finally float for foreach get if implicit in int interface internal is lock long namespace new null object operator out override params partial private protected public readonly ref return sealed set short static string struct switch this throw true try typeof uint ulong using var virtual void while yield',
    kt: 'as break class continue do else false for fun if in interface is null object package return super this throw true try typealias val var when while import private override protected public internal open data enum companion lateinit by get set',
    js: 'async await break case catch class const continue default delete do else export extends false finally for function if import in instanceof let new null return switch this throw true try typeof undefined var void while',
    ps1: 'begin break catch continue else elseif end exit filter finally for foreach function if in param process return switch throw trap try until while',
    sql: 'ADD ALL ALTER AND AS ASC BEGIN BETWEEN BY CASCADE CASE CAST CHECK COALESCE CONSTRAINT COUNT CREATE DATABASE DEFAULT DELETE DESC DISTINCT DROP ELSE END EXISTS FOREIGN FROM GO GROUP HAVING IDENTITY IDENTITY_INSERT IF IN INDEX INNER INSERT INTO IS ISNULL JOIN KEY LEFT LIKE NO NOT NULL OFF ON OR ORDER PRIMARY REFERENCES ROLLBACK SCOPE_IDENTITY SELECT SET SINGLE_USER SUM TABLE THEN TOP UNIQUE UPDATE USE VALUES VIEW WHERE WITH IMMEDIATE ACTION INT NVARCHAR DECIMAL BIT DATE DATETIME2 MAX OUTER'
  };

  function conjunto(texto, mayusculas) {
    var obj = {};
    var lista = texto.split(' ');
    for (var i = 0; i < lista.length; i++) {
      obj[mayusculas ? lista[i].toUpperCase() : lista[i]] = true;
    }
    return obj;
  }

  var CONJ = {
    cs: conjunto(PALABRAS.cs), kt: conjunto(PALABRAS.kt), js: conjunto(PALABRAS.js),
    ps1: conjunto(PALABRAS.ps1), sql: conjunto(PALABRAS.sql, true)
  };

  function escapar(t) {
    return t.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
  }

  function lenguajeDe(ruta) {
    var r = (ruta || '').toLowerCase();
    if (/\.cs$/.test(r)) return 'cs';
    if (/\.(kt|kts|gradle)$/.test(r)) return 'kt';
    if (/\.sql$/.test(r)) return 'sql';
    if (/\.(js|json|http)$/.test(r)) return 'js';
    if (/\.(ps1|bat)$/.test(r)) return 'ps1';
    if (/\.(xml|csproj|config|resx|settings|html|slnx)$/.test(r)) return 'xml';
    if (/\.md$/.test(r)) return 'md';
    return 'texto';
  }

  // Palabras de SQL dentro de los textos de C# (las consultas de ADO.NET)
  var RE_SQL_EN_TEXTO = new RegExp('\\b(' + PALABRAS.sql.split(' ').join('|') + ')\\b', 'g');
  function sqlDentro(html) {
    return html.replace(RE_SQL_EN_TEXTO, '<span class="tk-sql">$1</span>');
  }

  // Devuelve una lista de trozos { c: clase, t: texto }
  function trocear(texto, leng) {
    var trozos = [];
    var re;
    if (leng === 'cs' || leng === 'kt' || leng === 'js') {
      re = /(\/\/[^\n]*|\/\*[\s\S]*?\*\/)|(@?\$?"(?:[^"\\\n]|\\.|"")*"|'(?:[^'\\\n]|\\.){0,4}')|(\b\d+(?:\.\d+)?[mMfFdDL]?\b)|(\[[A-Z][A-Za-z]+(?:\([^\]\n]*\))?\]|@[A-Za-z]+)|([A-Za-z_][A-Za-z0-9_]*)/g;
    } else if (leng === 'sql') {
      re = /(--[^\n]*|\/\*[\s\S]*?\*\/)|(N?'(?:[^']|'')*')|(\b\d+(?:\.\d+)?\b)|(@[A-Za-z_]+)|([A-Za-z_][A-Za-z0-9_]*)/g;
    } else if (leng === 'ps1') {
      re = /(#[^\n]*|rem [^\n]*)|("(?:[^"`\n]|`.)*"|'[^'\n]*')|(\b\d+\b)|(\$[A-Za-z_:]+)|([A-Za-z_][A-Za-z0-9_-]*)/g;
    } else if (leng === 'xml') {
      re = /(<!--[\s\S]*?-->)|("[^"\n]*")|(\b\d+\b)|(<\/?[A-Za-z][\w:.-]*|\/?>)|([A-Za-z_][\w:.-]*)/g;
    } else if (leng === 'md') {
      re = /(^#{1,6} [^\n]*)|(`[^`\n]+`)|(\*\*[^*\n]+\*\*)|(\|)|(\b\b)/gm;
    } else {
      trozos.push({ c: '', t: texto });
      return trozos;
    }

    var ultimo = 0;
    var m;
    while ((m = re.exec(texto)) !== null) {
      if (m[0].length === 0) {
        re.lastIndex++;
      } else {
        if (m.index > ultimo) trozos.push({ c: '', t: texto.slice(ultimo, m.index) });
        var clase = '';
        if (m[1]) clase = leng === 'md' ? 'tk-md-h' : 'tk-com';
        else if (m[2]) clase = leng === 'md' ? 'tk-str' : 'tk-str';
        else if (m[3]) clase = leng === 'md' ? 'tk-kw' : 'tk-num';
        else if (m[4]) clase = leng === 'md' ? 'tk-com' : 'tk-ann';
        else if (m[5]) {
          var w = m[5];
          if (leng === 'sql') {
            if (CONJ.sql[w.toUpperCase()]) clase = 'tk-sql';
          } else if (leng === 'xml') {
            clase = 'tk-tipo';
          } else if (CONJ[leng] && CONJ[leng][w]) {
            clase = 'tk-kw';
          } else if (/^[A-Z][a-z0-9]/.test(w) && (leng === 'cs' || leng === 'kt')) {
            clase = 'tk-tipo';
          }
        }
        trozos.push({ c: clase, t: m[0], sql: leng === 'cs' && !!m[2] });
        ultimo = m.index + m[0].length;
      }
    }
    if (ultimo < texto.length) trozos.push({ c: '', t: texto.slice(ultimo) });
    return trozos;
  }

  // Convierte los trozos en líneas de HTML (un trozo puede ocupar varias líneas)
  function aLineas(trozos) {
    var lineas = [''];
    for (var i = 0; i < trozos.length; i++) {
      var partes = trozos[i].t.split('\n');
      for (var j = 0; j < partes.length; j++) {
        if (j > 0) lineas.push('');
        if (partes[j] !== '') {
          var html = escapar(partes[j]);
          if (trozos[i].sql) html = sqlDentro(html);
          if (trozos[i].c) html = '<span class="' + trozos[i].c + '">' + html + '</span>';
          lineas[lineas.length - 1] += html;
        }
      }
    }
    return lineas;
  }

  // opciones: { ruta, primeraLinea, marcar: [n1, n2], buscar: 'texto', enlaces: true }
  function resaltar(texto, opciones) {
    opciones = opciones || {};
    var limpio = texto.replace(/\r\n/g, '\n').replace(/^﻿/, '');
    if (limpio.length > 400000) limpio = limpio.slice(0, 400000) + '\n… (archivo recortado)';
    var leng = lenguajeDe(opciones.ruta);
    var lineas = aLineas(trocear(limpio, leng));
    var primera = opciones.primeraLinea || 1;
    var marcar = {};
    var lista = opciones.marcar || [];
    for (var k = 0; k < lista.length; k++) marcar[lista[k]] = true;

    var reBuscar = null;
    if (opciones.buscar && opciones.buscar.length >= 2) {
      reBuscar = new RegExp('(' + escapar(opciones.buscar).replace(/[.*+?^${}()|[\]\\]/g, '\\$&') + ')(?![^<]*>)', 'gi');
    }

    var filas = [];
    for (var i = 0; i < lineas.length; i++) {
      var n = primera + i;
      var contenido = lineas[i] || ' ';
      if (reBuscar) contenido = contenido.replace(reBuscar, '<mark>$1</mark>');
      var num = opciones.enlaces ? '<a href="#L' + n + '" data-linea="' + n + '">' + n + '</a>' : String(n);
      filas.push('<tr id="L' + n + '"' + (marcar[n] ? ' class="marcada"' : '') + '><td class="n">' + num + '</td><td>' + contenido + '</td></tr>');
    }
    return '<table><tbody>' + filas.join('') + '</tbody></table>';
  }

  window.Resaltado = { resaltar: resaltar, lenguajeDe: lenguajeDe, escapar: escapar };
})();
