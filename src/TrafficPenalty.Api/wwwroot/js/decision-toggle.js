(function () {
    document.addEventListener("click", function (e) {
        var trigger = e.target.closest("[data-decision-target]");
        if (!trigger) return;

        var targetId = trigger.getAttribute("data-decision-target");
        var target = document.getElementById(targetId);
        if (!target) return;

        var toggle = trigger.closest(".decision-toggle");
        var wasHidden = target.hidden;

        if (toggle) {
            toggle.querySelectorAll("[data-decision-target]").forEach(function (btn) {
                var form = document.getElementById(btn.getAttribute("data-decision-target"));
                if (form && form !== target) form.hidden = true;
            });
        }

        target.hidden = !wasHidden;
    });
})();
