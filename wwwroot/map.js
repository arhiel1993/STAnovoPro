document.addEventListener('DOMContentLoaded', function () {
    var map;
    var marker;

    function initializeMap(dotNetHelper) {
        // Inicializar el mapa centrado en Paraguay
        map = L.map('map').setView([-23.4420, -58.4438], 6);

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 18,
        }).addTo(map);

        // Definir los límites de búsqueda (aproximados para Paraguay)
        const bounds = L.latLngBounds(
            L.latLng(-27.0, -62.0),  // Suroeste
            L.latLng(-19.0, -54.0)   // Noreste
        );

        // Agregar control de búsqueda al mapa
        const provider = new GeoSearch.OpenStreetMapProvider();

        const searchControl = new GeoSearch.GeoSearchControl({
            provider: provider,
            style: 'bar',
            autoComplete: true,
            autoCompleteDelay: 250,
            showMarker: true,
            showPopup: false,
            retainZoomLevel: false,
            animateZoom: true,
            keepResult: true,
            bounds: bounds
        });

        map.addControl(searchControl);

        // Evento click en el mapa
        map.on('click', function (e) {
            var lat = e.latlng.lat;
            var lng = e.latlng.lng;

            if (dotNetHelper) { // Verificar si dotNetHelper sigue existiendo
                dotNetHelper.invokeMethodAsync('OnMapClick', lat, lng)
                    .then(address => {
                        if (marker) {
                            marker.remove();
                        }

                        marker = L.marker([lat, lng]).addTo(map);

                        var tooltipContent = `<strong>Dirección:</strong> ${address}<br><strong>Lat:</strong> ${lat}<br><strong>Lng:</strong> ${lng}`;
                        marker.bindTooltip(tooltipContent).openTooltip();
                    })
                    .catch(err => console.error(err));
            }
        });

        // Evento de búsqueda
        map.on('geosearch/showlocation', function (result) {
            if (result && result.location) {
                var lat = result.location.y;
                var lng = result.location.x;

                if (dotNetHelper) { // Verificar si dotNetHelper sigue existiendo
                    dotNetHelper.invokeMethodAsync('OnMapClick', lat, lng)
                        .then(address => {
                            if (marker) {
                                marker.remove();
                            }

                            marker = L.marker([lat, lng]).addTo(map);

                            var tooltipContent = `<strong>Dirección:</strong> ${address}<br><strong>Lat:</strong> ${lat}<br><strong>Lng:</strong> ${lng}`;
                            marker.bindTooltip(tooltipContent).openTooltip();
                        })
                        .catch(err => console.error(err));
                }
            }
        });
    }

    // Exponer la función a Blazor
    window.initializeMap = initializeMap;
});
