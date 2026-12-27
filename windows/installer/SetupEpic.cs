using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
[assembly: AssemblyTitle("Instalar EPIC+ TV")]


class SetupEpic {
 static void Link(string folder,string exe){
  Directory.CreateDirectory(folder);
  var link=Path.Combine(folder,"EPIC+ TV Desktop.lnk");
  dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
  dynamic sc=shell.CreateShortcut(link);
  sc.TargetPath=exe;
  sc.Arguments="";
  sc.WorkingDirectory=Path.GetDirectoryName(exe);
  sc.IconLocation=exe+",0";
  sc.Description="EPIC+ TV para Windows";
  sc.WindowStyle=1;
  sc.Save();
  dynamic read=shell.CreateShortcut(link);
  if(!String.Equals((string)read.TargetPath,exe,StringComparison.OrdinalIgnoreCase)||
     !String.Equals(((string)read.IconLocation).Replace(", ",","),exe+",0",StringComparison.OrdinalIgnoreCase))
   throw new IOException("No se pudo verificar el acceso directo en "+folder);
 }
 static void Install(string dir,string desktop,string menu){
  Directory.CreateDirectory(dir);
  foreach(string name in new[]{"Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.WinForms.dll","WebView2Loader.dll","EpicPlus.ico","epic.svg","EpicPlus.exe"}){
   string dest=Path.Combine(dir,name);
   var tmp=dest+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{
    using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
    using(var output=File.Open(tmp,FileMode.CreateNew,FileAccess.Write))input.CopyTo(output);
    if(File.Exists(dest))File.Replace(tmp,dest,null);else File.Move(tmp,dest);
   }finally{if(File.Exists(tmp))File.Delete(tmp);}
  }
  string exe=Path.Combine(dir,"EpicPlus.exe");
  Link(desktop,exe);Link(menu,exe);
 }
 [STAThread]static int Main(string[] args){
 try{return Run(args);}catch(Exception ex){
 try{File.WriteAllText(Path.Combine(Path.GetTempPath(),"EpicPlus-instalar.log"),ex.ToString());}catch{}
 if(!test)MessageBox.Show("No se pudo iniciar el instalador. "+ex.Message,"EPIC+ TV Desktop");
 return 8;
 }}
 static bool test;
 static int Run(string[] args){
  Application.EnableVisualStyles();
  test=args.Length==1&&args[0]=="--test";
  string root=Path.Combine(Application.StartupPath,"PruebaCompleta");
  string dir=test?Path.Combine(root,"Aplicacion"):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","EpicPlusTV");
  string desktop=test?Path.Combine(root,"Escritorio"):Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
  string menu=test?Path.Combine(root,"Inicio"):Environment.GetFolderPath(Environment.SpecialFolder.Programs);  using(var f=new Form{Text="Instalar EPIC+ TV",ClientSize=new Size(520,252),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=Color.FromArgb(12,17,34),ForeColor=Color.White,Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath),Font=new Font("Segoe UI",10)}){
   using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("logo-setup.png"))
   using(var logo=Image.FromStream(stream)){
    f.Controls.Add(new PictureBox{Left=24,Top=22,Width=64,Height=64,Image=logo,SizeMode=PictureBoxSizeMode.Zoom});
    f.Controls.Add(new Label{Left=106,Top=23,Width=380,Height=38,Text="EPIC+ TV",Font=new Font("Segoe UI",20,FontStyle.Bold)});
    f.Controls.Add(new Label{Left=108,Top=63,Width=380,Height=26,Text="Windows x64   ·   Versión 1.0"});
    var message=new Label{Left=25,Top=100,Width=470,Height=93,Text="Se crearán accesos en el escritorio y en el menú Inicio. Cierra Epic antes de actualizar.\n\n"+dir};
    var button=new Button{Left=335,Top=196,Width=160,Height=38,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(58,91,255),Text="Instalar"};
    bool installed=false;
    button.Click+=(s,e)=>{
     if(installed){f.Close();return;}
     try{
      Install(dir,desktop,menu);
      installed=true;message.Text="Instalación completada. Abre EPIC+ TV Desktop desde el escritorio o el menú Inicio.";button.Text="Finalizar";
     }catch(Exception ex){if(test){File.WriteAllText("fallo-test.txt",ex.ToString());return;}MessageBox.Show(f,ex.Message,"No se completó la instalación");}
    };
    f.Controls.Add(message);f.Controls.Add(button);f.AcceptButton=button;if(test)f.Shown+=(o,e)=>{f.Refresh();button.PerformClick();if(installed)button.PerformClick();else f.Close();};
    Application.Run(f);
    return installed?0:1;
   }
  }
 }
}


