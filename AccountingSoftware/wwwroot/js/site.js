// Ask for confirmation before submitting any form that has a data-confirm message.
// Example: <form method="post" data-confirm="Delete this record?">
document.addEventListener("submit", function (event) {
    var message = event.target.dataset ? event.target.dataset.confirm : null;
    if (message && !confirm(message)) {
        event.preventDefault();
    }
});
