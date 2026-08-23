(function () {
    var overlay = document.getElementById("app-modal");
    var body = document.getElementById("app-modal-body");

    if (!overlay || !body) return;

    function open(html) {
        body.innerHTML = html;
        overlay.hidden = false;
    }

    function close() {
        overlay.hidden = true;
        body.innerHTML = "";
    }

    function loadUrl(url) {
        fetch(url, { headers: { "X-Requested-With": "XMLHttpRequest" } })
            .then(function (response) { return response.text(); })
            .then(open)
            .catch(function () { close(); });
    }

    document.addEventListener("click", function (e) {
        var trigger = e.target.closest("[data-modal-url]");
        if (trigger) {
            e.preventDefault();
            loadUrl(trigger.getAttribute("data-modal-url"));
            return;
        }

        if (e.target.closest(".modal-close")) {
            e.preventDefault();
            close();
            return;
        }

        if (e.target === overlay) {
            close();
        }
    });

    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && !overlay.hidden) {
            close();
        }
    });

    document.addEventListener("submit", function (e) {
        var form = e.target;
        if (!body.contains(form)) return;

        e.preventDefault();

        fetch(form.action, {
            method: form.method || "POST",
            body: new FormData(form),
            headers: { "X-Requested-With": "XMLHttpRequest" }
        }).then(function (response) {
            var contentType = response.headers.get("content-type") || "";
            if (contentType.indexOf("application/json") !== -1) {
                return response.json().then(function (data) {
                    close();
                    if (data && data.redirectUrl) {
                        window.location.href = data.redirectUrl;
                    } else {
                        window.location.reload();
                    }
                });
            }

            return response.text().then(open);
        }).catch(function () { close(); });
    });
})();
