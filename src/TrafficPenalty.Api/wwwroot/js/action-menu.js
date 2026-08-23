(function () {
    var OPEN_CLASS = "open";

    function closeAll(except) {
        document.querySelectorAll(".action-menu." + OPEN_CLASS).forEach(function (menu) {
            if (menu !== except) {
                menu.classList.remove(OPEN_CLASS);
                var trigger = menu.querySelector(".action-menu__trigger");
                if (trigger) trigger.setAttribute("aria-expanded", "false");
            }
        });
    }

    document.addEventListener("click", function (e) {
        var trigger = e.target.closest(".action-menu__trigger");
        if (trigger) {
            var menu = trigger.closest(".action-menu");
            var willOpen = !menu.classList.contains(OPEN_CLASS);
            closeAll(willOpen ? menu : null);
            menu.classList.toggle(OPEN_CLASS, willOpen);
            trigger.setAttribute("aria-expanded", willOpen ? "true" : "false");
            e.stopPropagation();
            return;
        }

        if (!e.target.closest(".action-menu__panel")) {
            closeAll();
        }
    });

    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") {
            closeAll();
        }
    });

    document.addEventListener("submit", function (e) {
        var form = e.target;
        if (form.matches(".action-menu__delete-form")) {
            var message = form.getAttribute("data-confirm");
            if (message && !window.confirm(message)) {
                e.preventDefault();
            }
        }
    });
})();
