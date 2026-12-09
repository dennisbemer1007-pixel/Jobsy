(function () {
  "use strict";

  function labelForRole(role) {
    return role === "SchoolAdmin" ? "schoolbeheerder" : "leraar";
  }

  function init() {
    var form = document.querySelector("[data-sch-invite-form]");
    if (!form) {
      return;
    }

    var nameInput = form.querySelector('input[name="name"]');
    var roleInputs = form.querySelectorAll('input[name="role"]');
    var classFieldset = form.querySelector("[data-sch-invite-classes]");
    var previewName = document.querySelector("[data-sch-preview-name]");
    var previewRole = document.querySelector("[data-sch-preview-role]");
    var previewClasses = document.querySelector("[data-sch-preview-classes]");

    function currentRole() {
      var chosen = "Teacher";
      roleInputs.forEach(function (input) {
        if (input.checked) {
          chosen = input.value;
        }
      });
      return chosen;
    }

    function sync() {
      var role = currentRole();
      var isAdmin = role === "SchoolAdmin";
      if (classFieldset) {
        classFieldset.hidden = isAdmin;
        classFieldset.querySelectorAll("input[type=checkbox]").forEach(function (cb) {
          cb.disabled = isAdmin;
        });
      }

      var name = (nameInput && nameInput.value.trim()) || "Daan";
      if (previewName) {
        previewName.textContent = name;
      }

      if (previewRole) {
        previewRole.textContent = labelForRole(role);
      }

      if (previewClasses) {
        if (isAdmin) {
          previewClasses.textContent =
            "Alle klassen van de school, leraren uitnodigen, privacy en downloads.";
        } else {
          var picked = [];
          if (classFieldset) {
            classFieldset.querySelectorAll("input[type=checkbox]:checked").forEach(function (cb) {
              var label = cb.parentElement;
              if (label) {
                picked.push(label.textContent.trim());
              }
            });
          }
          previewClasses.textContent =
            picked.length > 0
              ? picked.join(", ")
              : "Nog geen klas. Je kunt later een klas toevoegen.";
        }
      }
    }

    roleInputs.forEach(function (input) {
      input.addEventListener("change", sync);
    });
    if (nameInput) {
      nameInput.addEventListener("input", sync);
    }
    if (classFieldset) {
      classFieldset.addEventListener("change", sync);
    }
    sync();
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }
})();