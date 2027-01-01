(function () {
  "use strict";

  function cl(el) {
    if (window.jobsyDomSafe && typeof window.jobsyDomSafe.classList === "function") {
      return window.jobsyDomSafe.classList(el);
    }
    return el && el.classList ? el.classList : null;
  }

  function clAdd(el, name) {
    if (window.jobsyDomSafe && typeof window.jobsyDomSafe.addClass === "function") {
      window.jobsyDomSafe.addClass(el, name);
      return;
    }
    var list = cl(el);
    if (list) list.add(name);
  }

  function clRemove(el, name) {
    if (window.jobsyDomSafe && typeof window.jobsyDomSafe.removeClass === "function") {
      window.jobsyDomSafe.removeClass(el, name);
      return;
    }
    var list = cl(el);
    if (list) list.remove(name);
  }

  function clToggle(el, name, on) {
    if (window.jobsyDomSafe && typeof window.jobsyDomSafe.toggleClass === "function") {
      window.jobsyDomSafe.toggleClass(el, name, on);
      return;
    }
    var list = cl(el);
    if (list) list.toggle(name, on);
  }

  function config() {
    return document.getElementById("lobsy-assistant-ssr-config");
  }

  function cfg(key, fallback) {
    var el = config();
    if (!el) return fallback || "";
    var val = el.getAttribute(key);
    return val == null ? (fallback || "") : val;
  }

  function isBusinessCoach() {
    return cfg("data-business", "") === "1" || !!document.querySelector('[data-ssr-coach="business"]');
  }

  function isOnboardingV3() {
    return !!document.querySelector(".lobsy-coach-dock--onboarding-b");
  }

  function coachAvatarUrl() {
    return cfg("data-coach-avatar-url", "/images/brand/lobsy-coach-b-avatar.png");
  }

  function warmBootEnabled() {
    return cfg("data-warm", "1") !== "0";
  }

  function syncBottomNavHeight() {
    var nav = document.querySelector(
      '.bottom-nav[data-testid="candidate-bottom-nav-ssr"], nav.bottom-nav, .bottom-nav, nav.sch-bottom-nav'
    );
    if (!nav || !nav.isConnected) return;
    var style = window.getComputedStyle(nav);
    if (style.display === "none" || style.visibility === "hidden") return;
    var h = Math.ceil(nav.getBoundingClientRect().height);
    if (h > 0) {
      document.documentElement.style.setProperty("--bottom-nav-h", h + "px");
    }
  }

  function syncStickyFooterHeights() {
    var root = document.documentElement;
    var max = 0;
    var profileSaveH = 0;
    function consider(el) {
      if (!el || !el.isConnected) return;
      var style = window.getComputedStyle(el);
      if (style.display === "none" || style.visibility === "hidden") return;
      var h = Math.ceil(el.getBoundingClientRect().height);
      if (h > max) max = h;
      return h;
    }
    document.querySelectorAll("[data-sticky-footer]").forEach(consider);
    document.querySelectorAll(".profile-save-bar").forEach(function (el) {
      if (!el || !el.isConnected) return;
      if (window.getComputedStyle(el).position !== "fixed") return;
      var h = consider(el);
      if (h > profileSaveH) profileSaveH = h;
    });
    root.style.setProperty("--sticky-footer-h", max + "px");
    if (profileSaveH > 0) {
      root.style.setProperty("--profile-save-bar-h", profileSaveH + "px");
    }
  }

  function syncClearance() {
    syncBottomNavHeight();
    syncStickyFooterHeights();
    var dock = document.querySelector(".lobsy-coach-dock[data-ssr-coach]");
    if (!dock) return;
    var btn = dock.querySelector("#lobsy-coach-btn") || dock.querySelector("[data-ssr-coach-open]") || dock;
    var box = btn.getBoundingClientRect();
    if (!box || box.width < 8) return;
    var gap = 12;
    var clear = Math.ceil(window.innerWidth - box.left + gap);
    if (clear < 72) clear = 72;
    document.documentElement.style.setProperty("--lobsy-coach-clear-inline", clear + "px");
  }

  function hasBottomNav() {
    return document.querySelector(".app-shell.has-bottom-nav, .app-shell:has(.bottom-nav)");
  }

  function ensurePanel() {
    var existing = document.getElementById("lobsy-assistant-panel");
    if (existing) return existing;

    var shell = document.createElement("div");
    var business = isBusinessCoach();
    var onboardingV3 = isOnboardingV3();
    shell.className = business
      ? "lobsy-assistant lobsy-assistant--business-panel"
      : "lobsy-assistant lobsy-assistant--coach lobsy-assistant--skin-warm";
    if (onboardingV3) {
      clAdd(shell, "lobsy-assistant--onboarding-v3");
    }

    shell.id = "lobsy-assistant-ssr-shell";
    shell.hidden = true;
    if (hasBottomNav()) clAdd(shell, "has-bottom-nav");

    var brandHtml;
    if (onboardingV3 || (business && cfg("data-coach-avatar-url", ""))) {
      brandHtml =
        '<span class="lobsy-assistant__avatar lobsy-assistant__avatar--coach-b" aria-hidden="true">' +
        '<img src="' +
        coachAvatarUrl() +
        '" alt="" width="48" height="48" decoding="async" /></span>';
    } else if (business) {
      brandHtml =
        '<span class="lobsy-assistant__avatar lobsy-assistant__avatar--business" aria-hidden="true">' +
        '<img src="/brand/svg/lobsy-monochroom-wit.svg" alt="" width="24" height="24" decoding="async" /></span>';
    } else {
      brandHtml =
        '<img class="lobsy-assistant__avatar" src="/brand/svg/lobsy-merkteken.svg" alt="" width="40" height="40" decoding="async" />';
    }

    var gripHtml = onboardingV3 ? '<div class="lobsy-assistant__sheet-grip" aria-hidden="true"></div>' : "";
    var scrimHtml =
      '<button type="button" class="lobsy-assistant__scrim" data-ssr-assistant-scrim hidden aria-label="' +
      (cfg("data-close", "Close") || "Close") +
      '"></button>';

    shell.innerHTML =
      scrimHtml +
      '<div id="lobsy-assistant-panel" class="lobsy-assistant__panel" data-ssr-coach-panel role="dialog" aria-modal="' +
      (onboardingV3 ? "true" : "false") +
      '" aria-labelledby="lobsy-assistant-title" tabindex="-1">' +
      gripHtml +
      '<header class="lobsy-assistant__header">' +
      '<div class="lobsy-assistant__brand">' +
      brandHtml +
      "<div><h2 id=\"lobsy-assistant-title\"></h2><p class=\"lobsy-assistant__lead\"></p></div>" +
      "</div>" +
      '<div class="lobsy-assistant__header-actions">' +
      '<button type="button" class="lobsy-assistant__icon-btn" data-ssr-assistant-new aria-label="">+</button>' +
      '<button type="button" class="lobsy-assistant__icon-btn" data-ssr-assistant-close aria-label="">×</button>' +
      "</div></header>" +
      '<p class="lobsy-assistant__context" data-ssr-assistant-context hidden role="status"></p>' +
      '<div class="lobsy-assistant__chat" data-ssr-assistant-chat></div>' +
      '<div class="lobsy-assistant__chips" data-ssr-assistant-chips></div>' +
      '<div class="lobsy-assistant__actions" data-ssr-assistant-action-links></div>' +
      '<form class="lobsy-assistant__compose" data-ssr-assistant-form>' +
      '<label class="visually-hidden" for="lobsy-assistant-input"></label>' +
      '<div class="lobsy-assistant__compose-row">' +
      '<textarea id="lobsy-assistant-input" rows="1" maxlength="2000"></textarea>' +
      '<button type="submit" class="lobsy-assistant__send" aria-label="">→</button>' +
      "</div></form>" +
      '<p class="lobsy-assistant__disclaimer"></p>' +
      "</div>";

    document.body.appendChild(shell);

    shell.querySelector("#lobsy-assistant-title").textContent = cfg("data-title", "Lobsy");
    shell.querySelector(".lobsy-assistant__lead").textContent = cfg("data-subtitle", "");
    shell.querySelector("[data-ssr-assistant-close]").setAttribute("aria-label", cfg("data-close", "Close"));
    shell.querySelector("[data-ssr-assistant-new]").setAttribute("aria-label", cfg("data-new-chat", "New chat"));
    var sendBtn = shell.querySelector(".lobsy-assistant__send");
    if (business) {
      sendBtn.setAttribute("aria-label", cfg("data-send", "Send"));
      sendBtn.innerHTML = '<span aria-hidden="true">→</span>';
    } else {
      sendBtn.textContent = cfg("data-send", "Send");
    }
    shell.querySelector("#lobsy-assistant-input").placeholder = cfg("data-placeholder", "");
    var disclaimer = shell.querySelector(".lobsy-assistant__disclaimer");
    disclaimer.textContent = cfg("data-disclaimer", "") + " ";
    if (business) {
      var about = document.createElement("a");
      about.className = "auth-link";
      about.href = "/gebruiksvoorwaarden";
      about.target = "_blank";
      about.rel = "noopener";
      about.textContent = cfg("data-disclaimer-link", "");
      disclaimer.appendChild(about);
    }

    var closeBtn = shell.querySelector("[data-ssr-assistant-close]");
    if (closeBtn && closeBtn.dataset.ssrCloseBound !== "1") {
      closeBtn.dataset.ssrCloseBound = "1";
      closeBtn.addEventListener("click", function (ev) {
        ev.preventDefault();
        ev.stopPropagation();
        setOpen(false);
      });
    }

    return shell.querySelector("#lobsy-assistant-panel");
  }

  var state = {
    open: false,
    busy: false,
    started: false,
    messages: []
  };

  function syncDockOpenClass() {
    var dock = document.querySelector(".lobsy-coach-dock[data-ssr-coach]");
    if (!dock) return;
    clToggle(dock, "lobsy-coach-dock--chat-open", state.open);
  }

  function setOpen(on) {
    state.open = !!on;
    var btn =
      document.getElementById("lobsy-coach-btn") ||
      document.getElementById("lobsy-assistant-launcher-btn") ||
      document.querySelector("[data-ssr-coach-open]");
    if (btn) btn.setAttribute("aria-expanded", state.open ? "true" : "false");
    syncDockOpenClass();
    if (state.open) {
      var panel = ensurePanel();
      var shell = document.getElementById("lobsy-assistant-ssr-shell");
      if (shell) {
        shell.hidden = false;
        clAdd(shell, "is-open");
        var scrim = shell.querySelector("[data-ssr-assistant-scrim]");
        if (scrim) scrim.hidden = false;
      }
      if (isOnboardingV3()) {
        clAdd(document.documentElement, "lobsy-coach-sheet-open");
      }
      panel.focus();
      return;
    }
    var shell = document.getElementById("lobsy-assistant-ssr-shell");
    if (shell) {
      shell.hidden = true;
      clRemove(shell, "is-open");
        var scrimClose = shell.querySelector("[data-ssr-assistant-scrim]");
        if (scrimClose) scrimClose.hidden = true;
    }
    if (isOnboardingV3()) {
      clRemove(document.documentElement, "lobsy-coach-sheet-open");
    }
  }

  function bindReadAloudButtons(root) {
    if (!root) return;
    root.querySelectorAll("[data-read-aloud-text]").forEach(function (btn) {
      if (btn.getAttribute("data-read-aloud-bound") === "1") return;
      btn.setAttribute("data-read-aloud-bound", "1");
      btn.addEventListener("click", function () {
        var text = btn.getAttribute("data-read-aloud-text") || "";
        var lang = cfg("data-lang", document.documentElement.lang || "nl");
        if (!text || !window.lobsyReadAloud || typeof window.lobsyReadAloud.speak !== "function") return;
        window.lobsyReadAloud.speak(text, lang);
      });
    });
  }

  function renderMessages() {
    var chat = document.querySelector("[data-ssr-assistant-chat]");
    if (!chat) return;
    chat.innerHTML = "";
    var you = cfg("data-you", "You");
    var bot = cfg("data-bot-name", cfg("data-title", "Lobsy"));
    var business = isBusinessCoach();
    state.messages.forEach(function (msg) {
      var bubble = document.createElement("div");
      bubble.className = "lobsy-assistant__bubble lobsy-assistant__bubble--" + msg.role;
      if (msg.role === "assistant") {
        var headLogo = business
          ? '<span class="lobsy-assistant__bubble-logo lobsy-assistant__avatar--business" aria-hidden="true">' +
            '<img src="/brand/svg/lobsy-monochroom-wit.svg" alt="" width="20" height="20" /></span>'
          : '<img class="lobsy-assistant__bubble-logo" src="/brand/svg/lobsy-merkteken.svg" alt="" width="32" height="32" />';
        bubble.innerHTML =
          '<div class="lobsy-assistant__bubble-head">' + headLogo + "<span>" + bot + "</span></div>";
      } else {
        bubble.innerHTML = '<span class="lobsy-assistant__bubble-role">' + you + "</span>";
      }
      var p = document.createElement("p");
      p.textContent = msg.content;
      bubble.appendChild(p);
      if (msg.role === "assistant" && business && msg.content) {
        var readBtn = document.createElement("button");
        readBtn.type = "button";
        readBtn.className = "read-aloud read-aloud--icon";
        readBtn.setAttribute("data-read-aloud-text", msg.content);
        readBtn.setAttribute("aria-label", cfg("data-read-aloud-aria", ""));
        readBtn.setAttribute("title", cfg("data-read-aloud-play", ""));
        readBtn.innerHTML =
          '<span class="read-aloud__icon" aria-hidden="true">' +
          '<svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" aria-hidden="true">' +
          '<path d="M11 5 6 9H3v6h3l5 4V5Z"/>' +
          '<path d="M15.54 8.46a5 5 0 0 1 0 7.07M19.07 4.93a10 10 0 0 1 0 14.14"/>' +
          "</svg></span>";
        bubble.appendChild(readBtn);
      }
      chat.appendChild(bubble);
    });
    if (state.busy) {
      var typing = document.createElement("div");
      typing.className = "lobsy-assistant__bubble lobsy-assistant__bubble--assistant lobsy-assistant__bubble--typing";
      typing.innerHTML = "<p>" + cfg("data-typing", "…") + "</p>";
      chat.appendChild(typing);
    }
    bindReadAloudButtons(chat);
    chat.scrollTop = chat.scrollHeight;
  }

  function renderChips(chips) {
    var host = document.querySelector("[data-ssr-assistant-chips]");
    if (!host) return;
    host.innerHTML = "";
    (chips || []).forEach(function (chip) {
      var btn = document.createElement("button");
      btn.type = "button";
      btn.className = "lobsy-assistant__chip";
      btn.textContent = chip.label;
      btn.dataset.ssrChipMessage = chip.message;
      host.appendChild(btn);
    });
  }

  function renderActionLinks(actions) {
    var host = document.querySelector("[data-ssr-assistant-action-links]");
    if (!host) return;
    host.innerHTML = "";
    var seen = {};
    var count = 0;
    (actions || []).forEach(function (action) {
      if (count >= 4) return;
      var url = action && (action.url || action.Url);
      if (!url || seen[url]) return;
      seen[url] = true;
      count += 1;
      var btn = document.createElement("button");
      btn.type = "button";
      btn.className = "lobsy-assistant__action";
      var label = action.label || action.Label || url || "→";
      btn.textContent = String(label).trim();
      btn.dataset.ssrActionUrl = url;
      host.appendChild(btn);
    });
  }

  function postChat(payload) {
    return fetch(cfg("data-chat-url", "/api/assistant-client/chat"), {
      method: "POST",
      credentials: "same-origin",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    }).then(function (res) {
      if (!res.ok) throw new Error("chat failed");
      return res.json();
    });
  }

  function showLocalGreeting() {
    state.started = true;
    var greeting = cfg("data-greeting", cfg("data-subtitle", ""));
    if (greeting) {
      state.messages.push({ role: "assistant", content: greeting });
    }
    renderMessages();
  }

  function startChat() {
    state.busy = true;
    renderMessages();
    var pagePath = window.location.pathname + window.location.search;
    if (warmBootEnabled()) {
      return postChat({
        messages: [],
        pagePath: pagePath,
        warm: true
      })
      .then(function (data) {
        var ctx = document.querySelector("[data-ssr-assistant-context]");
        if (ctx) {
          if (data.pageContextLine) {
            ctx.textContent = data.pageContextLine;
            ctx.hidden = false;
          } else {
            ctx.hidden = true;
          }
        }
        if (state.messages.length === 0) {
          state.messages.push({ role: "assistant", content: data.reply || "" });
        }
        renderChips(data.chips || []);
        renderActionLinks(data.actions || []);
      })
      .catch(function () {
        if (state.messages.length === 0) {
          state.messages.push({ role: "assistant", content: cfg("data-greeting", cfg("data-subtitle", "")) });
        }
      })
      .finally(function () {
        state.busy = false;
        state.started = true;
        renderMessages();
      });
    }

    return postChat({
      messages: [],
      pagePath: pagePath,
      warm: false
    })
      .then(function (data) {
        var ctx = document.querySelector("[data-ssr-assistant-context]");
        if (ctx) {
          if (data.pageContextLine) {
            ctx.textContent = data.pageContextLine;
            ctx.hidden = false;
          } else {
            ctx.hidden = true;
          }
        }
        if (state.messages.length === 0) {
          state.messages.push({ role: "assistant", content: data.reply || "" });
        }
        renderChips(data.chips || []);
        renderActionLinks(data.actions || []);
      })
      .catch(function () {
        if (state.messages.length === 0) {
          state.messages.push({ role: "assistant", content: cfg("data-greeting", cfg("data-subtitle", "")) });
        }
      })
      .finally(function () {
        state.busy = false;
        state.started = true;
        renderMessages();
      });
  }

  function sendMessage(text) {
    if (state.busy || !text) return;
    state.messages.push({ role: "user", content: text });
    state.busy = true;
    renderChips([]);
    renderActionLinks([]);
    renderMessages();
    postChat({
      messages: state.messages,
      pagePath: window.location.pathname + window.location.search,
      warm: false
    })
      .then(function (data) {
        state.messages.push({ role: "assistant", content: data.reply || "" });
        var ctx = document.querySelector("[data-ssr-assistant-context]");
        if (ctx && data.pageContextLine) {
          ctx.textContent = data.pageContextLine;
          ctx.hidden = false;
        }
        if (data.chips && data.chips.length) {
          renderChips(data.chips);
        } else {
          renderChips([]);
        }
        renderActionLinks(data.actions || []);
      })
      .catch(function () {
        state.messages.pop();
      })
      .finally(function () {
        state.busy = false;
        renderMessages();
      });
  }

  function bind() {
    if (document.documentElement.dataset.ssrCoachBound === "1") return;
    document.documentElement.dataset.ssrCoachBound = "1";

    document.body.addEventListener("click", function (ev) {
      var open = ev.target.closest("[data-ssr-coach-open]");
      if (open) {
        ev.preventDefault();
        if (state.open) {
          setOpen(false);
          return;
        }
        setOpen(true);
        if (!state.started) startChat();
        return;
      }

      var scrim = ev.target.closest("[data-ssr-assistant-scrim]");
      if (scrim) {
        ev.preventDefault();
        setOpen(false);
        return;
      }

      var close = ev.target.closest("[data-ssr-assistant-close]");
      if (close) {
        ev.preventDefault();
        setOpen(false);
        return;
      }
      var fresh = ev.target.closest("[data-ssr-assistant-new]");
      if (fresh) {
        ev.preventDefault();
        state.messages = [];
        state.started = false;
        startChat();
      }
    });

    document.addEventListener("keydown", function (ev) {
      if (ev.key === "Escape" && state.open) setOpen(false);
    });

    document.addEventListener(
      "submit",
      function (ev) {
        var form = ev.target;
        if (!form || !form.matches || !form.matches("[data-ssr-assistant-form]")) return;
        ev.preventDefault();
        var input = document.getElementById("lobsy-assistant-input");
        if (!input) return;
        var text = (input.value || "").trim();
        if (!text) return;
        input.value = "";
        sendMessage(text);
      },
      true
    );

    document.body.addEventListener("click", function (ev) {
      var chip = ev.target.closest("[data-ssr-assistant-chips] .lobsy-assistant__chip");
      if (chip && !chip.disabled) {
        ev.preventDefault();
        var msg = chip.dataset.ssrChipMessage || (chip.textContent || "").trim();
        if (msg) sendMessage(msg);
        return;
      }
      var link = ev.target.closest("[data-ssr-assistant-action-links] .lobsy-assistant__action");
      if (!link || link.disabled) return;
      ev.preventDefault();
      var url = link.dataset.ssrActionUrl;
      if (url) window.location.assign(url);
    });

    syncClearance();
    window.addEventListener("resize", syncClearance);
  function observeStickySizing() {
    if (typeof ResizeObserver !== "function") return;
    var ro = new ResizeObserver(syncClearance);
    var nav = document.querySelector(
      '.bottom-nav[data-testid="candidate-bottom-nav-ssr"], nav.bottom-nav, .bottom-nav'
    );
    if (nav) ro.observe(nav);
    document.querySelectorAll(".profile-save-bar").forEach(function (el) {
      ro.observe(el);
    });
  }
    observeStickySizing();
  }

  window.jobsyCoachDock = window.jobsyCoachDock || {};
  window.jobsyCoachDock.syncBottomNavHeight = syncBottomNavHeight;
  window.jobsyCoachDock.syncStickyFooters = syncStickyFooterHeights;
  window.jobsyCoachDock.syncClearance = syncClearance;

  function bindOnboardingBubble() {
    var dock = document.querySelector(".lobsy-coach-dock--onboarding-b");
    if (!dock || dock.dataset.obBubbleBound === "1") return;
    dock.dataset.obBubbleBound = "1";
    var bubble = dock.querySelector("[data-ob-coach-bubble]");
    if (!bubble) return;

    var dismiss = function () {
      clAdd(dock, "lobsy-coach-dock--bubble-dismissed");
    };

    var mobile = window.matchMedia("(max-width: 1023px)").matches;
    if (!mobile) {
      document.addEventListener(
        "pointerdown",
        function (ev) {
          if (ev.button !== 0) return;
          if (
            ev.target.closest(
              ".ob-wizard--v3, .ob-v3-layout, .ob-v3-welcome, .ob-v3-dfoot [data-testid=onboarding-back], .ob-v3-dfoot [data-testid=onboarding-next], .ob-wizard__consent"
            )
          ) {
            dismiss();
            var shell = document.getElementById("lobsy-assistant-ssr-shell");
            if (shell) shell.hidden = true;
          }
        },
        true
      );
      return;
    }

    window.setTimeout(dismiss, 5000);
    document.addEventListener(
      "pointerdown",
      function (ev) {
        if (ev.target.closest(".lobsy-coach-dock--onboarding-b")) return;
        dismiss();
      },
      { once: true, capture: true }
    );
    document.addEventListener(
      "keydown",
      function () {
        dismiss();
      },
      { once: true, capture: true }
    );
  }

  function boot() {
    bind();
    bindOnboardingBubble();
    if (!document.querySelector("[data-ssr-coach]")) {
      var retry = 0;
      var timer = setInterval(function () {
        retry += 1;
        if (document.querySelector("[data-ssr-coach]") || retry > 40) {
          clearInterval(timer);
          syncClearance();
        }
      }, 250);
    } else {
      syncClearance();
    }
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }
})();
