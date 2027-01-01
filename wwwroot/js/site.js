(function () {
    const sidebar = document.getElementById("appSidebar");
    const backdrop = document.getElementById("sidebarBackdrop");
    const toggle = document.getElementById("sidebarToggle");

    function closeSidebar() {
        sidebar?.classList.remove("show");
        backdrop?.classList.remove("show");
    }

    toggle?.addEventListener("click", function () {
        sidebar?.classList.toggle("show");
        backdrop?.classList.toggle("show");
    });

    backdrop?.addEventListener("click", closeSidebar);

    document.querySelectorAll(".menu-group-btn").forEach(function (btn) {
        btn.addEventListener("click", function () {
            btn.parentElement?.classList.toggle("open");
        });
    });

    const subnavDropdowns = Array.from(document.querySelectorAll(".subnav-dropdown"));

    function closeSubnavDropdowns(except) {
        subnavDropdowns.forEach(function (dropdown) {
            if (dropdown === except) return;
            dropdown.classList.remove("open");
            const toggle = dropdown.querySelector(".subnav-dropdown-toggle");
            const menu = dropdown.querySelector(".subnav-dropdown-menu");
            toggle?.setAttribute("aria-expanded", "false");
            if (menu) menu.hidden = true;
        });
    }

    function placeSubnavMenu(dropdown) {
        const toggle = dropdown.querySelector(".subnav-dropdown-toggle");
        const menu = dropdown.querySelector(".subnav-dropdown-menu");
        if (!toggle || !menu) return;
        const rect = toggle.getBoundingClientRect();
        menu.hidden = false;
        const menuWidth = menu.offsetWidth;
        const left = Math.min(rect.left, window.innerWidth - menuWidth - 8);
        menu.style.top = rect.bottom + "px";
        menu.style.left = Math.max(8, left) + "px";
    }

    subnavDropdowns.forEach(function (dropdown) {
        const toggle = dropdown.querySelector(".subnav-dropdown-toggle");
        toggle?.addEventListener("click", function (event) {
            event.preventDefault();
            event.stopPropagation();
            const willOpen = !dropdown.classList.contains("open");
            closeSubnavDropdowns();
            if (!willOpen) return;
            dropdown.classList.add("open");
            toggle.setAttribute("aria-expanded", "true");
            placeSubnavMenu(dropdown);
        });
    });

    document.addEventListener("click", function (event) {
        if (!event.target.closest(".subnav-dropdown")) {
            closeSubnavDropdowns();
        }
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") closeSubnavDropdowns();
    });

    window.addEventListener("resize", function () {
        subnavDropdowns.forEach(function (dropdown) {
            if (dropdown.classList.contains("open")) placeSubnavMenu(dropdown);
        });
    });

    document.querySelector(".app-subnav")?.addEventListener("scroll", function () {
        closeSubnavDropdowns();
    });

    const table = document.getElementById("moduleTable");
    if (!table) return;

    const searchInput = document.getElementById("moduleSearch");
    const filters = Array.from(document.querySelectorAll("[data-filter]"));
    const pageSize = 8;
    let currentPage = 1;
    const rows = Array.from(table.querySelectorAll("tbody tr"));

    function cellText(row) {
        return row.innerText.toLowerCase();
    }

    function filteredRows() {
        const query = (searchInput?.value || "").trim().toLowerCase();
        return rows.filter(function (row) {
            const matchesSearch = !query || cellText(row).includes(query);
            const matchesFilters = filters.every(function (filter) {
                if (!filter.value) return true;
                return cellText(row).includes(filter.value.toLowerCase());
            });
            return matchesSearch && matchesFilters;
        });
    }

    function render() {
        const visible = filteredRows();
        const totalPages = Math.max(1, Math.ceil(visible.length / pageSize));
        if (currentPage > totalPages) currentPage = totalPages;
        const start = (currentPage - 1) * pageSize;

        rows.forEach(function (row) { row.style.display = "none"; });
        visible.slice(start, start + pageSize).forEach(function (row) { row.style.display = ""; });

        const info = document.getElementById("pageInfo");
        if (info) {
            info.textContent = visible.length
                ? `Showing ${start + 1}-${Math.min(start + pageSize, visible.length)} of ${visible.length}`
                : "No records found";
        }

        const pager = document.getElementById("pager");
        if (pager) {
            pager.innerHTML = "";
            for (let i = 1; i <= totalPages; i++) {
                const btn = document.createElement("button");
                btn.className = "btn btn-sm " + (i === currentPage ? "btn-navy" : "btn-soft");
                btn.textContent = i;
                btn.addEventListener("click", function () {
                    currentPage = i;
                    render();
                });
                pager.appendChild(btn);
            }
        }
    }

    searchInput?.addEventListener("input", function () {
        currentPage = 1;
        render();
    });

    filters.forEach(function (filter) {
        filter.addEventListener("change", function () {
            currentPage = 1;
            render();
        });
    });

    const formModal = document.getElementById("recordModal");
    const viewModal = document.getElementById("viewModal");
    const deleteModal = document.getElementById("deleteModal");
    const recordForm = document.getElementById("recordForm");
    let activeRow = null;

    function fillForm(values) {
        recordForm?.querySelectorAll("[name]").forEach(function (input) {
            input.value = values?.[input.name] || "";
        });
    }

    document.getElementById("btnAdd")?.addEventListener("click", function () {
        activeRow = null;
        document.getElementById("recordModalTitle").textContent = "Add New Record";
        fillForm({});
    });

    table.addEventListener("click", function (event) {
        const button = event.target.closest("button[data-action]");
        if (!button) return;
        const row = button.closest("tr");
        const values = JSON.parse(row.getAttribute("data-record") || "{}");
        activeRow = row;

        if (button.dataset.action === "view") {
            const body = document.getElementById("viewModalBody");
            body.innerHTML = Object.keys(values).map(function (key) {
                return `<div class="col-md-6"><div class="muted">${key}</div><strong>${values[key]}</strong></div>`;
            }).join("");
            bootstrap.Modal.getOrCreateInstance(viewModal).show();
        }

        if (button.dataset.action === "edit") {
            document.getElementById("recordModalTitle").textContent = "Edit Record";
            fillForm(values);
            bootstrap.Modal.getOrCreateInstance(formModal).show();
        }

        if (button.dataset.action === "delete") {
            bootstrap.Modal.getOrCreateInstance(deleteModal).show();
        }
    });

    recordForm?.addEventListener("submit", function (event) {
        event.preventDefault();
        bootstrap.Modal.getOrCreateInstance(formModal).hide();
        showToast(activeRow ? "Record updated in demo mode." : "Record added in demo mode.");
    });

    document.getElementById("confirmDelete")?.addEventListener("click", function () {
        if (activeRow) {
            activeRow.remove();
            const index = rows.indexOf(activeRow);
            if (index >= 0) rows.splice(index, 1);
        }
        bootstrap.Modal.getOrCreateInstance(deleteModal).hide();
        render();
        showToast("Record deleted in demo mode.");
    });

    render();
})();

