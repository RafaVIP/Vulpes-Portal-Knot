mergeInto(LibraryManager.library, {
  KnotPad: function(index, axes) {
    var list = navigator.getGamepads ? navigator.getGamepads() : [];
    for (var i=0; i<list.length; ++i) {
      var pad=list[i];
      if (!pad || !pad.connected || index-- > 0) continue;
      var mask=0;
      for(var j=0;j<Math.min(17,pad.buttons.length);j++)
        if(pad.buttons[j].pressed) mask |= 1<<j;
      for(var a=0;a<4;a++) HEAPF32[(axes>>2)+a]=pad.axes[a]||0;
      return mask;
    }
    return -1;
  }
});
