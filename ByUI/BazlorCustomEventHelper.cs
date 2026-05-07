using Microsoft.AspNetCore.Components;

namespace ByUI {
    [EventHandler("onbarkod", typeof(CustomBarkodEventArgs), enableStopPropagation: true, enablePreventDefault: true)]
    public static class EventHandlers {
    }
    public class CustomBarkodEventArgs : EventArgs {
        public string Barkod { get; set; }
    }
}
