(() => {
  const section = document.querySelector("[data-testid='leraar-g78v3-note']");
  if (!section) return;
  const dialog = section.querySelector(".sch-g78v3-dialog");
  const open = section.querySelector("[data-sch-g78v3-redo-open]");
  const cancel = section.querySelector("[data-sch-g78v3-redo-cancel]");
  if (!dialog || !open) return;
  open.addEventListener("click", () => dialog.showModal());
  cancel?.addEventListener("click", () => dialog.close());
})();