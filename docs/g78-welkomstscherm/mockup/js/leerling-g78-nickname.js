/* Bijnaam van het kind. Blijft ALLEEN op dit apparaat (localStorage). Gaat nooit naar de server:
   niet in een formulier, niet in een URL, niet in een fetch. Wordt gewist bij Stoppen en op de stop- en inlogpagina. */
(function () {
  "use strict";

  var PREFIX = "ll.nick.";
  var MAX_AGE_MS = 7 * 24 * 60 * 60 * 1000;
  var MAX_LENGTH = 20;
  var ALLOWED = /^[\p{L}\p{N}][\p{L}\p{N} '\-]*$/u;

  function storage() {
    try {
      var s = window.localStorage;
      var probe = PREFIX + "probe";
      s.setItem(probe, "1");
      s.removeItem(probe);
      return s;
    } catch (e) {
      return null;
    }
  }

  function pupilCode() {
    var chip = document.querySelector(".ll-g78-shell .chip-code");
    var text = chip ? (chip.getAttribute("data-ll-pupil-code") || chip.textContent || "") : "";
    return text.replace(/\s+/g, "").toUpperCase() || "onbekend";
  }

  function key() {
    return PREFIX + pupilCode();
  }

  function sanitize(raw) {
    var value = String(raw == null ? "" : raw).replace(/\s+/g, " ").trim();
    if (!value) return { ok: false, error: "empty" };
    if (value.length > MAX_LENGTH) return { ok: false, error: "toolong" };
    if (!ALLOWED.test(value)) return { ok: false, error: "chars" };
    return { ok: true, value: value };
  }

  function get() {
    var s = storage();
    if (!s) return null;
    try {
      var item = JSON.parse(s.getItem(key()) || "null");
      if (!item || typeof item.n !== "string" || typeof item.t !== "number") return null;
      if (Date.now() - item.t > MAX_AGE_MS) {
        s.removeItem(key());
        return null;
      }
      var check = sanitize(item.n);
      return check.ok ? check.value : null;
    } catch (e) {
      return null;
    }
  }

  function emit(nick, reason) {
    document.dispatchEvent(new CustomEvent("ll:nick-changed", { detail: { nick: nick, reason: reason } }));
  }

  function set(raw) {
    var result = sanitize(raw);
    if (!result.ok) return result;
    var s = storage();
    if (!s) return { ok: false, error: "storage" };
    try {
      s.setItem(key(), JSON.stringify({ n: result.value, t: Date.now() }));
    } catch (e) {
      return { ok: false, error: "storage" };
    }
    emit(result.value, "saved");
    return result;
  }

  function clear() {
    var s = storage();
    if (s) s.removeItem(key());
    emit(null, "cleared");
  }

  function clearAll() {
    var s = storage();
    if (!s) return;
    var drop = [];
    for (var i = 0; i < s.length; i++) {
      var k = s.key(i);
      if (k && k.indexOf(PREFIX) === 0) drop.push(k);
    }
    drop.forEach(function (k) { s.removeItem(k); });
  }

  window.lobsyLeerlingNick = { get: get, set: set, clear: clear, clearAll: clearAll, sanitize: sanitize, maxLength: MAX_LENGTH };

  // Stoppen: het pauzeformulier staat op elke groep 7/8-pagina. Wis de bijnaam vlak voor het versturen.
  document.addEventListener("submit", function (e) {
    var form = e.target;
    if (form && form.matches && form.matches("form[data-ll-pause-form]")) clearAll();
  }, true);

  // De stoppagina zelf: ook wissen (vangnet, bijvoorbeeld bij een andere weg naar stoppen).
  if (/^\/leerling\/stop\/?$/i.test(window.location.pathname)) clearAll();
})();
