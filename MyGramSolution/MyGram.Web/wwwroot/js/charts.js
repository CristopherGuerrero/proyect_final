window.renderBarChart = (ctx, labels, data, title) => {
    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Frecuencia',
                data: data,
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            scales: {
                y: { beginAtZero: true, title: { display: true, text: 'Frecuencia' } },
                x: { title: { display: true, text: 'Palabras' } }
            },
            plugins: {
                title: { display: true, text: title },
                legend: { display: false }
            }
        }
    });
};

window.renderLineChart = (ctx, labels, data, title) => {
    new Chart(ctx, {
        type: 'line',
        data: {
            labels: labels,
            datasets: [{
                label: 'Numero de posts',
                data: data,
                borderWidth: 1,
                tension: 0.3,
                fill: true
            }]
        },
        options: {
            responsive: true,
            scales: {
                y: { beginAtZero: true, title: { display: true, text: 'Numero de posts' }, ticks: { stepSize: 1 } },
                x: { title: { display: true, text: 'Hora del dia' } }
            },
            plugins: {
                title: { display: true, text: title },
                legend: { display: false }
            }
        }
    });
};

window.getChartContext = (elementId) => {
    const canvas = document.getElementById(elementId);
    return canvas.getContext('2d');
};
