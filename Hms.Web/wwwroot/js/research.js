// Small progressive enhancements for the Research Workbench pages. Every page still works without this file.
(function () {
  "use strict";

  // "Select all" checkbox: ticks or clears every checkbox with the class named in data-select-all.
  document.querySelectorAll("[data-select-all]").forEach(function (master) {
    master.addEventListener("change", function () {
      document.querySelectorAll("input." + master.dataset.selectAll).forEach(function (box) {
        box.checked = master.checked;
      });
    });
  });

  // Forms with data-confirm ask before submitting (remove a notice, delete a saved search).
  document.querySelectorAll("form[data-confirm]").forEach(function (form) {
    form.addEventListener("submit", function (event) {
      if (!window.confirm(form.dataset.confirm)) {
        event.preventDefault();
      }
    });
  });

  // The add-to-review form needs at least one ticked notice.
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
