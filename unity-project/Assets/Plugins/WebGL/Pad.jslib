mergeInto(LibraryManager.library, {
  KnotPad: function(index, axes) {
    var list = navigator.getGamepads ? navigator.getGamepads() : [];
    // Keep surviving controllers in their original seats when another drops.
    var seats=Module.knotSeats || (Module.knotSeats=[-1,-1]);
    for(var i=0;i<2;i++) {
      var previous=list[seats[i]];
      if(!previous || !previous.connected) seats[i]=-1;
    }
    for(var j=0;j<list.length;j++) {
      if(!list[j] || !list[j].connected || seats.indexOf(j)>=0) continue;
      var free=seats.indexOf(-1);
      if(free<0) break;
      seats[free]=j;
    }
    var pad=list[seats[index]];
    if(!pad) return -1;
    var mask=0;
    for(var b=0;b<Math.min(16,pad.buttons.length);b++) {
      var button=pad.buttons[b];
      if(button && (button.pressed || button.value>=0.5)) mask |= 1<<b;
    }
    for(var a=0;a<4;a++) HEAPF32[(axes>>2)+a]=pad.axes[a]||0;
    return mask;
  }
});
