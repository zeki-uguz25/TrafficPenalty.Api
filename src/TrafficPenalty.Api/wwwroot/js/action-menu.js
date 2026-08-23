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

    function positionPanel(menu) {
        var trigger = menu.querySelector(".action-menu__trigger");
        var panel = menu.querySelector(".action-menu__panel");
        if (!trigger || !panel) return;

        var rect = trigger.getBoundingClientRect();
        var panelWidth = panel.offsetWidth || 150;
        var left = Math.min(rect.right - panelWidth, window.innerWidth - panelWidth - 8);
        var top = rect.bottom + 4;

        if (top + panel.offsetHeight > window.innerHeight) {
            top = rect.top - panel.offsetHeight - 4;
        }

        panel.style.left = Math.max(8, left) + "px";
        panel.style.top = Math.max(8, top) + "px";
    }

    document.addEventListener("click", function (e) {
        var trigger = e.target.closest(".action-menu__trigger");
        if (trigger) {
            var menu = trigger.closest(".action-menu");
            var willOpen = !menu.classList.contains(OPEN_CLASS);
            closeAll(willOpen ? menu : null);
            menu.classList.toggle(OPEN_CLASS, willOpen);
            trigger.setAttribute("aria-expanded", willOpen ? "true" : "false");
            if (willOpen) positionPanel(menu);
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

    window.addEventListener("scroll", function () { closeAll(); }, true);
    window.addEventListener("resize", function () { closeAll(); });

    function showToast(message) {
        var toast = document.createElement("div");
        toast.className = "toast toast--danger";
        toast.textContent = message;
        document.body.appendChild(toast);

        requestAnimationFrame(function () {
            toast.classList.add("toast--visible");
        });

        setTimeout(function () {
            toast.classList.remove("toast--visible");
            toast.addEventListener("transitionend", function () {
                toast.remove();
            }, { once: true });
        }, 3000);
    }

    document.addEventListener("submit", function (e) {
        var form = e.target;
        if (!form.matches(".action-menu__delete-form")) return;

        var blockedMessage = form.getAttribute("data-blocked-message");
        if (blockedMessage) {
            e.preventDefault();
            closeAll();
            showToast(blockedMessage);
            return;
        }

        var confirmMessage = form.getAttribute("data-confirm");
        if (confirmMessage && !window.confirm(confirmMessage)) {
            e.preventDefault();
        }
    });
})();
