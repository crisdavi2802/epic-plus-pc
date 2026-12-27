using System;
using System.IO;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
class Cine:UserControl,IMessageFilter{
 const CallingConvention C=CallingConvention.Cdecl;
 const string L="libvlc.dll";
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern bool SetDllDirectory(string path);
 [DllImport(L,CallingConvention=C)]static extern IntPtr libvlc_new(int n,IntPtr args);
 [DllImport(L,CallingConvention=C)]static extern IntPtr libvlc_media_player_new(IntPtr v);
 [DllImport(L,CallingConvention=C)]static extern IntPtr libvlc_media_new_location(IntPtr v,byte[] url);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_media_player_set_media(IntPtr p,IntPtr m);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_media_player_set_hwnd(IntPtr p,IntPtr h);
 [DllImport(L,CallingConvention=C)]static extern int libvlc_media_player_play(IntPtr p);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_media_player_pause(IntPtr p);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_media_player_stop(IntPtr p);
 [DllImport(L,CallingConvention=C)]static extern int libvlc_media_player_get_state(IntPtr p);
 [DllImport(L,CallingConvention=C)]static extern long libvlc_media_player_get_time(IntPtr p);
 [DllImport(L,CallingConvention=C)]static extern int libvlc_video_get_size(IntPtr p,uint i,out uint w,out uint h);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_media_release(IntPtr m);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_media_player_release(IntPtr p);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_release(IntPtr v);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_media_player_set_time(IntPtr p,long t);
 [DllImport(L,CallingConvention=C)]static extern long libvlc_media_player_get_length(IntPtr p);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_video_set_key_input(IntPtr p,uint on);
 IntPtr vlc,p;
 Panel screen=new Panel{Dock=DockStyle.Fill,BackColor=Color.Black};
 [DllImport(L,CallingConvention=C)]static extern int libvlc_media_player_is_seekable(IntPtr player);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_media_player_set_position(IntPtr player,float position);
 [DllImport(L,CallingConvention=C)]static extern void libvlc_video_set_mouse_input(IntPtr player,uint on);
 readonly Panel rail=new Panel{Dock=DockStyle.Top,Height=26,Cursor=Cursors.Hand};
 readonly Label info=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,Text="Abriendo video…"};
 Button pause,minus,plus;
 long duration,now,preview,target=-1;bool drag,seekable,secondTry;
 DateTime sent,notice;
 string note="";
 int stage;
 string Time(long ms){return TimeSpan.FromMilliseconds(Math.Max(0,ms)).ToString(@"hh\:mm\:ss");}
 Button AddButton(Control host,string text,int width,Action click){
 var b=new Button{Text=text,Width=width,Height=34,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(34,44,75),ForeColor=Color.White,TabStop=false,Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;b.Click+=(a,e)=>{Focus();click();};host.Controls.Add(b);return b;
 }
 void Setup(){
 var bottom=new Panel{Dock=DockStyle.Bottom,Height=76,Padding=new Padding(12,0,12,5)};
 var row=new Panel{Dock=DockStyle.Fill};
 var left=new FlowLayoutPanel{Dock=DockStyle.Left,Width=345,WrapContents=false};
 var right=new FlowLayoutPanel{Dock=DockStyle.Right,Width=144};
 AddButton(left,"Volver",75,Close);
 minus=AddButton(left,"−10 s",70,()=>Jump(-10000));
 pause=AddButton(left,"Pausa",96,()=>{if(p!=IntPtr.Zero)libvlc_media_player_pause(p);});
 plus=AddButton(left,"+10 s",70,()=>Jump(10000));
 AddButton(right,"Pantalla · F11",132,fullscreen);
 row.Controls.Add(info);row.Controls.Add(left);row.Controls.Add(right);
 bottom.Controls.Add(row);bottom.Controls.Add(rail);Controls.Add(screen);Controls.Add(bottom);
 rail.Paint+=(a,e)=>{
 int span=Math.Max(1,rail.Width-16);
 float f=duration>0?Math.Min(1,(float)(drag?preview:target>=0?target:now)/duration):0;
 using(var track=new SolidBrush(Color.FromArgb(57,66,92)))
 using(var progress=new SolidBrush(Color.FromArgb(103,134,255))){
 e.Graphics.FillRectangle(track,8,11,span,5);e.Graphics.FillRectangle(progress,8,11,f*span,5);
 if(seekable)e.Graphics.FillEllipse(Brushes.White,1+span*f,6,14,14);}
 };
 rail.MouseDown+=(a,e)=>{if(e.Button!=MouseButtons.Left)return;if(!seekable){Notify("Esta fuente no permite saltos");return;}drag=true;rail.Capture=true;Preview(e.X);};
 rail.MouseMove+=(a,e)=>{if(drag)Preview(e.X);};
 rail.MouseUp+=(a,e)=>{if(!drag)return;Preview(e.X);drag=false;rail.Capture=false;Seek(preview);Focus();};
 rail.MouseCaptureChanged+=(a,e)=>{if(!rail.Capture)drag=false;};
 screen.MouseDown+=(a,e)=>Focus();
 Application.AddMessageFilter(this);
 }
 void Preview(int x){preview=(long)(duration*Math.Max(0,Math.Min(1,(x-8.0)/Math.Max(1,rail.Width-16))));info.Text=Time(preview)+" / "+Time(duration);rail.Invalidate();}
 void Notify(string text){note=text;notice=DateTime.UtcNow.AddSeconds(3);info.Text=text;}
 void Jump(int delta){Seek((target>=0?target:Math.Max(0,libvlc_media_player_get_time(p)))+delta);}
 void Seek(long value){
 if(!seekable){Notify("Esta fuente no permite saltos");return;}
 target=Math.Max(0,duration>0?Math.Min(duration-500,value):value);
 secondTry=false;sent=DateTime.UtcNow;notice=DateTime.MinValue;
 libvlc_media_player_set_time(p,target);rail.Invalidate();
 }
 void RefreshPosition(long pos,int state){
 now=pos;duration=libvlc_media_player_get_length(p);seekable=libvlc_media_player_is_seekable(p)!=0;
 minus.Enabled=plus.Enabled=seekable;rail.Enabled=seekable&&duration>0;
 pause.Text=state==4?"Continuar":"Pausa";
 if(target>=0){
 if(Math.Abs(pos-target)<1800)target=-1;
 else if((DateTime.UtcNow-sent).TotalSeconds>3){
 if(!secondTry&&duration>0&&seekable){libvlc_media_player_set_position(p,(float)target/duration);secondTry=true;sent=DateTime.UtcNow;}
 else{target=-1;Notify("La fuente no respondió al salto");}
 }}
 if(!drag&&DateTime.UtcNow>=notice)info.Text=(target>=0?"Buscando "+Time(target):Time(pos))+(duration>0?" / "+Time(duration):"")+(seekable?"":" · Sin saltos");
 rail.Invalidate();
 }
 public bool PreFilterMessage(ref Message m){
 if(m.Msg!=0x100||!Visible||IsDisposed||Form.ActiveForm!=FindForm()||ModifierKeys!=Keys.None)return false;
 Keys k=(Keys)m.WParam.ToInt32();
 if(k!=Keys.Left&&k!=Keys.Right&&k!=Keys.Space&&k!=Keys.Escape&&k!=Keys.F11)return false;
 if(k!=Keys.Left&&k!=Keys.Right&&(m.LParam.ToInt64()&0x40000000)!=0)return true;
 return ProcessCmdKey(ref m,k);
 }
 void Verify(long pos){
 if(ticks>45){Start.Log("Fallo etapa "+stage+" "+pos);Environment.Exit(9);}
 if(!seekable||duration<35000)return;
 var msg=new Message();
 if(stage==0&&pos>=900){Start.Log("Inicio "+pos);ProcessCmdKey(ref msg,Keys.Right);stage++;return;}
 if(stage==1&&pos>9500&&pos<14500){Start.Log("Derecha "+pos);ProcessCmdKey(ref msg,Keys.Left);stage++;return;}
 if(stage==2&&pos<4500){Start.Log("Izquierda "+pos);Preview(8+(rail.Width-16)*3/4);Seek(preview);stage++;return;}
 if(stage==3&&pos>=28000&&pos<33000){Start.Log("Barra 75% "+pos);minus.PerformClick();stage++;return;}
 if(stage==4&&pos>=18000&&pos<24000){Start.Log("Botón atrás "+pos);plus.PerformClick();stage++;return;}
 if(stage==5&&pos>=28000){Start.Log("Botón adelante "+pos);ProcessCmdKeyTest();}
 }

 Timer clock=new Timer{Interval=300};
 bool testing;int ticks;
 readonly Action exit,fullscreen;readonly Action start;
 public Cine(string source,bool test,Action finish,Action toggle){
 exit=finish;fullscreen=toggle;Dock=DockStyle.Fill;TabStop=true;
 testing=test;Text="EPIC+ TV · Cine";BackColor=Color.FromArgb(15,20,38);ForeColor=Color.White;
 Setup();screen.BringToFront();screen.DoubleClick+=(o,e)=>fullscreen();
 start=()=>{try{
 var folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"VideoLAN","VLC");
 if(!File.Exists(Path.Combine(folder,L))||!SetDllDirectory(folder))throw new Exception("Se requiere VLC x64.");
 try{vlc=libvlc_new(0,IntPtr.Zero);}finally{SetDllDirectory(null);}
 if(vlc==IntPtr.Zero)throw new Exception("VLC no inició.");
 p=libvlc_media_player_new(vlc);if(p==IntPtr.Zero)throw new Exception("Sin reproductor.");
 var m=libvlc_media_new_location(vlc,Encoding.UTF8.GetBytes(source+"\0"));if(m==IntPtr.Zero)throw new Exception("No se pudo abrir el video.");
 libvlc_media_player_set_media(p,m);libvlc_media_release(m);
 libvlc_media_player_set_hwnd(p,screen.Handle);libvlc_video_set_key_input(p,0);libvlc_video_set_mouse_input(p,0);
 if(libvlc_media_player_play(p)<0)throw new Exception("No se pudo iniciar el video.");
 clock.Start();
 }catch(Exception ex){Start.Record("VLC "+ex.GetType().Name);Environment.ExitCode=3;info.Text=ex.Message;if(test){Start.Log(ex.Message);Environment.ExitCode=3;Close();}}};
 clock.Tick+=(o,e)=>{
 int state=libvlc_media_player_get_state(p);long pos=Math.Max(0,libvlc_media_player_get_time(p));uint x,y;
 bool frames=libvlc_video_get_size(p,0,out x,out y)==0&&x>0;
 ticks++;
 if(frames&&ticks==5)Start.Record("VLC con imagen");RefreshPosition(pos,state);if(test&&frames){Verify(pos);return;}
 if(state==7||(!frames&&ticks>65)){Start.Record("VLC sin video "+state);Environment.ExitCode=4;clock.Stop();info.Text="Video no disponible en VLC. Esc para volver.";if(test){Environment.ExitCode=4;Close();}return;}
 if(state==6){if(test)Environment.ExitCode=5;Close();return;}

 };
 }
 public void BeginPlayback(){start();}
 void Close(){if(!IsDisposed)exit();}
 protected override void Dispose(bool disposing){
  if(disposing&&!IsDisposed){Application.RemoveMessageFilter(this);clock.Stop();clock.Dispose();if(p!=IntPtr.Zero){libvlc_media_player_stop(p);libvlc_media_player_release(p);p=IntPtr.Zero;}if(vlc!=IntPtr.Zero){libvlc_release(vlc);vlc=IntPtr.Zero;}}
  base.Dispose(disposing);
 }
 void ProcessCmdKeyTest(){var msg=new Message();var host=FindForm();var border=host.FormBorderStyle;ProcessCmdKey(ref msg,Keys.F11);bool ok=host.FormBorderStyle==FormBorderStyle.None;ProcessCmdKey(ref msg,Keys.F11);ok=ok&&host.FormBorderStyle==border;Start.Log("F11 ida y regreso "+ok);if(!ok)Environment.ExitCode=6;ProcessCmdKey(ref msg,Keys.Escape);}
 protected override bool ProcessCmdKey(ref Message msg,Keys key){
 if(key==Keys.Escape){Start.Log("Esc cine");Close();return true;}
 if(key==Keys.F11){fullscreen();return true;}
 if(p!=IntPtr.Zero){
 if(key==Keys.Space){libvlc_media_player_pause(p);return true;}
 if(key==Keys.Left||key==Keys.Right){Jump(key==Keys.Left?-10000:10000);return true;}
 }
 return base.ProcessCmdKey(ref msg,key);
 }
}


