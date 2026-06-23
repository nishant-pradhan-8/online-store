(function () {
  const config = window.adminDashboardCharts;
  if (!config || typeof Chart === 'undefined') return;

  const root = document.documentElement;
  const styles = getComputedStyle(root);

  function cssVar(name) {
    return styles.getPropertyValue(name).trim();
  }

  const colors = {
    accent: cssVar('--chart-accent') || '#3b82f6',
    primary: cssVar('--chart-primary') || '#000000',
    muted: cssVar('--chart-muted') || '#757575',
    surface: cssVar('--chart-surface') || '#e7e7e7',
    status: {
      Pending: cssVar('--chart-status-pending') || '#d97706',
      Processing: cssVar('--chart-status-processing') || '#3b82f6',
      Shipped: cssVar('--chart-status-shipped') || '#6366f1',
      Delivered: cssVar('--chart-status-delivered') || '#10b981',
      Cancelled: cssVar('--chart-status-cancelled') || '#ef4444'
    }
  };

  const fontFamily = cssVar('--font-body') || 'Inter, sans-serif';

  Chart.defaults.font.family = fontFamily;
  Chart.defaults.color = colors.muted;
  Chart.defaults.borderColor = colors.surface;

  const sharedScaleOptions = {
    grid: { color: colors.surface },
    ticks: { color: colors.muted, font: { size: 11 } }
  };

  const dailyRevenueEl = document.getElementById('dailyRevenueChart');
  if (dailyRevenueEl && config.dailyRevenue) {
    new Chart(dailyRevenueEl, {
      type: 'line',
      data: {
        labels: config.dailyRevenue.labels,
        datasets: [{
          label: 'Revenue',
          data: config.dailyRevenue.values,
          borderColor: colors.accent,
          backgroundColor: 'rgba(59, 130, 246, 0.12)',
          borderWidth: 2,
          pointBackgroundColor: colors.primary,
          pointBorderColor: colors.accent,
          pointRadius: 4,
          pointHoverRadius: 6,
          fill: true,
          tension: 0.35
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            callbacks: {
              label: function (ctx) {
                return ' $' + Number(ctx.raw).toLocaleString();
              }
            }
          }
        },
        scales: {
          x: sharedScaleOptions,
          y: {
            ...sharedScaleOptions,
            beginAtZero: true,
            ticks: {
              ...sharedScaleOptions.ticks,
              callback: function (value) {
                return '$' + value;
              }
            }
          }
        }
      }
    });
  }

  const orderStatusEl = document.getElementById('orderStatusChart');
  if (orderStatusEl && config.orderStatus) {
    const statusColors = config.orderStatus.labels.map(function (label) {
      return colors.status[label] || colors.accent;
    });

    new Chart(orderStatusEl, {
      type: 'doughnut',
      data: {
        labels: config.orderStatus.labels,
        datasets: [{
          data: config.orderStatus.values,
          backgroundColor: statusColors,
          borderColor: cssVar('--white') || '#ffffff',
          borderWidth: 2,
          hoverOffset: 6
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        cutout: '62%',
        plugins: {
          legend: {
            position: 'bottom',
            labels: {
              boxWidth: 12,
              padding: 16,
              font: { size: 11 }
            }
          }
        }
      }
    });
  }

  const topProductsEl = document.getElementById('topProductsChart');
  if (topProductsEl && config.topProducts) {
    new Chart(topProductsEl, {
      type: 'bar',
      data: {
        labels: config.topProducts.labels,
        datasets: [{
          label: 'Units Sold',
          data: config.topProducts.values,
          backgroundColor: colors.primary,
          borderRadius: 0,
          barThickness: 18
        }]
      },
      options: {
        indexAxis: 'y',
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false }
        },
        scales: {
          x: {
            ...sharedScaleOptions,
            beginAtZero: true
          },
          y: {
            ...sharedScaleOptions,
            grid: { display: false }
          }
        }
      }
    });
  }

  const categoryRevenueEl = document.getElementById('categoryRevenueChart');
  if (categoryRevenueEl && config.categoryRevenue) {
    new Chart(categoryRevenueEl, {
      type: 'bar',
      data: {
        labels: config.categoryRevenue.labels,
        datasets: [{
          label: 'Revenue',
          data: config.categoryRevenue.values,
          backgroundColor: [colors.primary, colors.accent, colors.muted],
          borderRadius: 0,
          maxBarThickness: 64
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            callbacks: {
              label: function (ctx) {
                return ' $' + Number(ctx.raw).toLocaleString();
              }
            }
          }
        },
        scales: {
          x: {
            ...sharedScaleOptions,
            grid: { display: false }
          },
          y: {
            ...sharedScaleOptions,
            beginAtZero: true,
            ticks: {
              ...sharedScaleOptions.ticks,
              callback: function (value) {
                return '$' + Number(value).toLocaleString();
              }
            }
          }
        }
      }
    });
  }
})();
