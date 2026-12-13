// Page around the Unity build. Plain JS, no libraries.
(function () {
  "use strict";

  var CAMERA_EVENT = "ON_CameraFeed_CLICK";
  var LOG_LIMIT = 8;
  var unityInstance = null;

  function byId(id) { return document.getElementById(id); }

  function setText(id, text) {
    var el = byId(id);
    if (el) el.textContent = text;
  }

  function clock(date) {
    return date.toLocaleTimeString([], { hour: "2-digit", minute: "2-digit", second: "2-digit", hour12: false });
  }

  // ---- Event log ----

  function log(direction, name, payload) {
    var list = byId("event-log");
    if (!list) return;

    var empty = list.querySelector(".log__empty");
    if (empty) empty.remove();

    var item = document.createElement("li");
    var time = document.createElement("span");
    time.className = "log__time";
    time.textContent = clock(new Date());
    var label = document.createElement("span");
    label.className = "log__name log__name--" + direction;
    label.textContent = (direction === "in" ? "Unity → page  " : "page → Unity  ") + name;
    var body = document.createElement("span");
    body.className = "log__payload";
    body.textContent = payload === undefined ? "" : JSON.stringify(payload);
    item.append(time, label, body);

    list.prepend(item);
    while (list.children.length > LOG_LIMIT) list.lastElementChild.remove();
  }

  function showEmptyLog() {
    var list = byId("event-log");
    if (!list || list.children.length) return;
    var item = document.createElement("li");
    item.className = "log__empty";
    item.textContent = "No events yet. Click a CCTV icon in the twin, or use the buttons above.";
    list.append(item);
  }

  // ---- Commands to Unity ----

  function send(method, arg) {
    if (!unityInstance) return;
    if (arg === undefined) unityInstance.SendMessage("WebBridge", method);
    else unityInstance.SendMessage("WebBridge", method, arg);
    log("out", method, arg === undefined ? undefined : { arg: arg });
  }

  function bindCommands() {
    var buttons = document.querySelectorAll("[data-command]");
    buttons.forEach(function (button) {
      button.addEventListener("click", function () {
        send(button.dataset.command, button.dataset.arg);
      });
    });
  }

  function enableCommands() {
    document.querySelectorAll("[data-command]").forEach(function (button) { button.disabled = false; });
  }

  // ---- Camera feed drawer (optional on the page) ----

  var feed = {
    drawer: null,
    canvas: null,
    context: null,
    frame: 0,
    running: false,
    lastTick: 0
  };

  function openDrawer(detail) {
    if (!feed.drawer) return;

    setText("feed-camera", detail.cameraId || "-");
    setText("feed-label", detail.label || "-");
    setText("feed-zone", detail.zoneId || "-");
    setText("feed-angles", formatAngle(detail.pitch) + " / " + formatAngle(detail.yaw));
    setText("feed-time", detail.timestamp ? new Date(detail.timestamp).toLocaleString() : "-");
    setText("feed-url", detail.streamUrl || "-");

    feed.drawer.classList.add("drawer--open");
    feed.drawer.setAttribute("aria-hidden", "false");
    if (!feed.running) {
      feed.running = true;
      requestAnimationFrame(drawFeed);
    }
  }

  function closeDrawer() {
    if (!feed.drawer) return;
    feed.drawer.classList.remove("drawer--open");
    feed.drawer.setAttribute("aria-hidden", "true");
    feed.running = false;
  }

  function formatAngle(value) {
    return typeof value === "number" ? value.toFixed(1) + "°" : "-";
  }

  // Grey noise with moving scanlines, redrawn about 15 times a second.
  function drawFeed(now) {
    if (!feed.running || !feed.context) return;
    requestAnimationFrame(drawFeed);
    if (now - feed.lastTick < 66) return;
    feed.lastTick = now;

    var ctx = feed.context;
    var width = feed.canvas.width;
    var height = feed.canvas.height;
    var image = ctx.createImageData(width, height);
    var data = image.data;
    var band = (feed.frame * 3) % height;

    for (var y = 0; y < height; y++) {
      var line = y % 3 === 0 ? 0.55 : 1;
      var roll = Math.abs(y - band) < 10 ? 1.35 : 1;
      for (var x = 0; x < width; x++) {
        var i = (y * width + x) * 4;
        var v = (40 + Math.random() * 70) * line * roll;
        data[i] = v * 0.9;
        data[i + 1] = v;
        data[i + 2] = v * 0.95;
        data[i + 3] = 255;
      }
    }

    ctx.putImageData(image, 0, 0);
    feed.frame++;
    setText("feed-clock", clock(new Date()));
  }

  function bindDrawer() {
    feed.drawer = byId("feed-drawer");
    feed.canvas = byId("feed-canvas");
    feed.context = feed.canvas ? feed.canvas.getContext("2d") : null;
    var close = byId("feed-close");
    if (close) close.addEventListener("click", closeDrawer);
    document.addEventListener("keydown", function (event) {
      if (event.key === "Escape" && feed.drawer && feed.drawer.classList.contains("drawer--open")) closeDrawer();
    });
  }

  // ---- Events from Unity ----

  window.addEventListener(CAMERA_EVENT, function (event) {
    var detail = event.detail || {};
    log("in", CAMERA_EVENT, detail);
    openDrawer(detail);
  });

  // ---- Loading ----

  function loadUnity() {
    var setup = window.kloudspotUnityConfig;
    var canvas = byId("unity-canvas");
    var loader = byId("loader");
    var bar = byId("loader-bar");
    if (!setup || !canvas) return;

    var script = document.createElement("script");
    script.src = setup.loaderUrl;
    script.onload = function () {
      createUnityInstance(canvas, setup.config, function (progress) {
        var percent = Math.round(progress * 100);
        if (bar) bar.style.width = percent + "%";
        setText("loader-percent", percent + "%");
        // At 100% Unity starts drawing (splash, then the scene), so get out of its way
        if (progress >= 1 && loader) loader.classList.add("loader--done");
      }).then(function (instance) {
        unityInstance = instance;
        window.unityInstance = instance;
        if (loader) loader.classList.add("loader--done");
        enableCommands();
        canvas.focus();
      }).catch(function (message) {
        if (loader) loader.classList.add("loader--error");
        setText("loader-percent", String(message));
        setText("loader-label", "The twin could not start");
      });
    };
    script.onerror = function () {
      if (loader) loader.classList.add("loader--error");
      setText("loader-percent", "Could not load " + setup.loaderUrl);
    };
    document.body.appendChild(script);
  }

  bindCommands();
  bindDrawer();
  showEmptyLog();
  loadUnity();
})();
