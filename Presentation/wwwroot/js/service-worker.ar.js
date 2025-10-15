// wwwroot/service-worker.js

// On install, cache some static resources if you like
self.addEventListener('install', event => {
    console.log('[Service Worker] Installing...');
    // Optionally, you can pre-cache specific assets here
    event.waitUntil(
        caches.open('static-cache-v1').then(cache => {
            return cache.addAll([
                 '/css/ar/styles.min.css',
                new Request('/js/jquery.min.js', { mode: 'no-cors' }),
                new Request('/js/bootstrap.bundle.min.js', { mode: 'no-cors' }),
                new Request('/js/front/scripts/scripts.js', { mode: 'no-cors' }),
                new Request('/js/jquery.validate.min.js', { mode: 'no-cors' }),
                new Request('/js/jquery.validate.unobtrusive.min.js', { mode: 'no-cors' }),

            ]);
        })
    );
});

// On activate, you might want to clean up old caches
self.addEventListener('activate', event => {
    console.log('[Service Worker] Activating...');
    event.waitUntil(
        caches.keys().then(cacheNames => {
            return Promise.all(
                cacheNames.map(cacheName => {
                    if (cacheName !== 'static-cache-v1') {
                        return caches.delete(cacheName);
                    }
                })
            );
        })
    );
});

// On fetch, serve cached resources if available
self.addEventListener('fetch', event => {
    event.respondWith(
        caches.match(event.request).then(response => {
            // If in cache, return it; otherwise, do a fetch
            return response || fetch(event.request);
        })
    );
});
