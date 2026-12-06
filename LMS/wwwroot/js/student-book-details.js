
// @ts-nocheck

(function () {
    function initializeBookDetails() {
        var image = document.querySelector(".details-cover img");

        if (!image) {
            return;
        }

        function showCoverFallback() {
            image.style.display = "none";

            var fallback = image.nextElementSibling;

            if (fallback) {
                fallback.style.display = "flex";
            }
        }

        image.addEventListener("error", showCoverFallback);

        if (image.complete && image.naturalWidth === 0) {
            showCoverFallback();
        }
    }

    if (document.readyState === "loading") {
        document.addEventListener(
            "DOMContentLoaded",
            initializeBookDetails
        );
    } else {
        initializeBookDetails();
    }
})();
