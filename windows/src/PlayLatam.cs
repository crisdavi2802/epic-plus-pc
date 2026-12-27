using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
[assembly: AssemblyTitle("EPIC+ TV Windows")]
class Start {
 static string FindBin(){
  string[] names={"Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.WinForms.dll","WebView2Loader.dll"};
  var dirs=new System.Collections.Generic.List<string>();
  dirs.Add(AppDomain.CurrentDomain.BaseDirectory);
  string env=Environment.GetEnvironmentVariable("EPIC_WEBVIEW2_DIR");if(!string.IsNullOrEmpty(env))dirs.Add(env);
  dirs.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"Microsoft Office\root\Office16\ADDINS\Microsoft Power Query for Excel Integrated\bin"));
  foreach(var d in dirs){bool ok=true;foreach(var n in names)if(!File.Exists(Path.Combine(d,n))){ok=false;break;}if(ok)return d;}
  return dirs[dirs.Count-1];
 }
 public static string bin=FindBin();
 public static string[] urls={"https://playlatam.site/iphone/","https://playlatam.site/","https://epictvparaiphone.top/iphone/"};
 public static bool test,remote;
 public static void Record(string text){try{File.AppendAllText(Path.Combine(Application.StartupPath,"estado.log"),DateTime.Now.ToString("s")+" "+Process.GetCurrentProcess().Id+" "+text+Environment.NewLine);}catch{}} public static void Log(string s){if(test||remote)File.AppendAllText("epic-test.txt",s+Environment.NewLine);}
 public static void Edge(int i){Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),@"Microsoft\Edge\Application\msedge.exe"),"--app="+urls[i]);}
 [STAThread]static void Main(string[] args){
 test=Array.IndexOf(args,"--test")>=0;remote=Array.IndexOf(args,"--red")>=0;
 Application.EnableVisualStyles();
Record("Inicio");
Application.ApplicationExit+=(o,e)=>Record("Salida normal");
AppDomain.CurrentDomain.UnhandledException+=(o,e)=>Record("Error "+e.ExceptionObject.GetType().Name);
Application.ThreadException+=(o,e)=>{Record("Interfaz "+e.Exception.GetType().Name);if(test||remote)Environment.Exit(7);};
if(Array.IndexOf(args,"--cine")>=0){test=true;Home.demo=true;}
 AppDomain.CurrentDomain.AssemblyResolve+=(o,e)=>{string n=new AssemblyName(e.Name).Name;return n=="Microsoft.Web.WebView2.Core"||n=="Microsoft.Web.WebView2.WinForms"?Assembly.LoadFrom(Path.Combine(bin,n+".dll")):null;};
 Environment.SetEnvironmentVariable("PATH",bin+";"+Environment.GetEnvironmentVariable("PATH"));
 try{Application.Run(new Home());}catch(Exception ex){Log(ex.ToString());if(!test&&!remote)Edge(0);else Environment.ExitCode=2;}
 }
}
class Home:Form {
 bool full,busy,played; FormWindowState previous;
 Timer monitor=new Timer{Interval=850};
 const string backScript="window.epicBack?.()===true";
 static string Script(string name){
  using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(name)))return reader.ReadToEnd();
 }
 async void Back(){
 try{var c=w.CoreWebView2;if(full){Full();return;}if(await c.ExecuteScriptAsync(backScript)=="true")return;if(c.CanGoBack)c.GoBack();}catch{}
 }
 async void CheckFilm(bool manual){
 if(movie!=null||busy||IsDisposed)return;busy=true;
 try{
 var c=w.CoreWebView2;if(!c.Source.StartsWith(url))return;
 string raw=await c.ExecuteScriptAsync(@"(()=>{const v=document.querySelector('#peli-pantalla video');if(!v)return 'none';if(v.readyState>=2&&!v.error)return 'ready';return v.currentSrc||v.src||''})()");
 if(raw=="\"none\""){played=false;return;}
 if(played&&!manual)return;
 var src=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<string>(raw);Uri u;
 if(!Uri.TryCreate(src,UriKind.Absolute,out u)||u.Scheme!="https"||u.HostNameType!=UriHostNameType.Dns||u.IsLoopback||u.Port!=443||u.UserInfo!=""||!u.Host.Contains(".")||u.Host.EndsWith(".local")){
 if(manual)MessageBox.Show("No hay un video HTTPS directo disponible en el reproductor de esta ficha.");return;}
 var ips=await System.Net.Dns.GetHostAddressesAsync(u.Host);
 if(ips.Length==0)return;
 foreach(var ip in ips){var a=ip.GetAddressBytes();if(System.Net.IPAddress.IsLoopback(ip)||(a.Length==4?(a[0]==0||a[0]==10||a[0]==127||a[0]>=224||a[0]==169||a[0]==172&&a[1]>=16&&a[1]<=31||a[0]==192&&a[1]==168||a[0]==100&&a[1]>=64&&a[1]<=127):(a[0]&224)!=32))return;}
 if(IsDisposed||!c.Source.StartsWith(url))return;
 string match=await c.ExecuteScriptAsync("(()=>{const v=document.querySelector('#peli-pantalla video');if(!v||(v.currentSrc||v.src)!=="+raw+"||v.readyState>=2&&!v.error)return false;v.pause();return true})()");
 if(match!="true")return;
 played=true;
  PlayInside(u.AbsoluteUri);
 }catch(Exception ex){Start.Record("Video "+ex.GetType().Name);if(!IsDisposed)Text="EPIC+ TV · 1.0 · Error de video. F9 reintenta o Esc vuelve";if(manual)MessageBox.Show("No se pudo abrir el video en VLC.");}finally{busy=false;}
 }
 public static bool demo;
 Cine movie; int runs; IntPtr original;
 void PlayInside(string source){
  if(movie!=null||IsDisposed)return;
  original=Handle;
  var surface=new Cine(source,demo,ReturnToEpic,Full);
  movie=surface; Controls.Add(surface);surface.BringToFront();w.Hide();surface.Select();surface.Focus();
  Start.Record("Video integrado");surface.BeginPlayback();
 }
 async void ReturnToEpic(){
  if(movie==null||IsDisposed)return;
  var old=movie;movie=null;old.Dispose();
  if(w.IsDisposed)return;
  w.Show();w.BringToFront();w.Focus();
  try{
   if(demo){
    bool same=Handle==original&&Application.OpenForms.Count==1&&w.Visible&&w.CoreWebView2!=null;
    Start.Log("Misma ventana y WebView restaurada "+same);
    if(!same||Environment.ExitCode!=0){Environment.Exit(8);return;}
    if(++runs<2){BeginInvoke(new Action(DemoFilm));return;}
    Environment.Exit(0);return;
   }
   await w.CoreWebView2.ExecuteScriptAsync("document.querySelector('#peli-pantalla .rep-atras,#peli-pantalla .cerrar')?.click()");
  }catch(Exception ex){Start.Record("Regreso "+ex.GetType().Name);}
  finally{played=false;}
 }
 void DemoFilm(){PlayInside(new Uri(Path.Combine(Application.StartupPath,runs==0?"saltos.mp4":"saltos.m3u8")).AbsoluteUri);}
 WebView2 w;
 string url="https://playlatam.site/iphone/";
 const string ua="Mozilla/5.0 (iPhone; CPU iPhone OS 18_2 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/18.2 Mobile/15E148 Safari/604.1";
 public Home(){using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("EpicPlus.ico")){using(var logo=new Icon(stream,32,32)){Icon=(Icon)logo.Clone();}} ShowIcon=true;
 Text="EPIC+ TV · 1.0";Width=1366;Height=754;BackColor=Color.FromArgb(6,8,17);
 if(!Start.test&&!Start.remote)WindowState=FormWindowState.Maximized;
 FormClosing+=(o,e)=>{monitor.Stop();if(movie!=null)movie.Dispose();Start.Record("Cierre "+e.CloseReason);};Shown+=(o,e)=>{try{Init();}catch(Exception x){Fail(x);}};
 }
 void Full(){if(!full)previous=WindowState;full=!full;WindowState=FormWindowState.Normal;FormBorderStyle=full?FormBorderStyle.None:FormBorderStyle.Sizable;WindowState=FormWindowState.Maximized;}
 void Fail(Exception x){Start.Record("Inicio fallido "+x.GetType().Name);Start.Log(x.ToString());if(Start.test||Start.remote)Environment.Exit(2);else MessageBox.Show("No se pudo iniciar WebView2. "+x.Message);}
 async void Init(){
 try{
 w=new WebView2{Dock=DockStyle.Fill};Controls.Add(w);
 var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(Start.test||Start.remote?Environment.CurrentDirectory:Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"EpicWebPerfil14"));
 await w.EnsureCoreWebView2Async(env);
 var c=w.CoreWebView2;
 Start.Record("Visor listo");
c.ProcessFailed+=(sender,args)=>{
 Start.Record("Visor "+args.ProcessFailedKind);
 if(IsDisposed||Start.test||Start.remote)return;
 if(args.ProcessFailedKind==CoreWebView2ProcessFailedKind.RenderProcessExited){Text="EPIC+ TV · 1.0 · Recuperando página";c.Reload();}
 else if(args.ProcessFailedKind==CoreWebView2ProcessFailedKind.BrowserProcessExited){
 BeginInvoke(new Action(()=>{monitor.Stop();if(movie!=null){movie.Dispose();movie=null;played=false;}w.Dispose();monitor.Dispose();monitor=new Timer{Interval=850};Init();}));}
};
c.Settings.AreHostObjectsAllowed=false;c.Settings.IsWebMessageEnabled=false;c.Settings.UserAgent=ua;
 try{
 var profile=new {userAgent=ua,platform="iPhone",userAgentMetadata=new {brands=new string[0],fullVersionList=new string[0],platform="iOS",platformVersion="18.2.0",architecture="",model="iPhone",mobile=true,bitness=""}};
 await c.CallDevToolsProtocolMethodAsync("Emulation.setUserAgentOverride",new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(profile));
 Start.Record("Perfil iOS aplicado");
 }catch(Exception ex){Start.Record("Perfil parcial "+ex.GetType().Name);}
 c.NewWindowRequested+=(o,e)=>e.Handled=true;
 c.PermissionRequested+=(o,e)=>e.State=CoreWebView2PermissionState.Deny;
 bool error=false;
 bool recoveryTest=Array.IndexOf(Environment.GetCommandLineArgs(),"--recovery-test")>=0;
 int retries=0;
 var retry=new Timer();
 var current=w;
 current.Disposed+=(a,b)=>retry.Dispose();
 retry.Tick+=(a,b)=>{
 retry.Stop();
 if(!error||current.IsDisposed||IsDisposed||current!=w)return;
 error=false;retries++;
 Start.Record("Reconexión "+retries);
 Text="EPIC+ TV · 1.0 · Reconectando";
 c.Navigate(url);
 };
 c.NavigationStarting+=(o,e)=>{
 if(error&&(e.Uri==Start.urls[0]||e.Uri==Start.urls[2])){retry.Stop();retries=0;url=e.Uri;error=false;Start.Record(url==Start.urls[0]?"Reintento principal":"Reintento alternativo");}
 if(!e.Uri.StartsWith(new Uri(url).GetLeftPart(UriPartial.Authority)+"/",StringComparison.OrdinalIgnoreCase)&&!((error||Start.test)&&(e.Uri.StartsWith("data:text/html")||e.Uri=="about:blank")))e.Cancel=true;};
  if(!Start.test&&!Start.remote){monitor.Tick+=(o,e)=>CheckFilm(false);monitor.Start();FormClosed+=(o,e)=>monitor.Dispose();}
 w.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.F6){e.Handled=true;BeginInvoke(new Action(async()=>{var status=await c.ExecuteScriptAsync("window.epicPref()");bool off=status.Contains("Desactivado");if(MessageBox.Show("Precarga local · "+status.Trim((char)34)+Environment.NewLine+(off?"¿Activar el aprendizaje de secciones?":"¿Borrar los contadores y desactivar la precarga?"),"EPIC+ TV",MessageBoxButtons.YesNo)==DialogResult.Yes)await c.ExecuteScriptAsync(off?"window.epicPref(\x27on\x27)":"window.epicPref(\x27off\x27)");}));}else if(e.KeyCode==Keys.Escape){e.Handled=true;BeginInvoke(new Action(Back));}else if(e.KeyCode==Keys.F9){e.Handled=true;BeginInvoke(new Action(()=>CheckFilm(true)));}else if(e.KeyCode==Keys.F2){e.Handled=true;BeginInvoke(new Action(async()=>{
var ok=await c.ExecuteScriptAsync(@"(()=>{const t='video/mp4; codecs=""hvc1.1.6.L120.90""';return !!document.createElement('video').canPlayType(t)||!!window.MediaSource?.isTypeSupported(t)})()");
if(ok=="true")MessageBox.Show("WebView2 reconoce H.265. La disponibilidad depende de cada película.","EPIC+ TV");
else if(MessageBox.Show("WebView2 no reconoce H.265. ¿Abrir la página de Extensiones de vídeo HEVC en Microsoft Store? Puede tener costo. Después de instalar, reinicia la aplicación.","EPIC+ TV",MessageBoxButtons.YesNo)==DialogResult.Yes)Process.Start("https://apps.microsoft.com/detail/9nmzlz57r3t7");
}));}else if(e.KeyCode==Keys.F11){e.Handled=true;BeginInvoke(new Action(Full));}else if(e.KeyCode==Keys.F5){e.Handled=true;BeginInvoke(new Action(()=>{if(error){retry.Stop();retries=0;error=false;c.Navigate(url);}else c.Reload();}));}};
 await c.CallDevToolsProtocolMethodAsync("Emulation.setEmulatedMedia","{\"features\":[{\"name\":\"display-mode\",\"value\":\"standalone\"}]}");
 await c.AddScriptToExecuteOnDocumentCreatedAsync("(()=>{if(window!==top||("+ (Start.test?"false":"!['https://playlatam.site','https://epictvparaiphone.top'].includes(location.origin)") +"))return;Object.defineProperty(navigator,'standalone',{value:true});Object.defineProperty(navigator,'platform',{value:'iPhone'});Object.defineProperty(navigator,'maxTouchPoints',{value:5});const fix=()=>{const scan=rules=>{for(const r of rules){if(r.media&&/display-mode/i.test(r.media.mediaText)){const a=r.media.mediaText,b=a.replace(/\\(\\s*display-mode\\s*:\\s*standalone\\s*\\)/ig,'(min-width: 0px)').replace(/\\(\\s*display-mode\\s*:\\s*browser\\s*\\)/ig,'(max-width: 0px)');if(a!==b)r.media.mediaText=b}if(r.cssRules)scan(r.cssRules)}};for(const sheet of document.styleSheets){try{scan(sheet.cssRules)}catch{}}};document.addEventListener('DOMContentLoaded',fix);window.addEventListener('load',fix);document.addEventListener('load',e=>{if(e.target.tagName==='LINK')fix()},true);new MutationObserver(changes=>{if(changes.some(m=>m.target.nodeName==='STYLE'||[...m.addedNodes].some(n=>n.nodeName==='STYLE')))fix()}).observe(document,{childList:true,subtree:true});const mq=window.matchMedia.bind(window);window.matchMedia=q=>{const r=mq(q);if(q.replaceAll(' ','')==='(display-mode:standalone)')Object.defineProperty(r,'matches',{value:true});return r}})()");
 await c.AddScriptToExecuteOnDocumentCreatedAsync(@"(()=>{if(window!==top || !['https://playlatam.site','https://epictvparaiphone.top','null'].includes(location.origin))return;
const codec='video/mp4; codecs=""hvc1.1.6.L120.90""';
const compatible=!!document.createElement('video').canPlayType(codec)||!!window.MediaSource?.isTypeSupported(codec);
function show(){
 const tab=document.querySelector('button.pestana[data-tab=pelis]');
 if(!tab)return;
 if(tab.hidden)tab.hidden=false;
 const other=document.querySelector('#barra-tele [data-ir=pelis]');
 if(other&&other.hidden)other.hidden=false;
 if(!compatible)tab.title='WebView2 no detecta H.265. Pulsa F2 para más información.';
}
document.addEventListener('DOMContentLoaded',()=>{
 show();
  if(typeof window.abreElVideoDePelis==='function' && !window.abreElVideoDePelis() && typeof window.pestanaPelis==='function'){
   window.abreElVideoDePelis=()=>true;
   window.pestanaPelis();
   if(typeof window.pedirPelis==='function')Promise.resolve().then(()=>window.pedirPelis()).catch(()=>{});
 }
 new MutationObserver(show).observe(document.body,{subtree:true,childList:true,attributes:true,attributeFilter:['hidden']});
 document.addEventListener('click',e=>{
 if(compatible||!e.target.closest('[data-tab=pelis],[data-ir=pelis]')||document.getElementById('epic-notice'))return;
 const note=document.createElement('div');note.id='epic-notice';note.textContent='VLC disponible para video directo · Esc para volver';
 note.style.cssText='position:fixed;top:12px;left:50%;transform:translateX(-50%);padding:12px 20px;color:white;background:#182554;border-radius:15px;font:15px Segoe UI;z-index:2147483647;pointer-events:none';
 document.body.append(note);setTimeout(()=>note.remove(),5500);
 },true);
});
})();");
 await c.AddScriptToExecuteOnDocumentCreatedAsync(Script("atras.js"));
 await c.AddScriptToExecuteOnDocumentCreatedAsync(Script("preferencia.js"));
