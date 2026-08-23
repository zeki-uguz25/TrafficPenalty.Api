(function () {
    var STORAGE_KEY = "theme";
    var root = document.documentElement;
    var btn = document.getElementById("theme-toggle-btn");

    if (!btn) {
        return;
    }

    function currentTheme() {
        var stored = localStorage.getItem(STORAGE_KEY);
        if (stored === "light" || stored === "dark") {
            return stored;
        }
        return window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
    }

    btn.addEventListener("click", function () {
        var next = currentTheme() === "dark" ? "light" : "dark";
        root.setAttribute("data-theme", next);
        localStorage.setItem(STORAGE_KEY, next);
    });
})();
