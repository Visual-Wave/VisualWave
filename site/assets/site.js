(function () {
  // Words that depend on the page language are data attributes on <html>.
  var words = document.documentElement.dataset;

  // Copy buttons. The label changes only after the clipboard accepted the text.
  document.querySelectorAll('[data-copy]').forEach(function (button) {
    button.hidden = !navigator.clipboard;
    button.addEventListener('click', function () {
      var source = document.getElementById(button.dataset.copy);
      var label = button.textContent;
      navigator.clipboard.writeText(source.textContent).then(
        function () { button.textContent = words.copied; },
        function () { button.textContent = words.copyFailed; }
      ).then(function () {
        setTimeout(function () { button.textContent = label; }, 1600);
      });
    });
  });

  // Script viewer: one step open, its screen on the stage.
  var viewer = document.querySelector('[data-viewer]');
  if (viewer) {
    var steps = Array.prototype.slice.call(viewer.querySelectorAll('.step'));
    var list = document.createElement('div');
    var stage = document.createElement('div');
    stage.className = 'viewer-stage';
    stage.setAttribute('aria-live', 'polite');
    var panels = steps.map(function (step, index) {
      var heading = step.querySelector('h3');
      var button = document.createElement('button');
      button.type = 'button';
      button.textContent = heading.textContent;
      heading.textContent = '';
      heading.appendChild(button);
      var figure = step.querySelector('figure');
      var code = step.querySelector('pre');
      code.id = 'step-code-' + index;
      button.setAttribute('aria-controls', code.id);
      stage.appendChild(figure);
      list.appendChild(step);
      button.addEventListener('click', function () { show(index); });
      return { button: button, code: code, figure: figure };
    });
    function show(active) {
      panels.forEach(function (panel, index) {
        var on = index === active;
        panel.button.setAttribute('aria-expanded', String(on));
        panel.code.hidden = !on;
        panel.figure.hidden = !on;
      });
    }
    viewer.appendChild(list);
    viewer.appendChild(stage);
    viewer.classList.add('on');
    show(0);
  }

  // Manual search over every page section.
  var input = document.querySelector('.search input');
  var results = document.querySelector('.search-results');
  if (input && results && window.VW_SEARCH) {
    input.closest('.search').hidden = false;
    var render = function () {
      var query = input.value.trim().toLowerCase();
      results.textContent = '';
      if (!query) { results.hidden = true; return; }
      var hits = window.VW_SEARCH.filter(function (entry) {
        return (entry.title + ' ' + entry.heading + ' ' + entry.text).toLowerCase().indexOf(query) >= 0;
      }).slice(0, 8);
      hits.forEach(function (entry) {
        var item = document.createElement('li');
        var link = document.createElement('a');
        link.href = entry.url;
        link.textContent = entry.heading || entry.title;
        var where = document.createElement('small');
        where.textContent = entry.title;
        link.appendChild(where);
        item.appendChild(link);
        results.appendChild(item);
      });
      if (!hits.length) {
        var none = document.createElement('li');
        none.className = 'none';
        none.textContent = words.noResults.replace('{q}', input.value.trim());
        results.appendChild(none);
      }
      results.hidden = false;
    };
    input.addEventListener('input', render);
    input.addEventListener('focus', render);
    document.addEventListener('keydown', function (event) {
      if (event.key === 'Escape') results.hidden = true;
    });
    document.addEventListener('click', function (event) {
      if (!event.target.closest('.search')) results.hidden = true;
    });
  }

  // The language menu closes like any other menu.
  var languages = document.querySelector('.lang');
  if (languages) {
    document.addEventListener('keydown', function (event) {
      if (event.key === 'Escape' && languages.open) {
        languages.open = false;
        languages.querySelector('summary').focus();
      }
    });
    document.addEventListener('click', function (event) {
      if (!languages.contains(event.target)) languages.open = false;
    });
  }

  // The table of contents is a closed disclosure on narrow screens, and always open on wide ones.
  var toc = document.querySelector('.side details');
  if (toc) {
    var narrow = window.matchMedia('(max-width: 60rem)');
    var fit = function () { toc.open = !narrow.matches; };
    narrow.addEventListener('change', fit);
    fit();
  }
})();
