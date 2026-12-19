/* ── Zoomable Mermaid diagrams ──────────────────────────────────
   Renders every ```mermaid block (pre.pe-diagram) and adds zoom,
   pan, reset and fullscreen. Drag pans the diagram; the mouse
   wheel zooms only in fullscreen, so page scrolling stays intact.
──────────────────────────────────────────────────────────────── */

(function () {
  const lineColor = '#e2e8f0';

  mermaid.initialize({
    startOnLoad: false,
    securityLevel: 'strict',
    theme: 'dark',
    themeVariables: {
      fontFamily: 'DM Sans, sans-serif',
      lineColor: lineColor,
      textColor: lineColor,
      primaryTextColor: lineColor,
      primaryColor: '#2a3045',
      primaryBorderColor: '#7f9cf5'
    }
  });

  function button(label, title, action) {
    const element = document.createElement('button');
    element.type = 'button';
    element.textContent = label;
    element.title = title;
    element.setAttribute('aria-label', title);
    element.addEventListener('click', action);
    return element;
  }

  function canvasHeight(canvas, svg) {
    const box = svg.viewBox.baseVal;
    if (!box || !box.width) {
      return 400;
    }
    const scale = Math.min(1, canvas.clientWidth / box.width);
    return Math.max(240, Math.min(box.height * scale + 16, window.innerHeight * 0.75));
  }

  function attachZoom(figure) {
    const canvas = figure.querySelector('.pe-diagram-canvas');
    const svg = canvas.querySelector('svg');
    svg.removeAttribute('style');
    svg.setAttribute('width', '100%');
    svg.setAttribute('height', '100%');
    canvas.style.height = canvasHeight(canvas, svg) + 'px';

    const zoom = svgPanZoom(svg, {
      zoomEnabled: true,
      mouseWheelZoomEnabled: false,
      dblClickZoomEnabled: true,
      controlIconsEnabled: false,
      fit: true,
      center: true,
      minZoom: 0.5,
      maxZoom: 20,
      zoomScaleSensitivity: 0.3
    });

    const reset = () => {
      zoom.resize();
      zoom.fit();
      // never enlarge a diagram beyond its natural size
      const realZoom = zoom.getSizes().realZoom;
      if (realZoom > 1) {
        zoom.zoomBy(1 / realZoom);
      }
      zoom.center();
    };
    const toolbar = figure.querySelector('.pe-diagram-toolbar');
    toolbar.append(
      button('+', 'Zoom in', () => zoom.zoomIn()),
      button('\u2212', 'Zoom out', () => zoom.zoomOut()),
      button('\u21BA', 'Reset', reset),
      button('\u26F6', 'Fullscreen', () => {
        if (document.fullscreenElement) {
          document.exitFullscreen();
        } else {
          figure.requestFullscreen();
        }
      })
    );
    reset();

    figure.addEventListener('fullscreenchange', () => {
      if (document.fullscreenElement === figure) {
        canvas.style.height = '';
        zoom.enableMouseWheelZoom();
      } else {
        canvas.style.height = canvasHeight(canvas, svg) + 'px';
        zoom.disableMouseWheelZoom();
      }
      reset();
    });
  }

  // Mermaid stores the tooltip of a click line in a title attribute, which browsers do not show on SVG elements
  function attachTooltips(figure) {
    const canvas = figure.querySelector('.pe-diagram-canvas');
    const tooltip = document.createElement('div');
    tooltip.className = 'pe-diagram-tooltip';
    tooltip.setAttribute('role', 'tooltip');
    figure.append(tooltip);
    const hide = () => tooltip.classList.remove('pe-diagram-tooltip--visible');

    canvas.querySelectorAll('svg [title]').forEach((element) => {
      const text = element.getAttribute('title');
      element.removeAttribute('title');
      element.addEventListener('mouseenter', () => {
        tooltip.textContent = text;
        const frame = figure.getBoundingClientRect();
        const node = element.getBoundingClientRect();
        const width = tooltip.offsetWidth;
        const height = tooltip.offsetHeight;
        const left = node.left + node.width / 2 - frame.left - width / 2;
        let top = node.bottom - frame.top + 6;
        if (top + height > frame.height && node.top - frame.top - height - 6 > 0) {
          top = node.top - frame.top - height - 6;
        }
        tooltip.style.left = Math.max(4, Math.min(left, frame.width - width - 4)) + 'px';
        tooltip.style.top = top + 'px';
        tooltip.classList.add('pe-diagram-tooltip--visible');
      });
      element.addEventListener('mouseleave', hide);
    });
    canvas.addEventListener('mousedown', hide);
  }

  async function render() {
    const blocks = document.querySelectorAll('pre.pe-diagram');
    if (!blocks.length) {
      return;
    }
    // Mermaid sizes the nodes by the measured label width; measured before the web font loads, labels are clipped
    try {
      await document.fonts.load('16px "DM Sans"');
      await document.fonts.ready;
    } catch (error) {
      // render with the fallback font
    }
    let index = 0;
    for (const block of blocks) {
      const { svg } = await mermaid.render('pe-diagram-' + index++, block.textContent);
      const figure = document.createElement('div');
      figure.className = 'pe-diagram';
      figure.innerHTML =
        '<div class="pe-diagram-toolbar"></div>' +
        '<div class="pe-diagram-canvas">' + svg + '</div>';
      block.replaceWith(figure);
      attachZoom(figure);
      attachTooltips(figure);
    }
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', render);
  } else {
    render();
  }
})();
