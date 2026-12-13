mergeInto(LibraryManager.library, {

  Yonder_SetApplicationUrl: function(url) {
    url = UTF8ToString(url)
    console.log("Pushing Url State: " + url);
    window.history.pushState({}, "", url);
  },
});