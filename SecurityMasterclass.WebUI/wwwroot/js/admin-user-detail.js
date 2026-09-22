document.addEventListener("DOMContentLoaded", function () {

    const page =
        document.getElementById("userDetailPage");

    const themeToggle =
        document.getElementById("themeToggle");

    const themeIcon =
        document.getElementById("themeIcon");

    const themeText =
        document.getElementById("themeText");

    const companySelect =
        document.getElementById("companySelect");

    const companyRoleSelect =
        document.getElementById("companyRoleSelect");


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
    // COMPANY ROLE FILTER
    // =========================================================

    if (
        companySelect &&
        companyRoleSelect
    ) {

        function filterCompanyRoles() {

            const selectedCompanyId =
                companySelect.value;

            const options =
                companyRoleSelect.querySelectorAll(
                    "option[data-company-id]"
                );


            options.forEach(
                function (option) {

                    const roleCompanyId =
                        option.getAttribute(
                            "data-company-id"
                        );

                    const belongsToSelectedCompany =
                        roleCompanyId ===
                        selectedCompanyId;

                    option.hidden =
                        !belongsToSelectedCompany;


                    if (
                        !belongsToSelectedCompany &&
                        option.selected
                    ) {
                        option.selected = false;
                    }
                }
            );


            if (!selectedCompanyId) {

                companyRoleSelect.value = "";
            }
        }


        companySelect.addEventListener(
            "change",
            function () {

                companyRoleSelect.value = "";

                filterCompanyRoles();
            }
        );


        filterCompanyRoles();
    }

});