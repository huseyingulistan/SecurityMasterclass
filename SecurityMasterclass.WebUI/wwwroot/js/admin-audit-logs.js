document.addEventListener("DOMContentLoaded", function () {

    const page =
        document.getElementById("adminAuditPage");

    const themeToggle =
        document.getElementById("themeToggle");

    const themeIcon =
        document.getElementById("themeIcon");

    const themeText =
        document.getElementById("themeText");

    const searchInput =
        document.getElementById("auditSearch");

    const auditTable =
        document.getElementById("auditTable");

    const noSearchResult =
        document.getElementById("noSearchResult");


    // =========================================================
    // THEME
    // =========================================================

    if (page) {

        const savedTheme =
            localStorage.getItem("adminDashboardTheme");

        const initialTheme =
            savedTheme || "dark";

        setTheme(initialTheme);


        if (themeToggle) {

            themeToggle.addEventListener(
                "click",
                function () {

                    const currentTheme =
                        page.getAttribute("data-theme");

                    const newTheme =
                        currentTheme === "dark"
                            ? "light"
                            : "dark";

                    setTheme(newTheme);

                    localStorage.setItem(
                        "adminDashboardTheme",
                        newTheme
                    );
                }
            );
        }
    }


    function setTheme(theme) {

        if (!page) {
            return;
        }

        page.setAttribute(
            "data-theme",
            theme
        );

        if (
            !themeIcon ||
            !themeText
        ) {
            return;
        }

        if (theme === "dark") {

            themeIcon.textContent =
                "☀️";

            themeText.textContent =
                "Açık Tema";
        }
        else {

            themeIcon.textContent =
                "🌙";

            themeText.textContent =
                "Koyu Tema";
        }
    }


    // =========================================================
    // SEARCH
    // =========================================================

    if (
        searchInput &&
        auditTable
    ) {

        searchInput.addEventListener(
            "input",
            function () {

                const searchValue =
                    searchInput.value
                        .toLocaleLowerCase("tr-TR")
                        .trim();

                const rows =
                    auditTable.querySelectorAll(
                        "tbody tr"
                    );

                let visibleCount = 0;


                rows.forEach(
                    function (row) {

                        const rowText =
                            (row.textContent || "")
                                .toLocaleLowerCase("tr-TR");

                        const isVisible =
                            rowText.includes(searchValue);

                        row.classList.toggle(
                            "d-none",
                            !isVisible
                        );

                        if (isVisible) {
                            visibleCount++;
                        }
                    }
                );


                if (noSearchResult) {

                    const showNoResult =
                        searchValue !== "" &&
                        visibleCount === 0;

                    noSearchResult.classList.toggle(
                        "d-none",
                        !showNoResult
                    );
                }
            }
        );
    }

});