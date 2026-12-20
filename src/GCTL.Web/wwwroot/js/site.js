(function () {
    var wrapper = document.getElementById('appWrapper');
    var toggle = document.getElementById('sidebarToggle');
    var backdrop = document.getElementById('sidebarBackdrop');
    var search = document.querySelector('.topbar-search input');
    var emptySearch = document.getElementById('navSearchEmpty');
    var navigationLinks = Array.prototype.slice.call(document.querySelectorAll('.app-nav-link'));
    var clock = document.getElementById('topbarClock');
    var mobileNavigation = window.matchMedia('(max-width: 760px)');

    function syncSidebarState() {
        if (!wrapper || !toggle) {
            return;
        }

        var collapsed = wrapper.classList.contains('sidebar-collapsed');
        var expanded = mobileNavigation.matches ? collapsed : !collapsed;
        toggle.setAttribute('aria-expanded', String(expanded));
        document.body.classList.toggle('mobile-nav-open', mobileNavigation.matches && expanded);
    }

    if (wrapper && toggle) {
        toggle.addEventListener('click', function () {
            wrapper.classList.toggle('sidebar-collapsed');
            syncSidebarState();
        });

        if (backdrop) {
            backdrop.addEventListener('click', function () {
                wrapper.classList.remove('sidebar-collapsed');
                syncSidebarState();
            });
        }

        navigationLinks.forEach(function (link) {
            link.addEventListener('click', function () {
                if (mobileNavigation.matches) {
                    wrapper.classList.remove('sidebar-collapsed');
                    syncSidebarState();
                }
            });
        });

        mobileNavigation.addEventListener('change', function () {
            wrapper.classList.remove('sidebar-collapsed');
            syncSidebarState();
        });
        syncSidebarState();
    }

    if (search) {
        search.addEventListener('input', function () {
            var query = search.value.trim().toLocaleLowerCase();
            var visibleCount = 0;

            navigationLinks.forEach(function (link) {
                var matches = link.textContent.toLocaleLowerCase().includes(query);
                link.hidden = !matches;
                if (matches) {
                    visibleCount += 1;
                }
            });

            if (emptySearch) {
                emptySearch.hidden = visibleCount > 0;
            }
        });

        search.addEventListener('keydown', function (event) {
            if (event.key === 'Escape') {
                search.value = '';
                search.dispatchEvent(new Event('input'));
            }
        });
    }

    if (clock) {
        var clockFormatter = new Intl.DateTimeFormat('en-US', {
            weekday: 'short',
            month: 'short',
            day: 'numeric',
            year: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit',
            hour12: true
        });

        function updateClock() {
            clock.textContent = clockFormatter.format(new Date());
        }

        updateClock();
        window.setInterval(updateClock, 1000);
    }
})();