c.NavigationCompleted+=async(o,e)=>{
 if(error){
 if(Array.IndexOf(Environment.GetCommandLineArgs(),"--retry-test")>=0){
 string links=await c.ExecuteScriptAsync("document.links.length");
 Start.Record("Botones "+links);
 if(url==Start.urls[0]&&links=="2")await c.ExecuteScriptAsync("document.links[1].click()");
 else Environment.Exit(links=="2"&&url==Start.urls[2]?0:3);
 }
 return;
}
  if(e.IsSuccess){retry.Stop();retries=0;}
 if(recoveryTest&&retries==2)Environment.Exit(0);
 Start.Record(e.IsSuccess?"Documento cargado":"Carga "+e.WebErrorStatus);Start.Log(e.WebErrorStatus.ToString());
 if(demo){BeginInvoke(new Action(DemoFilm));return;}
 if(Start.test){
 string result=await c.ExecuteScriptAsync("[innerWidth,navigator.userAgent.includes('iPhone'),navigator.standalone,matchMedia('(display-mode: standalone)').matches,getComputedStyle(document.body).color]");
 await c.ExecuteScriptAsync("document.querySelector(\u0027[data-tab=buscar]\u0027).click()");await System.Threading.Tasks.Task.Delay(60);string tab=await c.ExecuteScriptAsync("(()=>{const b=document.querySelector('.pestana');b.click();return !b.hidden && b.id==='1'})()");Start.Log("Pelis visible y pulsable: "+tab);string steps="";
for(int i=0;i<4;i++){
 await System.Threading.Tasks.Task.Delay(250);
 await c.ExecuteScriptAsync("window.dispatchEvent(new KeyboardEvent(\u0027keydown\u0027,{key:\u0027Escape\u0027,cancelable:true}))");
 steps+=await c.ExecuteScriptAsync("document.querySelector(\u0027#peli-pantalla\u0027)?1:document.querySelector(\u0027.pn-atras\u0027)?2:document.querySelector(\u0027.on\u0027).dataset.tab");
}
Start.Log("Esc "+steps);if(steps!="2\"pelis\"\"buscar\"\"inicio\"")Environment.Exit(9);Start.Log(result);Start.Log(await c.ExecuteScriptAsync("[document.createElement('video').canPlayType('video/mp4; codecs=\"hvc1.1.6.L120.90\"'),MediaSource.isTypeSupported('video/mp4; codecs=\"hvc1.1.6.L120.90\"'),/^((?!chrome|android).)*safari/i.test(navigator.userAgent)]"));Full();Full();
 Environment.Exit(tab=="true"&&e.IsSuccess&&result.Contains("true,true,true")&&result.Contains("1, 2, 3")&&!full?0:1);}
 if(e.IsSuccess && c.Source.StartsWith(url)){
 string mode=await c.ExecuteScriptAsync(@"(()=>{const b=document.querySelector('.pestana[data-tab=pelis]');return !!b&&!b.hidden&&typeof window.abreElVideoDePelis==='function'&&window.abreElVideoDePelis()})()");
 Text="EPIC+ TV · 1.0 · "+(mode=="true"?"Pelis habilitada":"Revisar catálogo");
 }
 if(Start.remote)Environment.Exit(e.IsSuccess?0:1);
 if(!e.IsSuccess&&e.WebErrorStatus!=CoreWebView2WebErrorStatus.OperationCanceled){
 error=true;
bool transient=e.WebErrorStatus==CoreWebView2WebErrorStatus.HostNameNotResolved||e.WebErrorStatus==CoreWebView2WebErrorStatus.CannotConnect||e.WebErrorStatus==CoreWebView2WebErrorStatus.Timeout;
if(transient){retry.Interval=recoveryTest?650:Math.Min(30000,3000*(1<<Math.Min(4,retries)));retry.Start();}
string alt=url==Start.urls[0]?Start.urls[2]:Start.urls[0];
Text="EPIC+ TV · 1.0 · Sin conexión";
c.NavigateToString("<meta charset=utf-8><style>body{background:#060913;color:white;font:18px Segoe UI;text-align:center;padding:20vh}svg{width:84px}</style>"+File.ReadAllText(Path.Combine(Application.StartupPath,"epic.svg"))+"<style>a{display:inline-block;padding:13px 22px;margin:9px;border-radius:12px;color:white;background:#3452dc;text-decoration:none}a+a{background:#293049}p{color:#c2c9de}</style><h1>No se pudo conectar con "+new Uri(url).Host+"</h1><p>"+(e.WebErrorStatus==CoreWebView2WebErrorStatus.HostNameNotResolved?"Esta sesión no pudo localizar el sitio.":e.WebErrorStatus.ToString())+"</p><p>"+(transient?"Reintento automático en "+(retry.Interval/1000)+" s. Puedes reintentar ahora.":"")+"</p><a href='"+url+"'>Reintentar (F5)</a><a href='"+alt+"'>Probar "+new Uri(alt).Host+"</a>");}
 };
 if(Start.test)c.NavigateToString("<style>@media(display-mode:standalone){body{color:rgb(1,2,3)}}</style><body><button class='pn-atras' onclick='this.remove()'>Volver</button><div id='peli-pantalla'><button class='rep-atras' onclick='this.parentNode.remove()'>Cerrar</button></div><button class='pestana' data-tab='pelis' onclick='this.id=1'>Pelis</button><button class='pestana on' data-tab='inicio'>Inicio</button><button class='pestana' data-tab='buscar'>Buscar</button><script>for(const b of document.querySelectorAll('.pestana'))b.addEventListener('click',()=>{document.querySelector('.on').classList.remove('on');b.classList.add('on')});</script></body>");else c.Navigate(url);
 }catch(Exception x){Fail(x);}
 }
}












