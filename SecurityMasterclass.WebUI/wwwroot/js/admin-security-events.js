document.addEventListener("DOMContentLoaded", function () {

    const page =
        document.getElementById("adminSecurityPage");

    const themeToggle =
        document.getElementById("themeToggle");

    const themeIcon =
        document.getElementById("themeIcon");

    const themeText =
        document.getElementById("themeText");


    // =========================================================
    // THEME
    // =========================================================

    if (page) {

        const savedTheme =
            localStorage.getItem(
                "adminDashboardTheme"
            );

        const initialTheme =
            savedTheme || "dark";

        setTheme(initialTheme);


        if (themeToggle) {

            themeToggle.addEventListener(
                "click",
                function () {

                    const currentTheme =
                        page.getAttribute(
                            "data-theme"
                        );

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
    // CONFIRMATION FORMS
    // =========================================================

    const confirmForms =
        document.querySelectorAll(
            ".js-confirm-form"
        );


    confirmForms.forEach(
        function (form) {

            form.addEventListener(
                "submit",
                function (event) {

                    const message =
                        form.dataset.confirmMessage;

                    if (
                        message &&
                        !window.confirm(message)
                    ) {
                        event.preventDefault();
                    }
                }
            );
        }
    );

});