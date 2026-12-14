#!/usr/bin/env python3
import os
import gi

gi.require_version("Gtk", "3.0")
gi.require_version("WebKit2", "4.1")
from gi.repository import Gtk, WebKit2, Gdk

UA = (
    "Mozilla/5.0 (iPhone; CPU iPhone OS 18_0 like Mac OS X) "
    "AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.0 Mobile/15E148 Safari/604.1"
)

INJECT = r"""
(() => {
  const define = (obj, prop, get) => {
    try { Object.defineProperty(obj, prop, { get, configurable: true, enumerable: true }); } catch (e) {}
  };
  define(navigator, 'standalone', () => true);
  define(navigator, 'platform', () => 'iPhone');
  define(navigator, 'maxTouchPoints', () => 5);
  define(navigator, 'vendor', () => 'Apple Computer, Inc.');

  const origMatchMedia = window.matchMedia ? window.matchMedia.bind(window) : null;
  if (origMatchMedia) {
    window.matchMedia = (q) => {
      const query = String(q || '');
      if (query.includes('display-mode') && query.includes('standalone')) {
        return {
          matches: true, media: query, onchange: null,
          addListener() {}, removeListener() {},
          addEventListener() {}, removeEventListener() {},
          dispatchEvent() { return false; }
        };
      }
      return origMatchMedia(q);
    };
  }
})();
"""


ICON = "/home/cristian/Documentos/Proyecto predeterminado/CactusTV-Linux-Nativo/assets/epicplus-icon.png"


class App:
    def __init__(self):
        win = Gtk.Window(title="EPIC+ TV")
        win.set_default_size(1280, 760)
        win.maximize()
        try:
            win.set_icon_from_file(ICON)
            Gtk.Window.set_default_icon_from_file(ICON)
        except Exception:
            pass
        try:
            win.set_wmclass("playlatam-iphone", "playlatam-iphone")
        except Exception:
            pass
        win.connect("destroy", Gtk.main_quit)
        win.connect("key-press-event", self.on_key)

        ucm = WebKit2.UserContentManager()
        script = WebKit2.UserScript(
            INJECT,
            WebKit2.UserContentInjectedFrames.ALL_FRAMES,
            WebKit2.UserScriptInjectionTime.START,
            None,
            None,
        )
        ucm.add_script(script)

        settings = WebKit2.Settings()
        settings.set_user_agent(UA)
        settings.set_enable_javascript(True)
        settings.set_enable_media_stream(True)
        settings.set_enable_mediasource(True)
        settings.set_enable_html5_local_storage(True)
        settings.set_enable_media(True)
        settings.set_enable_media_capabilities(True)
        settings.set_media_playback_requires_user_gesture(False)
        settings.set_enable_back_forward_navigation_gestures(False)
        # Cambia a NEVER si ves video entrecortado/negro: export EPICPLUS_HWACCEL=never
        policy = (os.environ.get("EPICPLUS_HWACCEL", "always") or "always").lower()
        policies = {
            "always": WebKit2.HardwareAccelerationPolicy.ALWAYS,
            "ondemand": WebKit2.HardwareAccelerationPolicy.ON_DEMAND,
            "never": WebKit2.HardwareAccelerationPolicy.NEVER,
        }
        try:
            settings.set_hardware_acceleration_policy(policies.get(policy, WebKit2.HardwareAccelerationPolicy.ON_DEMAND))
        except Exception:
            pass

        self.webview = WebKit2.WebView.new_with_user_content_manager(ucm)
        self.webview.set_settings(settings)
        win.add(self.webview)
        win.show_all()
        self.webview.load_uri("https://playlatam.site/iphone/")

    def on_key(self, win, event):
        if event.keyval == Gdk.KEY_Escape:
            if self.webview.can_go_back():
                self.webview.go_back()
            return True
        return False


if __name__ == "__main__":
    App()
    Gtk.main()
