(function () {
  "use strict";

  var LAYOUT = {
    desktop: { radius: 105, spread: 90, bend: 105, approach: -1, anchor: 0.46, mouthX: 0.505, mouthY: 0.266 },
    mobile: { radius: 65, spread: 52, bend: 105, approach: -1, anchor: 0.46, mouthX: 0.505, mouthY: 0.266 },
  };

  function px(n) {
    return n.toFixed(2);
  }

  function curveTailPath(x, y, bw, bh, mx, my, cfg) {
    var ax = x + bw * cfg.anchor;
    var by = y + bh;
    var side = cfg.approach || 1;
    var dist = cfg.bend || 80;
    var p0 = [ax, by - 30];
    var p1 = [ax + side * (cfg.curve1 || 0), by + (my - by) * 0.65];
    var p2 = [mx + side * dist, my + 8];
    var p3 = [mx, my];
    var left = [];
    var right = [];
    var i;
    for (i = 0; i <= 60; i++) {
      var t = i / 60;
      var u = 1 - t;
      var px0 =
        u * u * u * p0[0] + 3 * u * u * t * p1[0] + 3 * u * t * t * p2[0] + t * t * t * p3[0];
      var py0 =
        u * u * u * p0[1] + 3 * u * u * t * p1[1] + 3 * u * t * t * p2[1] + t * t * t * p3[1];
      var dx =
        3 * u * u * (p1[0] - p0[0]) + 6 * u * t * (p2[0] - p1[0]) + 3 * t * t * (p3[0] - p2[0]);
      var dy =
        3 * u * u * (p1[1] - p0[1]) + 6 * u * t * (p2[1] - p1[1]) + 3 * t * t * (p3[1] - p2[1]);
      var len = Math.hypot(dx, dy) || 1;
      var width = (cfg.spread / 2) * Math.pow(1 - t, 0.9);
      left.push([px0 - (dy / len) * width, py0 + (dx / len) * width]);
      right.push([px0 + (dy / len) * width, py0 - (dx / len) * width]);
    }
    var pts = left.concat(right.reverse());
    return (
      "M " +
      pts
        .map(function (v) {
          return px(v[0]) + " " + px(v[1]);
        })
        .join(" L ") +
      " Z"
    );
  }

  function mouthPoint(lob, cfg, rootRect) {
    var r = lob.getBoundingClientRect();
    var mx = r.left - rootRect.left + r.width * cfg.mouthX;
    var my = r.top - rootRect.top + r.height * cfg.mouthY;
    return [mx, my];
  }

  function drawFigure(root) {
    var layoutKey = root.getAttribute("data-ll-g78-coach-layout") || "desktop";
    var cfg = LAYOUT[layoutKey] || LAYOUT.desktop;
    var svg = root.querySelector(".ll-g78-coach-bubble-svg");
    var bubble = root.querySelector(".bubble--variant-a");
    var lob = root.querySelector(".lob");
    if (!svg || !bubble || !lob) {
      return;
    }

    var rootRect = root.getBoundingClientRect();
    var w = Math.max(root.scrollWidth, rootRect.width);
    var h = Math.max(root.scrollHeight, rootRect.height);
    if (w < 8 || h < 8) {
      return;
    }

    var b = bubble.getBoundingClientRect();
    var x = b.left - rootRect.left;
    var y = b.top - rootRect.top;
    var bw = b.width;
    var bh = b.height;
    var mouth = mouthPoint(lob, cfg, rootRect);
    var mx = mouth[0];
    var my = mouth[1];
    var r = Math.min(cfg.radius, bh / 2, bw / 2);
    var tail = curveTailPath(x, y, bw, bh, mx, my, cfg);
    var shapes =
      '<rect x="' +
      px(x) +
      '" y="' +
      px(y) +
      '" width="' +
      px(bw) +
      '" height="' +
      px(bh) +
      '" rx="' +
      px(r) +
      '" ry="' +
      px(r) +
      '"/><path d="' +
      tail +
      '"/>';

    svg.setAttribute("width", String(w));
    svg.setAttribute("height", String(h));
    svg.setAttribute("viewBox", "0 0 " + px(w) + " " + px(h));
    svg.innerHTML =
      '<defs><filter id="ll-g78-bubble-shadow" x="-10%" y="-10%" width="120%" height="130%">' +
      '<feDropShadow dx="0" dy="7" stdDeviation="9" flood-color="#0a2044" flood-opacity="0.12"/></filter></defs>' +
      '<g filter="url(#ll-g78-bubble-shadow)">' +
      '<g fill="#0a2044" stroke="#0a2044" stroke-width="2.6" stroke-linejoin="round">' +
      shapes +
      "</g>" +
      '<g fill="#FFFDF8">' +
      shapes +
      "</g></g>";
    root.setAttribute("data-ll-g78-coach-bubble-ready", "1");
  }

  function redrawAll() {
    document.querySelectorAll("[data-ll-g78-coach-bubble]").forEach(drawFigure);
  }

  function scheduleRedraw() {
    if (window.requestAnimationFrame) {
      window.requestAnimationFrame(redrawAll);
    } else {
      setTimeout(redrawAll, 0);
    }
  }

  function init() {
    if (!document.querySelector(".ll-g78-shell")) {
      return;
    }
    scheduleRedraw();
    window.addEventListener("resize", scheduleRedraw);
    document.querySelectorAll(".lob").forEach(function (img) {
      if (!img.complete) {
        img.addEventListener("load", scheduleRedraw, { once: true });
      }
    });
    if (typeof ResizeObserver !== "undefined") {
      var ro = new ResizeObserver(scheduleRedraw);
      document.querySelectorAll("[data-ll-g78-coach-bubble]").forEach(function (el) {
        ro.observe(el);
      });
    }
    document.fonts &&
      document.fonts.ready &&
      document.fonts.ready.then(scheduleRedraw).catch(function () {});
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }

  window.llG78CoachBubbleRedraw = scheduleRedraw;
})();