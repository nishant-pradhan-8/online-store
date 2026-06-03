(function () {
  'use strict';

  function initCarousel(rowSelector, prevSelector, nextSelector) {
    var row = document.querySelector(rowSelector);
    if (!row) return;

    var prev = document.querySelector(prevSelector);
    var next = document.querySelector(nextSelector);
    var scrollAmount = 0;

    function getScrollStep() {
      var card = row.querySelector('.product-card');
      if (!card) return 300;
      var gap = parseInt(getComputedStyle(row).gap, 10) || 16;
      return card.offsetWidth + gap;
    }

    if (prev) {
      prev.addEventListener('click', function () {
        scrollAmount = getScrollStep();
        row.scrollBy({ left: -scrollAmount, behavior: 'smooth' });
      });
    }

    if (next) {
      next.addEventListener('click', function () {
        scrollAmount = getScrollStep();
        row.scrollBy({ left: scrollAmount, behavior: 'smooth' });
      });
    }
  }

  function initFilterTabs() {
    var tabs = document.querySelectorAll('.filter-tabs a');
    tabs.forEach(function (tab) {
      tab.addEventListener('click', function (e) {
        e.preventDefault();
        tabs.forEach(function (t) { t.classList.remove('active'); });
        tab.classList.add('active');
      });
    });
  }

  document.addEventListener('DOMContentLoaded', function () {
    initCarousel('.product-row--new', '.carousel-btn--new-prev', '.carousel-btn--new-next');
    initFilterTabs();
  });
})();
