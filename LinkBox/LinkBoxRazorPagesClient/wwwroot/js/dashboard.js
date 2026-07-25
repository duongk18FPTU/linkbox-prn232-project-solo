(() => {
    "use strict";

    const stages = Array.from(document.querySelectorAll("[data-chart-stage]"));
    const showFallback = () => {
        stages.forEach((stage) => {
            stage.classList.add("has-error");
            const fallback = stage.querySelector(".chart-fallback");
            if (fallback) fallback.hidden = false;
        });
    };

    const readJson = (id) => {
        const element = document.getElementById(id);
        if (!element) return [];
        return JSON.parse(element.textContent || "[]");
    };

    if (typeof window.Chart !== "function") {
        showFallback();
        return;
    }

    try {
        const platformData = readJson("dashboard-platform-data");
        const activityData = readJson("dashboard-activity-data");
        const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        const gridColor = "rgba(148, 163, 184, 0.12)";
        const textColor = "#9aa9bd";
        const titleColor = "#e2e8f0";

        window.Chart.defaults.color = textColor;
        window.Chart.defaults.font.family =
            '"Manrope", "Segoe UI", system-ui, sans-serif';
        window.Chart.defaults.borderColor = gridColor;

        const commonPlugins = {
            legend: {
                labels: {
                    color: textColor,
                    boxWidth: 10,
                    boxHeight: 10,
                    padding: 16,
                    usePointStyle: true,
                    pointStyle: "rectRounded"
                }
            },
            tooltip: {
                backgroundColor: "#162238",
                borderColor: "rgba(52, 211, 153, 0.28)",
                borderWidth: 1,
                titleColor,
                bodyColor: "#cbd5e1",
                padding: 12,
                displayColors: false
            }
        };

        const platformCanvas = document.getElementById("platform-chart");
        if (platformCanvas) {
            platformCanvas.hidden = false;
            new window.Chart(platformCanvas, {
                type: "doughnut",
                data: {
                    labels: platformData.map((item) => item.platform),
                    datasets: [{
                        data: platformData.map((item) => item.linkCount),
                        backgroundColor: [
                            "#34d399",
                            "#6ee7b7",
                            "#10b981",
                            "#a7f3d0",
                            "#2dd4bf",
                            "#64748b"
                        ],
                        borderColor: "#111c2f",
                        borderWidth: 3,
                        hoverOffset: reduceMotion ? 0 : 5
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    cutout: "70%",
                    animation: reduceMotion
                        ? false
                        : { duration: 520, easing: "easeOutQuart" },
                    plugins: {
                        ...commonPlugins,
                        legend: {
                            ...commonPlugins.legend,
                            position: "bottom"
                        }
                    }
                }
            });
            platformCanvas.closest("[data-chart-stage]")?.classList.add("is-ready");
        }

        const dateFormatter = new Intl.DateTimeFormat("en-US", {
            weekday: "short",
            timeZone: "UTC"
        });
        const dateLabels = activityData.map((item) =>
            dateFormatter.format(new Date(item.dateUtc)));
        const activityCanvas = document.getElementById("activity-chart");

        if (activityCanvas) {
            activityCanvas.hidden = false;
            new window.Chart(activityCanvas, {
                type: "line",
                data: {
                    labels: dateLabels,
                    datasets: [{
                        label: "Links saved",
                        data: activityData.map((item) => item.linkCount),
                        borderColor: "#34d399",
                        backgroundColor: "rgba(52, 211, 153, 0.12)",
                        borderWidth: 2,
                        pointBackgroundColor: "#111c2f",
                        pointBorderColor: "#6ee7b7",
                        pointBorderWidth: 2,
                        pointRadius: 4,
                        pointHoverRadius: reduceMotion ? 4 : 6,
                        fill: true,
                        tension: 0.34
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    animation: reduceMotion
                        ? false
                        : { duration: 560, easing: "easeOutQuart" },
                    interaction: {
                        intersect: false,
                        mode: "index"
                    },
                    scales: {
                        x: {
                            grid: { display: false },
                            ticks: { color: textColor }
                        },
                        y: {
                            beginAtZero: true,
                            suggestedMax: Math.max(
                                3,
                                ...activityData.map((item) => item.linkCount)
                            ),
                            ticks: {
                                color: textColor,
                                precision: 0,
                                stepSize: 1
                            },
                            grid: { color: gridColor }
                        }
                    },
                    plugins: {
                        ...commonPlugins,
                        legend: { display: false }
                    }
                }
            });
            activityCanvas.closest("[data-chart-stage]")?.classList.add("is-ready");
        }
    } catch {
        showFallback();
    }
})();
