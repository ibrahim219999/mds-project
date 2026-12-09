(function () {
  "use strict";

  document.querySelectorAll("[data-select-all]").forEach(function (master) {
    master.addEventListener("change", function () {
      document.querySelectorAll("input." + master.dataset.selectAll).forEach(function (box) {
        box.checked = master.checked;
      });
    });
  });

  document.querySelectorAll("form[data-confirm]").forEach(function (form) {
    form.addEventListener("submit", function (event) {
      if (!window.confirm(form.dataset.confirm)) {
        event.preventDefault();
      }
    });
  });

  var addBar = document.querySelector(".add-bar");
  if (addBar && addBar.closest("form")) {
    addBar.closest("form").addEventListener("submit", function (event) {
      if (!document.querySelector("input.notice-select:checked")) {
        event.preventDefault();
        window.alert("Please tick at least one notice first.");
      }
    });
  }
})();
