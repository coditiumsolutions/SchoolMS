document.querySelectorAll("[data-role]").forEach(function (button) {
    button.addEventListener("click", function () {
        const role = button.getAttribute("data-role");
        if (role === "Admin") window.location.href = "/Admin/Dashboard";
        if (role === "Teacher") window.location.href = "/Teacher/Dashboard";
        if (role === "Student") window.location.href = "/Student/Dashboard";
    });
});
