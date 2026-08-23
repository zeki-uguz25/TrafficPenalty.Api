(function () {
    var STORAGE_KEY = "sidebar-collapsed";
    var shell = document.querySelector(".app-shell");
    var btn = document.getElementById("sidebar-collapse-btn");

    if (!shell || !btn) {
        return;
    }

    if (localStorage.getItem(STORAGE_KEY) === "1") {
        shell.classList.add("app-shell--collapsed");
    }

    btn.addEventListener("click", function () {
        var collapsed = shell.classList.toggle("app-shell--collapsed");
        localStorage.setItem(STORAGE_KEY, collapsed ? "1" : "0");
    });
})();
