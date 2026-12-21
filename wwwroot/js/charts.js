window.SchoolCharts = {
    fee: function (canvasId, payload) {
        const ctx = document.getElementById(canvasId);
        if (!ctx) return;
        new Chart(ctx, {
            type: "line",
            data: {
                labels: payload.labels,
                datasets: [{
                    label: "Fee Collection",
                    data: payload.values,
                    borderColor: "#1f6fb2",
                    backgroundColor: "rgba(31,111,178,.12)",
                    fill: true,
                    tension: .35
                }]
            },
            options: { plugins: { legend: { display: false } }, maintainAspectRatio: false }
        });
    },
    attendance: function (canvasId, payload) {
        const ctx = document.getElementById(canvasId);
        if (!ctx) return;
        new Chart(ctx, {
            type: "bar",
            data: {
                labels: payload.labels,
                datasets: [
                    { label: "Present", data: payload.present, backgroundColor: "#1f8a4c" },
                    { label: "Absent", data: payload.absent, backgroundColor: "#c0392b" },
                    { label: "Late", data: payload.late, backgroundColor: "#c47d12" }
                ]
            },
            options: { maintainAspectRatio: false, scales: { x: { stacked: true }, y: { stacked: true } } }
        });
    },
    enrollment: function (canvasId, payload) {
        const ctx = document.getElementById(canvasId);
        if (!ctx) return;
        new Chart(ctx, {
            type: "doughnut",
            data: {
                labels: payload.labels,
                datasets: [{
                    data: payload.values,
                    backgroundColor: ["#0e2a4d", "#1f6fb2", "#1a7f78", "#c5961a", "#d06a1d", "#5b7c99", "#8aa0b8"]
                }]
            },
            options: { maintainAspectRatio: false }
        });
    }
};
