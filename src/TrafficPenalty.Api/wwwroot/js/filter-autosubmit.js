(function () {
    var DEBOUNCE_MS = 450;

    document.querySelectorAll("form.filter-bar").forEach(function (form) {
        var timeoutId = null;

        form.querySelectorAll("select").forEach(function (select) {
            select.addEventListener("change", function () {
                form.submit();
            });
        });

        form.querySelectorAll("input[type='text']").forEach(function (input) {
            input.addEventListener("input", function () {
                clearTimeout(timeoutId);
                timeoutId = setTimeout(function () {
                    form.submit();
                }, DEBOUNCE_MS);
            });
        });
    });
})();
