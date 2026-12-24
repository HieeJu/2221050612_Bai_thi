(() => {
    const sidebarToggle = document.querySelector("[data-sidebar-toggle]");
    const sidebarClose = document.querySelector("[data-sidebar-close]");

    function setSidebarOpen(isOpen) {
        document.body.classList.toggle("sidebar-open", isOpen);
        sidebarToggle?.setAttribute("aria-expanded", String(isOpen));
        sidebarToggle?.setAttribute("aria-label", isOpen ? "Đóng menu điều hướng" : "Mở menu điều hướng");
    }

    sidebarToggle?.addEventListener("click", () => {
        if (window.matchMedia("(max-width: 767.98px)").matches) {
            setSidebarOpen(!document.body.classList.contains("sidebar-open"));
            return;
        }

        const isCollapsed = document.body.classList.toggle("sidebar-collapsed");
        sidebarToggle.setAttribute("aria-expanded", String(!isCollapsed));
        sidebarToggle.setAttribute("aria-label", isCollapsed ? "Mở menu điều hướng" : "Thu gọn menu điều hướng");
    });
    sidebarClose?.addEventListener("click", () => setSidebarOpen(false));
    document.querySelectorAll(".sidebar-link").forEach(link => {
        link.addEventListener("click", () => setSidebarOpen(false));
    });
    document.addEventListener("keydown", event => {
        if (event.key === "Escape") {
            setSidebarOpen(false);
            document.body.classList.remove("sidebar-collapsed");
            sidebarToggle?.setAttribute("aria-expanded", "false");
        }
    });

    const table = document.getElementById("studentTable");
    const search = document.getElementById("studentSearch");
    const pageSize = document.getElementById("studentPageSize");
    const info = document.getElementById("studentTableInfo");
    const pagination = document.getElementById("studentPagination");
    const emptyState = document.getElementById("studentEmptyState");

    if (!table || !search || !pageSize || !info || !pagination || !emptyState) return;

    let currentPage = 1;

    function renderTable() {
        const rows = Array.from(table.tBodies[0].rows)
            .filter(row => row !== emptyState);
        const query = search.value.trim().toLocaleLowerCase("vi");
        const filteredRows = rows.filter(row =>
            row.textContent.toLocaleLowerCase("vi").includes(query));
        const selectedSize = pageSize.value === "all" ? filteredRows.length : Number(pageSize.value);
        const size = selectedSize > 0 ? selectedSize : 1;
        const pageCount = Math.max(1, Math.ceil(filteredRows.length / size));
        currentPage = Math.min(currentPage, pageCount);

        rows.forEach(row => {
            row.hidden = true;
        });

        const startIndex = (currentPage - 1) * size;
        filteredRows.slice(startIndex, startIndex + size).forEach(row => {
            row.hidden = false;
        });

        emptyState.hidden = filteredRows.length > 0;
        const from = filteredRows.length === 0 ? 0 : startIndex + 1;
        const to = Math.min(startIndex + size, filteredRows.length);
        info.textContent = `Hiển thị ${from}–${to} trong tổng số ${filteredRows.length} sinh viên`;

        pagination.replaceChildren();
        if (pageCount <= 1) return;

        const addButton = (label, page, disabled, active, ariaLabel) => {
            const button = document.createElement("button");
            button.type = "button";
            button.className = `page-button${active ? " active" : ""}`;
            button.textContent = label;
            button.disabled = disabled;
            button.setAttribute("aria-label", ariaLabel);
            if (active) button.setAttribute("aria-current", "page");
            button.addEventListener("click", () => {
                currentPage = page;
                renderTable();
            });
            pagination.append(button);
        };

        addButton("‹", Math.max(1, currentPage - 1), currentPage === 1, false, "Trang trước");
        for (let page = 1; page <= pageCount; page += 1) {
            addButton(String(page), page, false, page === currentPage, `Trang ${page}`);
        }
        addButton("›", Math.min(pageCount, currentPage + 1), currentPage === pageCount, false, "Trang sau");
    }

    search.addEventListener("input", () => {
        currentPage = 1;
        renderTable();
    });
    pageSize.addEventListener("change", () => {
        currentPage = 1;
        renderTable();
    });

    const observer = new MutationObserver(() => {
        if (emptyState.parentElement !== table.tBodies[0]) {
            table.tBodies[0].append(emptyState);
        }
        currentPage = 1;
        renderTable();
    });
    observer.observe(table.tBodies[0], { childList: true });
    renderTable();
})();
