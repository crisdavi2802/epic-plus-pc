using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace EpicPlusPC;

internal static class Program
{
    private const string Url = "https://playlatam.site/iphone/";
    private const string UserAgent =
        "Mozilla/5.0 (iPhone; CPU iPhone OS 18_0 like Mac OS X) " +
        "AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.0 Mobile/15E148 Safari/604.1";

    private const string Inject = @"(() => {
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
})();";

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private sealed class MainForm : Form
    {
        private readonly WebView2 _web;

        public MainForm()
        {
            Text = "EPIC+ TV";
            Width = 1366;
            Height = 768;
            WindowState = FormWindowState.Maximized;
            KeyPreview = true;
            try
            {
                var iconPath = Path.Combine(AppContext.BaseDirectory, "icon.ico");
                if (File.Exists(iconPath)) Icon = new Icon(iconPath);
            }
            catch { }

            _web = new WebView2 { Dock = DockStyle.Fill };
            Controls.Add(_web);

            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape && _web.CoreWebView2 != null && _web.CoreWebView2.CanGoBack)
                {
                    _web.CoreWebView2.GoBack();
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.F11)
                {
                    ToggleFullScreen();
                    e.Handled = true;
                }
            };

            Shown += async (_, _) => await InitAsync();
        }

        private void ToggleFullScreen()
        {
            if (FormBorderStyle == FormBorderStyle.None)
            {
                FormBorderStyle = FormBorderStyle.Sizable;
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Normal;
                Bounds = Screen.FromControl(this).Bounds;
            }
        }

        private async Task InitAsync()
        {
            var env = await CoreWebView2Environment.CreateAsync();
            await _web.EnsureCoreWebView2Async(env);
            _web.CoreWebView2.Settings.UserAgent = UserAgent;
            _web.CoreWebView2.Settings.IsStatusBarEnabled = false;
            await _web.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(Inject);
            _web.CoreWebView2.Navigate(Url);
        }
    }
}
