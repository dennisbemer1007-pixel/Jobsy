(() => {
  const root = document.querySelector("[data-sch-parent-code-reset]");
  if (!root) {
    return;
  }

  const dialog = root.querySelector("dialog");
  const openBtn = root.querySelector("[data-sch-parent-reset-open]");
  const confirmBtn = root.querySelector("[data-sch-parent-reset-confirm]");
  const cancelBtn = root.querySelector("[data-sch-parent-reset-cancel]");
  const form = root.querySelector("form[data-sch-parent-reset-form]");

  openBtn?.addEventListener("click", () => dialog?.showModal());
  cancelBtn?.addEventListener("click", () => dialog?.close());
  confirmBtn?.addEventListener("click", () => form?.requestSubmit());

  const stripLink = root.querySelector("[data-sch-export-link][data-href]");
  const checkbox = root.querySelector("[data-sch-export-checkbox]");
  if (stripLink && checkbox) {
    const href = stripLink.getAttribute("data-href");
    const sync = () => {
      const on = checkbox.checked;
      stripLink.classList.toggle("is-disabled", !on);
      stripLink.setAttribute("aria-disabled", on ? "false" : "true");
      stripLink.setAttribute("href", on && href ? href : "#");
    };
    checkbox.addEventListener("change", sync);
    sync();
  }
})();