function initializeSearchDropdown(inputId, optionsId) {
    const input = document.getElementById(inputId);
    const options = Array.from(document.getElementById(optionsId).options);

    const wrapper = document.createElement("div");
    wrapper.className = "search-dropdown";

    input.before(wrapper);
    wrapper.appendChild(input);

    const menu = document.createElement("div");
    menu.className = "search-dropdown-menu";
    menu.id = inputId + "Menu";
    menu.hidden = true;
    menu.setAttribute("role", "listbox");

    wrapper.appendChild(menu);

    input.removeAttribute("list");
    input.setAttribute("role", "combobox");
    input.setAttribute("aria-autocomplete", "list");
    input.setAttribute("aria-controls", menu.id);
    input.setAttribute("aria-expanded", "false");

    let activeIndex = -1;

    function closeMenu() {
        menu.hidden = true;
        activeIndex = -1;
        input.setAttribute("aria-expanded", "false");
        input.removeAttribute("aria-activedescendant");
    }

    function selectOption(value) {
        input.value = value;
        input.dispatchEvent(new Event("input", { bubbles: true }));
        input.focus();
        closeMenu();
    }

    function showMenu() {
        const search = input.value.toLowerCase().trim();

        menu.replaceChildren();
        activeIndex = -1;
        input.removeAttribute("aria-activedescendant");

        options
            .filter(option => option.value.toLowerCase().includes(search))
            .forEach((option, index) => {
                const item = document.createElement("button");

                item.type = "button";
                item.className = "search-dropdown-option";
                item.id = menu.id + index;
                item.tabIndex = -1;
                item.textContent = option.value;
                item.setAttribute("role", "option");
                item.setAttribute("aria-selected", "false");

                item.addEventListener("mousedown", event => {
                    event.preventDefault();
                });

                item.addEventListener("click", () => {
                    selectOption(option.value);
                });

                menu.appendChild(item);
            });

        if (menu.children.length === 0 && search.length > 0) {
            const message = document.createElement("div");
            message.className = "text-muted px-3 py-2";
            message.textContent = "No results";
            menu.appendChild(message);
        }

        menu.hidden = menu.children.length === 0;
        input.setAttribute("aria-expanded", String(!menu.hidden));
    }

    input.addEventListener("input", showMenu);
    input.addEventListener("focus", showMenu);
    input.addEventListener("click", showMenu);

    input.addEventListener("keydown", event => {
        if (event.key === "Escape" || event.key === "Tab") {
            closeMenu();
            return;
        }

        if (event.key === "ArrowDown" || event.key === "ArrowUp") {
            event.preventDefault();

            if (menu.hidden) {
                showMenu();
            }

            const items = Array.from(
                menu.querySelectorAll(".search-dropdown-option")
            );

            if (items.length === 0) {
                return;
            }

            if (event.key === "ArrowDown") {
                activeIndex = (activeIndex + 1) % items.length;
            } else {
                activeIndex = activeIndex <= 0
                    ? items.length - 1
                    : activeIndex - 1;
            }

            items.forEach((item, index) => {
                item.classList.toggle("active", index === activeIndex);
                item.setAttribute("aria-selected", String(index === activeIndex));
            });

            input.setAttribute("aria-activedescendant", items[activeIndex].id);
            items[activeIndex].scrollIntoView({ block: "nearest" });
        }

        if (event.key === "Enter" && !menu.hidden && activeIndex >= 0) {
            event.preventDefault();
            menu.children[activeIndex].click();
        }
    });

    input.addEventListener("blur", event => {
        if (!wrapper.contains(event.relatedTarget)) {
            closeMenu();
        }
    });

    document.addEventListener("click", event => {
        if (!wrapper.contains(event.target)) {
            closeMenu();
        }
    });
}