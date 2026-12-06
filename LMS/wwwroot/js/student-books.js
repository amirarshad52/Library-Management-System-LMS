
// @ts-nocheck

(function () {
    function initializeStudentBooks() {
        var searchInput = document.getElementById("bookSearch");
        var bookCount = document.getElementById("bookCount");
        var noResults = document.getElementById("noSearchResults");
        var bookItems = document.querySelectorAll(".book-item");

        function filterBooks() {
            var searchText = searchInput
                ? searchInput.value.trim().toLowerCase()
                : "";

            var visibleCount = 0;

            bookItems.forEach(function (item) {
                var itemText = (item.textContent || "").toLowerCase();
                var matches = itemText.indexOf(searchText) !== -1;

                item.style.display = matches ? "" : "none";

                if (matches) {
                    visibleCount++;
                }
            });

            if (bookCount) {
                bookCount.textContent = visibleCount + " Books";
            }

            if (noResults) {
                noResults.style.display =
                    visibleCount === 0 ? "block" : "none";
            }
        }

        if (searchInput) {
            searchInput.addEventListener("input", filterBooks);
        }

        function handleBookImage(image) {
            function showFallback() {
                image.style.display = "none";

                var fallback = image.nextElementSibling;

                if (fallback) {
                    fallback.style.display = "flex";
                }
            }

            image.addEventListener("error", showFallback);

            if (image.complete && image.naturalWidth === 0) {
                showFallback();
            }
        }

        var bookImages = document.querySelectorAll(".book-cover img");

        bookImages.forEach(function (image) {
            handleBookImage(image);
        });

        filterBooks();
    }

    if (document.readyState === "loading") {
        document.addEventListener(
            "DOMContentLoaded",
            initializeStudentBooks
        );
    } else {
        initializeStudentBooks();
    }
})();
