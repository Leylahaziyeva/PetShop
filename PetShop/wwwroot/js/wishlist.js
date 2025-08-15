document.addEventListener("click", function (e) {
    const btn = e.target.closest(".add-to-wishlist");
    if (!btn) return; 

    e.preventDefault();

    let productId = btn.getAttribute("data-id");

    fetch(`/Shop/AddToWishlist?productId=${productId}`, {
        method: "GET"
    })
        .then(res => res.json())
        .then(data => {
            if (data.success) {
                alert(`Product added to wishlist!`);
            }
        });
});
