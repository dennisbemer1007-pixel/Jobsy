(function () {
  "use strict";

  document.documentElement.classList.add("js");

  function onReady(fn) {
    if (document.readyState === "loading") {
      document.addEventListener("DOMContentLoaded", fn);
    } else {
      fn();
    }
  }

  function syncCustomPeriod(form) {
    var period = form.querySelector("select[name='periode']");
    var months = form.querySelector("[data-gm-custom-months]");
    if (!period || !months) {
      return;
    }
    var custom = period.value === "zelf";
    months.hidden = !custom;
    months.querySelectorAll("input").forEach(function (input) {
      input.disabled = !custom;
    });
  }

  function wireFilters() {
    document.querySelectorAll("form[data-gm-filters]").forEach(function (form) {
      syncCustomPeriod(form);
      form.addEventListener("change", function (event) {
        var target = event.target;
        if (target && target.name === "periode") {
          syncCustomPeriod(form);
          if (target.value === "zelf") {
            var first = form.querySelector("[data-gm-custom-months] input");
            if (first) {
              first.focus();
            }
            return;
          }
        }
        if (target && target.closest("[data-gm-custom-months]")) {
          var inputs = form.querySelectorAll("[data-gm-custom-months] input");
          var filled = Array.prototype.every.call(inputs, function (i) { return i.value; });
          if (!filled) {
            return;
          }
        }
        form.submit();
      });
    });

    document.querySelectorAll("[data-gm-filters-toggle]").forEach(function (button) {
      button.addEventListener("click", function () {
        var wrap = button.closest(".v2-filters-wrap");
        if (!wrap) {
          return;
        }
        var open = wrap.classList.toggle("is-open");
        button.setAttribute("aria-expanded", open ? "true" : "false");
      });
    });
  }

  function wireTableToggles() {
    document.querySelectorAll("[data-gm-table-toggle]").forEach(function (button) {
      button.addEventListener("click", function (event) {
        event.preventDefault();
        var card = button.closest(".v2-card");
        if (!card) {
          return;
        }
        var on = card.classList.toggle("is-table");
        button.setAttribute("aria-pressed", on ? "true" : "false");
        var label = button.querySelector("[data-gm-label]");
        if (label) {
          label.textContent = on ? button.getAttribute("data-gm-chart-label") : button.getAttribute("data-gm-table-label");
        }
      });
    });
  }

  function wirePrint() {
    document.querySelectorAll("[data-gm-print]").forEach(function (link) {
      link.addEventListener("click", function (event) {
        event.preventDefault();
        window.print();
      });
    });
    if (new URLSearchParams(window.location.search).get("print") === "1") {
      window.setTimeout(function () { window.print(); }, 300);
    }
  }

  function countUp() {
    if (window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
      return;
    }
    document.querySelectorAll("[data-gm-count]").forEach(function (el) {
      var target = parseInt(el.getAttribute("data-gm-count"), 10);
      if (!isFinite(target) || target <= 0) {
        return;
      }
      var formatted = el.textContent;
      var start = null;
      var duration = 600;
      function step(ts) {
        if (start === null) {
          start = ts;
        }
        var p = Math.min(1, (ts - start) / duration);
        if (p < 1) {
          el.textContent = Math.round(target * p).toLocaleString("nl-NL");
          window.requestAnimationFrame(step);
        } else {
          el.textContent = formatted;
        }
      }
      window.requestAnimationFrame(step);
    });
  }

  onReady(function () {
    wireFilters();
    wireTableToggles();
    wirePrint();
    countUp();
  });
})();