function showToast(message) {
    const wrap = document.getElementById("toastWrap");
    if (!wrap) return;
    const toast = document.createElement("div");
    toast.className = "toast align-items-center text-bg-dark border-0 show";
    toast.innerHTML = `<div class="d-flex"><div class="toast-body">${message}</div><button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button></div>`;
    wrap.appendChild(toast);
    setTimeout(function () { toast.remove(); }, 2500);
}

document.querySelectorAll("[data-demo-save]").forEach(function (form) {
    form.addEventListener("submit", function (event) {
        event.preventDefault();
        showToast(form.getAttribute("data-demo-save") || "Saved in demo mode.");
    });
});

(function () {
    const campus = document.getElementById("enrollmentCampusFilter");
    const classFilter = document.getElementById("enrollmentClassFilter");
    if (!campus || !classFilter) return;

    function syncClassOptions() {
        const campusId = campus.value;
        Array.from(classFilter.options).forEach(function (option) {
            if (!option.value) return;
            const matches = !campusId || option.getAttribute("data-campus") === campusId;
            option.hidden = !matches;
            option.disabled = !matches;
        });
        const selected = classFilter.selectedOptions[0];
        if (selected && selected.disabled) classFilter.value = "";
    }

    campus.addEventListener("change", syncClassOptions);
    syncClassOptions();
})();
