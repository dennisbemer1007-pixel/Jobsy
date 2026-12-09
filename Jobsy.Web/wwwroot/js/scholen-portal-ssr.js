(function () {
  "use strict";

  function bindRowNavigation() {
    document.addEventListener(
      "click",
      function (event) {
        var target = event.target;
        if (!target || !target.closest) {
          return;
        }
        var row = target.closest("tr[data-sch-row-href]");
        if (!row) {
          return;
        }
        if (target.closest("a, button, input, select, textarea, label, form")) {
          return;
        }
        var href = row.getAttribute("data-sch-row-href");
        if (href) {
          window.location.assign(href);
        }
      },
      true
    );
  }

  function bindConfirmForms() {
    document.addEventListener(
      "submit",
      function (event) {
        var form = event.target;
        if (!form || !form.getAttribute) {
          return;
        }
        var message = form.getAttribute("data-sch-confirm");
        if (!message) {
          return;
        }
        if (!window.confirm(message)) {
          event.preventDefault();
        }
      },
      true
    );
  }

  function bindAutoSubmitSelects() {
    document.addEventListener("change", function (event) {
      var select = event.target;
      if (!select || !select.matches || !select.matches("select[data-sch-auto-submit]")) {
        return;
      }
      if (select.form) {
        select.form.submit();
      }
    });
  }

  function bindCodeTableFilter() {
  document.querySelectorAll("[data-sch-code-filter]").forEach(function (root) {
      var search = root.querySelector("[data-sch-code-search]");
      var chips = root.querySelectorAll("[data-sch-code-chip]");
      var table = root.parentElement && root.parentElement.querySelector("[data-sch-code-row]");
      var rows = table
        ? root.parentElement.querySelectorAll("tr[data-sch-code-row]")
        : [];
      if (!rows.length) {
        rows = document.querySelectorAll("tr[data-sch-code-row]");
      }
      var active = "all";

      function apply() {
        var q = search && search.value ? search.value.trim().toLowerCase() : "";
        rows.forEach(function (row) {
          var status = row.getAttribute("data-sch-status") || "";
          var hay = row.getAttribute("data-sch-search") || "";
          var okStatus = active === "all" || status === active;
          var okSearch = !q || hay.indexOf(q) !== -1;
          row.style.display = okStatus && okSearch ? "" : "none";
        });
      }

      if (search) {
        search.addEventListener("input", apply);
      }
      chips.forEach(function (chip) {
        chip.addEventListener("click", function () {
          active = chip.getAttribute("data-sch-code-chip") || "all";
          chips.forEach(function (c) {
            if (window.jobsyDomSafe) {
              window.jobsyDomSafe.toggleClass(c, "is-on", c === chip);
            }
          });
          apply();
        });
      });
    });
  }

  function init() {
    bindRowNavigation();
    bindConfirmForms();
    bindAutoSubmitSelects();
    bindCodeTableFilter();
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }
})();
