document.addEventListener("DOMContentLoaded", function () {

    const dashboard = document.getElementById("adminDashboard");

    if (!dashboard) {
        return;
    }

    const themeToggle = document.getElementById("themeToggle");
    const themeIcon = document.getElementById("themeIcon");
    const themeText = document.getElementById("themeText");

    let loginActivityChart = null;
    let securityEventChart = null;


    // =========================================================
    // THEME INITIALIZATION
    // =========================================================

    const savedTheme =
        localStorage.getItem("adminDashboardTheme");

    const initialTheme =
        savedTheme || "dark";

    setTheme(initialTheme);


    // =========================================================
    // LOGIN ACTIVITY CHART
    // =========================================================

    const loginChartElement =
        document.getElementById("loginActivityChart");

    if (
        loginChartElement &&
        typeof Chart !== "undefined"
    ) {

        let loginLabels = [];
        let successfulLoginData = [];
        let failedLoginData = [];

        try {

            loginLabels =
                JSON.parse(
                    dashboard.dataset.loginLabels || "[]"
                );

            successfulLoginData =
                JSON.parse(
                    dashboard.dataset.successfulLoginData || "[]"
                );

            failedLoginData =
                JSON.parse(
                    dashboard.dataset.failedLoginData || "[]"
                );

        }
        catch (error) {

            console.error(
                "Login chart verileri okunamadı:",
                error
            );
        }


        const chartColors =
            getChartThemeColors();


        loginActivityChart =
            new Chart(
                loginChartElement,
                {
                    type: "line",

                    data: {

                        labels:
                            loginLabels,

                        datasets: [
                            {
                                label:
                                    "Başarılı Giriş",

                                data:
                                    successfulLoginData,

                                borderColor:
                                    "#22c55e",

                                backgroundColor:
                                    "rgba(34, 197, 94, 0.10)",

                                pointBackgroundColor:
                                    "#22c55e",

                                pointBorderColor:
                                    "#22c55e",

                                pointRadius:
                                    4,

                                pointHoverRadius:
                                    6,

                                borderWidth:
                                    3,

                                tension:
                                    0.35,

                                fill:
                                    true
                            },

                            {
                                label:
                                    "Başarısız Giriş",

                                data:
                                    failedLoginData,

                                borderColor:
                                    "#ef4444",

                                backgroundColor:
                                    "rgba(239, 68, 68, 0.08)",

                                pointBackgroundColor:
                                    "#ef4444",

                                pointBorderColor:
                                    "#ef4444",

                                pointRadius:
                                    4,

                                pointHoverRadius:
                                    6,

                                borderWidth:
                                    3,

                                tension:
                                    0.35,

                                fill:
                                    true
                            }
                        ]
                    },


                    options: {

                        responsive:
                            true,

                        maintainAspectRatio:
                            false,


                        interaction: {

                            mode:
                                "index",

                            intersect:
                                false
                        },


                        plugins: {

                            legend: {

                                position:
                                    "top",

                                align:
                                    "end",

                                labels: {

                                    color:
                                        chartColors.textColor,

                                    usePointStyle:
                                        true,

                                    pointStyle:
                                        "circle",

                                    boxWidth:
                                        8,

                                    padding:
                                        20
                                }
                            },


                            tooltip: {

                                backgroundColor:
                                    chartColors.tooltipBackground,

                                titleColor:
                                    chartColors.tooltipText,

                                bodyColor:
                                    chartColors.tooltipText,

                                borderColor:
                                    chartColors.gridColor,

                                borderWidth:
                                    1,

                                padding:
                                    12,

                                displayColors:
                                    true
                            }
                        },


                        scales: {

                            x: {

                                ticks: {

                                    color:
                                        chartColors.textColor
                                },


                                grid: {

                                    color:
                                        chartColors.gridColor
                                },


                                border: {

                                    color:
                                        chartColors.gridColor
                                }
                            },


                            y: {

                                beginAtZero:
                                    true,


                                ticks: {

                                    precision:
                                        0,

                                    color:
                                        chartColors.textColor
                                },


                                grid: {

                                    color:
                                        chartColors.gridColor
                                },


                                border: {

                                    color:
                                        chartColors.gridColor
                                }
                            }
                        }
                    }
                }
            );
    }


    // =========================================================
    // SECURITY EVENT DISTRIBUTION CHART
    // =========================================================

    const securityEventChartElement =
        document.getElementById(
            "securityEventChart"
        );


    if (
        securityEventChartElement &&
        typeof Chart !== "undefined"
    ) {

        const chartColors =
            getChartThemeColors();


        const criticalCount =
            Number(
                dashboard.dataset
                    .criticalSecurityEventCount || 0
            );


        const highCount =
            Number(
                dashboard.dataset
                    .highSecurityEventCount || 0
            );


        const mediumCount =
            Number(
                dashboard.dataset
                    .mediumSecurityEventCount || 0
            );


        const lowCount =
            Number(
                dashboard.dataset
                    .lowSecurityEventCount || 0
            );


        securityEventChart =
            new Chart(
                securityEventChartElement,
                {
                    type:
                        "doughnut",


                    data: {

                        labels: [
                            "Critical",
                            "High",
                            "Medium",
                            "Low"
                        ],


                        datasets: [
                            {
                                data: [
                                    criticalCount,
                                    highCount,
                                    mediumCount,
                                    lowCount
                                ],


                                backgroundColor: [
                                    "#dc2626",
                                    "#f59e0b",
                                    "#38bdf8",
                                    "#64748b"
                                ],


                                borderWidth:
                                    0,


                                hoverOffset:
                                    8
                            }
                        ]
                    },


                    options: {

                        responsive:
                            true,

                        maintainAspectRatio:
                            false,

                        cutout:
                            "70%",


                        plugins: {

                            legend: {

                                position:
                                    "right",


                                labels: {

                                    color:
                                        chartColors.textColor,

                                    usePointStyle:
                                        true,

                                    pointStyle:
                                        "circle",

                                    padding:
                                        20
                                }
                            },


                            tooltip: {

                                backgroundColor:
                                    chartColors.tooltipBackground,

                                titleColor:
                                    chartColors.tooltipText,

                                bodyColor:
                                    chartColors.tooltipText,

                                borderColor:
                                    chartColors.gridColor,

                                borderWidth:
                                    1,

                                padding:
                                    12
                            }
                        }
                    }
                }
            );
    }


    // =========================================================
    // THEME BUTTON
    // =========================================================

    if (themeToggle) {

        themeToggle.addEventListener(
            "click",
            function () {

                const currentTheme =
                    dashboard.getAttribute(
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


                updateChartTheme();
            }
        );
    }


    // =========================================================
    // SET THEME
    // =========================================================

    function setTheme(theme) {

        dashboard.setAttribute(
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

            themeIcon.innerText =
                "☀️";

            themeText.innerText =
                "Açık Tema";

        }
        else {

            themeIcon.innerText =
                "🌙";

            themeText.innerText =
                "Koyu Tema";

        }
    }


    // =========================================================
    // CHART THEME COLORS
    // =========================================================

    function getChartThemeColors() {

        const theme =
            dashboard.getAttribute(
                "data-theme"
            );


        if (theme === "dark") {

            return {

                textColor:
                    "#94a3b8",

                gridColor:
                    "rgba(148, 163, 184, 0.12)",

                tooltipBackground:
                    "#111827",

                tooltipText:
                    "#e2e8f0"
            };
        }


        return {

            textColor:
                "#64748b",

            gridColor:
                "rgba(100, 116, 139, 0.12)",

            tooltipBackground:
                "#ffffff",

            tooltipText:
                "#0f172a"
        };
    }


    // =========================================================
    // UPDATE CHART THEME
    // =========================================================

    function updateChartTheme() {

        const colors =
            getChartThemeColors();


        // =====================================================
        // LOGIN CHART
        // =====================================================

        if (loginActivityChart) {

            loginActivityChart
                .options
                .plugins
                .legend
                .labels
                .color =
                colors.textColor;


            loginActivityChart
                .options
                .plugins
                .tooltip
                .backgroundColor =
                colors.tooltipBackground;


            loginActivityChart
                .options
                .plugins
                .tooltip
                .titleColor =
                colors.tooltipText;


            loginActivityChart
                .options
                .plugins
                .tooltip
                .bodyColor =
                colors.tooltipText;


            loginActivityChart
                .options
                .plugins
                .tooltip
                .borderColor =
                colors.gridColor;


            loginActivityChart
                .options
                .scales
                .x
                .ticks
                .color =
                colors.textColor;


            loginActivityChart
                .options
                .scales
                .y
                .ticks
                .color =
                colors.textColor;


            loginActivityChart
                .options
                .scales
                .x
                .grid
                .color =
                colors.gridColor;


            loginActivityChart
                .options
                .scales
                .y
                .grid
                .color =
                colors.gridColor;


            loginActivityChart
                .options
                .scales
                .x
                .border
                .color =
                colors.gridColor;


            loginActivityChart
                .options
                .scales
                .y
                .border
                .color =
                colors.gridColor;


            loginActivityChart.update();
        }


        // =====================================================
        // SECURITY EVENT CHART
        // =====================================================

        if (securityEventChart) {

            securityEventChart
                .options
                .plugins
                .legend
                .labels
                .color =
                colors.textColor;


            securityEventChart
                .options
                .plugins
                .tooltip
                .backgroundColor =
                colors.tooltipBackground;


            securityEventChart
                .options
                .plugins
                .tooltip
                .titleColor =
                colors.tooltipText;


            securityEventChart
                .options
                .plugins
                .tooltip
                .bodyColor =
                colors.tooltipText;


            securityEventChart
                .options
                .plugins
                .tooltip
                .borderColor =
                colors.gridColor;


            securityEventChart.update();
        }
    }

});