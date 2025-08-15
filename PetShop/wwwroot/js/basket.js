document.addEventListener("DOMContentLoaded", function () {
    const basketItemsCount = document.getElementById("basketItemsCount");
    const basketItemsTotal = document.getElementById("basketItemsTotal");
    const basketItems = document.getElementById("basketItems");

    document.body.addEventListener("click", function (e) {
        const cartBtn = e.target.closest(".btn-cart");
        if (cartBtn) {
            e.preventDefault();
            const id = cartBtn.dataset.productId;
            if (!id) return console.error("No data-product-id found on Add to Cart button");
            addToBasket(id);
            return;
        }

        const removeBtn = e.target.closest(".btn-remove");
        if (removeBtn) {
            e.preventDefault();
            const id = removeBtn.dataset.productId;
            if (!id) return;
            removeFromBasket(id);
            return;
        }
    });
    function addToBasket(id) {
        fetch(`/basket/addtobasket/${id}`)
            .then(response => response.json())
            .then(data => buildCart(data))
             alert("Product added to cart!");
    }

    function removeFromBasket(id) {
        fetch(`/basket/removeFromBasket/${id}`)
            .then(response => response.json())
            .then(data => buildCart(data))
    }

    function initBasket() {
        fetch(`/basket/initBasket`)
            .then(response => response.json())
            .then(data => buildCart(data))
    }

    function buildCart(data) {
        if (!basketItems) return;

        const count = data.totalItemsCount ?? 0;
        const total = data.totalPrice ?? 0;
        basketItems.innerHTML = "";

        const desktopBadge = document.getElementById("basketCountBadgeDesktop");
        if (desktopBadge) desktopBadge.textContent = count;

        const mobileBadge = document.getElementById("basketCountBadgeMobile");
        if (mobileBadge) mobileBadge.textContent = count;

        basketItemsCount.textContent = count;
        basketItemsTotal.textContent = `$${total.toFixed(2)}`;

        const items = data.items.slice(0, 5);
        items.forEach(p => {
            basketItems.innerHTML += `
        <li class="list-group-item d-flex justify-content-between lh-sm align-items-center">
            <div>
                <h6 class="my-0">${p.name}</h6>
                <small class="text-body-secondary">${p.description ?? "Good for Your Pets"}</small>
            </div>
            <span class="text-body-secondary me-3">$${p.price.toFixed(2)}</span>
            <button class="btn btn-sm btn-outline-danger btn-remove" data-product-id="${p.id}">&times;</button>
        </li>`;
        });

        if (data.items.length > 5) {
            basketItems.innerHTML += `<li class="list-group-item text-center text-muted">+${data.items.length - 5} more</li>`;
        }

        basketItems.innerHTML += `
    <li class="list-group-item d-flex justify-content-between">
        <span class="fw-bold">Total (USD)</span>
        <strong>$${total.toFixed(2)}</strong>
    </li>`;
    }

    initBasket();
});
