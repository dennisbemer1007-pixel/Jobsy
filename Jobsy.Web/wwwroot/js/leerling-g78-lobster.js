/* De kreeft: de enige coach op groep 7/8-pagina's. Zegt vaste zinnen (geen AI, geen chat).
   Alle teksten komen als data-attributen van de server. Bijnaam alleen via textContent. */
(function () {
  "use strict";

  var coach = document.querySelector("[data-lob-coach]");
  if (!coach) return;

  var shell = document.querySelector(".ll-g78-shell");
  var btn = coach.querySelector("[data-lob-btn]");
  var talk = coach.querySelector("[data-lob-talk]");
  var textEl = coach.querySelector("[data-lob-text]");
  var closeBtn = coach.querySelector("[data-lob-close]");
  var nextBtn = coach.querySelector("[data-lob-next]");
  var dots = coach.querySelectorAll("[data-lob-dots] i");
  var progressEl = coach.querySelector("[data-lob-progress]");
  var nick = window.lobsyLeerlingNick || null;
  var journeyMode = coach.getAttribute("data-lob-mode") === "journey";

  var lines = JSON.parse(coach.getAttribute("data-lob-lines")); // [2,3,4] zijn vast, [0] is de naam-variant
  var line1Named = coach.getAttribute("data-lob-line1-named");
  var line1Anon = coach.getAttribute("data-lob-line1-anon");
  var savedTpl = coach.getAttribute("data-lob-saved");
  var clearedText = coach.getAttribute("data-lob-cleared");
  var progressTpl = coach.getAttribute("data-lob-progress-tpl");
  var total = journeyMode ? 1 : 4;
  var index = 0;
  var compactDock = window.matchMedia("(max-width: 1279.98px)");
  var reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
  var happyTimer = null;

  function fill(template, value) {
    return template.split("{0}").join(value);
  }

  function lineAt(i) {
    if (journeyMode) {
      return lines[0] || "";
    }
    if (i === 0) {
      var current = nick ? nick.get() : null;
      return current ? fill(line1Named, current) : line1Anon;
    }
    return lines[i];
  }

  function setText(text) {
    textEl.textContent = text;
  }

  function showLine(i) {
    index = ((i % total) + total) % total;
    setText(lineAt(index));
    if (!journeyMode) {
      for (var d = 0; d < dots.length; d++) dots[d].classList.toggle("is-on", d === index);
      if (progressEl && progressTpl) {
        progressEl.textContent = progressTpl.replace("{0}", String(index + 1)).replace("{1}", String(total));
      }
    }
  }

  function open() {
    talk.classList.add("is-open");
    btn.setAttribute("aria-expanded", "true");
  }

  function shut() {
    talk.classList.remove("is-open");
    btn.setAttribute("aria-expanded", "false");
  }

  function isOpen() {
    return talk.classList.contains("is-open");
  }

  function happy() {
    if (reduceMotion.matches) return;
    coach.classList.remove("is-happy");
    void coach.offsetWidth;
    coach.classList.add("is-happy");
    clearTimeout(happyTimer);
    happyTimer = setTimeout(function () { coach.classList.remove("is-happy"); }, 1400);
  }

  function say(text) {
    setText(text);
    open();
    happy();
  }

  // Tik op de kreeft: gesloten -> toon zin 1; open -> volgende zin.
  btn.addEventListener("click", function () {
    if (!isOpen()) {
      showLine(0);
      open();
    } else if (!journeyMode) {
      showLine(index + 1);
    } else {
      shut();
    }
    happy();
  });
  if (nextBtn) {
    nextBtn.addEventListener("click", function () {
      showLine(index + 1);
      happy();
    });
  }
  closeBtn.addEventListener("click", function () {
    shut();
    btn.focus();
  });
  document.addEventListener("keydown", function (e) {
    if (e.key === "Escape" && isOpen()) {
      shut();
      btn.focus();
    }
  });

  if (!journeyMode) {
    document.addEventListener("ll:nick-changed", function (e) {
      if (e.detail.reason === "saved") say(fill(savedTpl, e.detail.nick));
      else if (e.detail.reason === "cleared") say(clearedText);
    });
  }

  // Kleine schermen: de kreeft wordt iets kleiner zodra je scrolt; open ballon sluit om overlap te vermijden.
  function onScroll() {
    var small = compactDock.matches && window.scrollY > 60;
    coach.classList.toggle("is-small", small);
    if (compactDock.matches && isOpen() && window.scrollY > 60) shut();
  }
  window.addEventListener("scroll", onScroll, { passive: true });
  document.addEventListener("focusin", function (e) {
    if (compactDock.matches && isOpen() && !coach.contains(e.target)) shut();
  });
  onScroll();

  // Welkomstzin bij binnenkomst: één keer per sessie, en alleen als de ballon niets aanklikbaars afdekt.
  var GREETED = "ll.lob.greeted";
  function overlapsInteractive() {
    var rects = [];
    if (isOpen()) rects.push(talk.getBoundingClientRect());
    rects.push(btn.getBoundingClientRect());
    var els = document.querySelectorAll(
      "main a[href], main button, main input, main select, main textarea, " +
        ".ll-g78-shell a[href], .ll-g78-shell button, .ll-g78-shell input, " +
        ".ll-vt-scale-btn, .ll-vt-ends span, .rk-stops li, .rk-stops .rk-subline"
    );
    for (var i = 0; i < els.length; i++) {
      if (coach.contains(els[i])) continue;
      var b = els[i].getBoundingClientRect();
      if (b.width === 0 || b.height === 0) continue;
      for (var ri = 0; ri < rects.length; ri++) {
        var r = rects[ri];
        if (r.width === 0 && r.height === 0) continue;
        if (b.left < r.right && b.right > r.left && b.top < r.bottom && b.bottom > r.top) return true;
      }
    }
    return false;
  }
  function greet() {
    showLine(0);
    if (journeyMode) {
      var journeyKey = "ll.lob.journeyGreeted." + (location.pathname || "");
      var journeyDone = false;
      try { journeyDone = window.sessionStorage.getItem(journeyKey) === "1"; } catch (e) { journeyDone = false; }
      if (journeyDone) return;
      open();
      if (overlapsInteractive()) {
        shut();
        return;
      }
      try { window.sessionStorage.setItem(journeyKey, "1"); } catch (e) { /* niet erg */ }
      if (!compactDock.matches) happy();
      window.setTimeout(function () {
        if (compactDock.matches && isOpen()) shut();
      }, compactDock.matches ? 3200 : 0);
      return;
    }
    var already = false;
    try { already = window.sessionStorage.getItem(GREETED) === "1"; } catch (e) { already = false; }
    if (already) return;
    open();
    if (overlapsInteractive()) {
      shut();
      return;
    }
    try { window.sessionStorage.setItem(GREETED, "1"); } catch (e) { /* niet erg */ }
    happy();
  }

  window.setTimeout(greet, reduceMotion.matches ? 0 : journeyMode ? 400 : 500);
})();
