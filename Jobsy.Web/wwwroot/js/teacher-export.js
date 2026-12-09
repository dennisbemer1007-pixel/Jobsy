(function () {
  "use strict";

  function init() {
    var root = document.querySelector("[data-sch-export-confirm]");
    if (!root) {
      return;
    }

    var checkbox = root.querySelector("[data-sch-export-checkbox]");
    var links = document.querySelectorAll("[data-sch-export-link]");
    if (!checkbox) {
      return;
    }

    function sync() {
      var on = checkbox.checked;
      links.forEach(function (link) {
        if (on) {
          link.classList.remove("is-disabled");
          var href = link.getAttribute("data-href");
          if (href) {
            link.setAttribute("href", href + "?confirmed=1");
          }
        } else {
          link.classList.add("is-disabled");
          link.setAttribute("href", "#");
        }
      });
    }

    checkbox.addEventListener("change", sync);
    sync();
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }
})();