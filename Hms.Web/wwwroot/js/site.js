
(function markActiveNavLink() {
  var path = window.location.pathname.toLowerCase();
  var section = "/" + (path.split("/")[1] || "");

  document.querySelectorAll(".app-navbar .navbar-nav a.nav-link[href]").forEach(function (link) {
    var href = (link.getAttribute("href") || "").toLowerCase();
    if (!href || href === "#") {
      return;
    }

    var linkSection = "/" + (href.split("/")[1] || "");
    var isHome = href === "/";
    var active = isHome ? path === "/" : linkSection === section;

    if (active) {
      link.classList.add("active");
      link.setAttribute("aria-current", "page");
    }
  });

  var customerPages = ["/feedback", "/users"];
  if (customerPages.indexOf(section) !== -1) {
    var toggle = document.querySelector(".app-navbar .dropdown-toggle");
    if (toggle) {
      toggle.classList.add("active");
    }
  }
})();
