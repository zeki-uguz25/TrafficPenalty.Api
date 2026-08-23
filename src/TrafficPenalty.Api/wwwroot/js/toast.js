(function () {
    function showToast(message, variant) {
        var toast = document.createElement("div");
        toast.className = "toast toast--" + (variant || "danger");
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

    window.showToast = showToast;

    document.addEventListener("DOMContentLoaded", function () {
        // Sunucu tarafında render edilen kalıcı hata/başarı bloklarını (asp-validation-summary,
        // TempData banner'ları) sayfada bırakmak yerine birkaç saniyeliğine görünen bir toast'a
        // çevirir; blok DOM'dan kaldırılır ki formun altında kalıcı bir liste görünmesin.
        document.querySelectorAll(".js-toast-source").forEach(function (el) {
            var message = el.textContent.trim();
            if (!message) {
                el.remove();
                return;
            }

            var variant = el.getAttribute("data-toast-variant") || "danger";
            showToast(message, variant);
            el.remove();
        });
    });
})();
