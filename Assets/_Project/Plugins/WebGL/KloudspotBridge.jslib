mergeInto(LibraryManager.library, {
  KloudspotDispatchEvent: function (eventNamePtr, jsonPtr) {
    var name = UTF8ToString(eventNamePtr);
    var detail = JSON.parse(UTF8ToString(jsonPtr));
    window.dispatchEvent(new CustomEvent(name, { detail: detail }));
  },

  KloudspotRequestLocation: function (objectNamePtr) {
    var target = UTF8ToString(objectNamePtr);
    if (!navigator.geolocation) {
      SendMessage(target, 'OnBrowserLocationFailed', 'unsupported');
      return;
    }
    navigator.geolocation.getCurrentPosition(
      function (position) {
        // Three decimals is about 100 m, which is plenty for weather
        var coords = position.coords.latitude.toFixed(3) + ',' + position.coords.longitude.toFixed(3);
        SendMessage(target, 'OnBrowserLocation', coords);
      },
      function (error) {
        SendMessage(target, 'OnBrowserLocationFailed', 'code ' + error.code);
      },
      { timeout: 10000, maximumAge: 600000 }
    );
  }
});
