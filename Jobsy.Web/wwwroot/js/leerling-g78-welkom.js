/* Welkomstscherm: bijnaam invullen, opslaan, wijzigen en wissen. Gebruikt window.lobsyLeerlingNick. */
(function () {
  "use strict";

  var nick = window.lobsyLeerlingNick;
  var root = document.querySelector("[data-wk-root]");
  if (!nick || !root) return;

  var title = root.querySelector("[data-wk-title]");
  var editBox = root.querySelector("[data-wk-nick-edit]");
  var setBox = root.querySelector("[data-wk-nick-set]");
  var input = root.querySelector("[data-wk-nick-input]");
  var errorBox = root.querySelector("[data-wk-nick-error]");
  var setName = root.querySelector("[data-wk-nick-name]");
  var errors = {
    empty: editBox.getAttribute("data-error-empty"),
    chars: editBox.getAttribute("data-error-chars"),
    toolong: editBox.getAttribute("data-error-toolong"),
    storage: editBox.getAttribute("data-error-storage"),
  };

  function fill(template, value) {
    return template.split("{0}").join(value);
  }

  function showError(code) {
    errorBox.textContent = code ? errors[code] || "" : "";
    errorBox.hidden = !code;
    input.setAttribute("aria-invalid", code ? "true" : "false");
  }

  function render(current, focus) {
    var named = !!current;
    title.textContent = named
      ? fill(title.getAttribute("data-title-named"), current)
      : title.getAttribute("data-title-anon");
    editBox.hidden = named;
    setBox.hidden = !named;
    if (named) {
      setName.textContent = current;
    } else {
      showError(null);
      if (focus) input.focus();
    }
  }

  function save() {
    var result = nick.set(input.value);
    if (!result.ok) {
      showError(result.error);
      input.focus();
      return;
    }
    showError(null);
    input.value = "";
  }

  root.querySelector("[data-wk-nick-save]").addEventListener("click", save);
  input.addEventListener("keydown", function (e) {
    if (e.key === "Enter") {
      e.preventDefault();
      save();
    }
  });
  root.querySelector("[data-wk-nick-change]").addEventListener("click", function () {
    var current = nick.get();
    editBox.hidden = false;
    setBox.hidden = true;
    input.value = current || "";
    input.focus();
    input.select();
  });
  root.querySelector("[data-wk-nick-clear]").addEventListener("click", function () {
    nick.clear();
  });
  document.addEventListener("ll:nick-changed", function (e) {
    render(e.detail.nick, e.detail.reason === "cleared");
  });

  // Zonder JavaScript blijft het blok verborgen: de pagina werkt dan gewoon zonder bijnaam.
  editBox.hidden = false;
  render(nick.get(), false);
})();
