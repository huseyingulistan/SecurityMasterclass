document.addEventListener("DOMContentLoaded", function () {

    const page =
        document.getElementById("adminUsersPage");

    const themeToggle =
        document.getElementById("themeToggle");

    const themeIcon =
        document.getElementById("themeIcon");

    const themeText =
        document.getElementById("themeText");

    const searchInput =
        document.getElementById("userSearch");

    const usersTable =
        document.getElementById("usersTable");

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
        usersTable
    ) {

        searchInput.addEventListener(
            "input",
            function () {

                const value =
                    searchInput.value
                        .toLocaleLowerCase("tr-TR")
                        .trim();

                const rows =
                    usersTable.querySelectorAll(
                        "tbody tr"
                    );

                let visibleCount = 0;


                rows.forEach(
                    function (row) {

                        const rowText =
                            (row.textContent || "")
                                .toLocaleLowerCase("tr-TR");

                        const visible =
                            rowText.includes(value);

                        row.classList.toggle(
                            "d-none",
                            !visible
                        );

                        if (visible) {
                            visibleCount++;
                        }
                    }
                );


                if (noSearchResult) {

                    const showNoResult =
                        value !== "" &&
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