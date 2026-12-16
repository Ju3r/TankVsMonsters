mergeInto(LibraryManager.library, {
    StudioMenuReady: function () {
        var cover = document.getElementById('loading-cover');
        if (!cover) return;
        window.requestAnimationFrame(function () {
            cover.classList.add('ready');
            window.setTimeout(function () { cover.style.display = 'none'; }, 300);
        });
    }
});
