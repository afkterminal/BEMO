using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

internal static class Native {
 [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr w);
 [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr w);
 [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr w);
 [DllImport("user32.dll")] internal static extern bool GetClientRect(IntPtr w,out Rect r);
 [DllImport("user32.dll")] internal static extern bool ClientToScreen(IntPtr w,ref Point p);
 internal delegate bool Callback(IntPtr w,IntPtr p);
 [DllImport("user32.dll")] internal static extern bool EnumWindows(Callback callback,IntPtr p);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] internal static extern int GetWindowText(IntPtr w,StringBuilder text,int size);
 [DllImport("user32.dll")] internal static extern bool RegisterHotKey(IntPtr w,int id,uint modifiers,uint key);
 [DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr w,int id);
 [StructLayout(LayoutKind.Sequential)] internal struct Rect { public int Left,Top,Right,Bottom; }
 [StructLayout(LayoutKind.Sequential)] internal struct Mouse { public int X,Y; public uint Data,Flags,Time; public UIntPtr Extra; }
 // MOUSEINPUT is the largest INPUT union member; sequential alignment handles x86/x64.
 [StructLayout(LayoutKind.Sequential)] internal struct Input { public uint Type; public Mouse Mouse; }
 [DllImport("user32.dll",SetLastError=true)] internal static extern uint SendInput(uint count,Input[] inputs,int size);
}
internal static class TargetDetector {
 internal static Point? Find(byte[] pixels,int width,int height,int stride,Color color,int tolerance,int minimum) {
  int w=(width+1)/2,h=(height+1)/2; bool[] mask=new bool[w*h];
  for(int y=0;y<h;y++) for(int x=0;x<w;x++) {
   int i=y*2*stride+x*8;
   mask[y*w+x]=Math.Abs(pixels[i]-color.B)<=tolerance && Math.Abs(pixels[i+1]-color.G)<=tolerance && Math.Abs(pixels[i+2]-color.R)<=tolerance;
  }
  int[] queue=new int[mask.Length]; Point? best=null; double distance=double.MaxValue;
  for(int start=0;start<mask.Length;start++) {
   if(!mask[start]) continue;
   int head=0,tail=1; queue[0]=start; mask[start]=false; long sx=0,sy=0;
   while(head<tail) {
    int n=queue[head++],x=n%w,y=n/w; sx+=x*2; sy+=y*2;
    if(x>0) Add(n-1,mask,queue,ref tail); if(x+1<w) Add(n+1,mask,queue,ref tail);
    if(y>0) Add(n-w,mask,queue,ref tail); if(y+1<h) Add(n+w,mask,queue,ref tail);
   }
   if(tail<minimum) continue;
   Point p=new Point((int)(sx/tail)-width/2,(int)(sy/tail)-height/2);
   double d=(double)p.X*p.X+(double)p.Y*p.Y;
   if(d<distance && d<=Math.Pow(Math.Min(width,height)/2.0,2)) { best=p; distance=d; }
  }
  return best;
 }
 private static void Add(int i,bool[] mask,int[] queue,ref int tail) { if(mask[i]) { mask[i]=false; queue[tail++]=i; } }
 internal static Point Movement(Point error,double strength,int limit) {
  if(error.X*error.X+error.Y*error.Y<=4) return Point.Empty;
  return new Point((int)Math.Round(Math.Max(-limit,Math.Min(limit,error.X*strength))), (int)Math.Round(Math.Max(-limit,Math.Min(limit,error.Y*strength))));
 }
}
internal sealed class WindowChoice {
 internal IntPtr Handle; internal string Title;
 public override string ToString() { return Title; }
}
internal sealed class AssistantForm : Form {
 readonly ComboBox windows=new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList,Width=420 };
 readonly Label status=new Label { AutoSize=true,Text="OFF - select your trainer, focus it, then press T." };
 readonly Button colorButton=new Button { Text="Target color",Width=140,BackColor=Color.Cyan,UseVisualStyleBackColor=false };
 readonly NumericUpDown tolerance=Number(5,100,35),radius=Number(40,320,180),strength=Number(1,100,15),minimum=Number(2,500,8);
 readonly Timer timer=new Timer { Interval=16 };
 bool enabled,hotkeysReady; Color targetColor=Color.Cyan; Bitmap capture; byte[] pixels;
 static NumericUpDown Number(int min,int max,int value) { return new NumericUpDown { Minimum=min,Maximum=max,Value=value,Width=90 }; }
 internal AssistantForm() {
  Text="Vector Range - Mouse Assist"; ClientSize=new Size(580,410); FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=false;
  var panel=new FlowLayoutPanel { Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(18) }; Controls.Add(panel);
  panel.Controls.Add(new Label { Text="T = ON     Y = OFF     |     Starts OFF",AutoSize=true,Font=new Font(Font,FontStyle.Bold) });
  panel.Controls.Add(new Label { Text="Choose an open trainer window (refresh after launching it).",AutoSize=true });
  var row=new FlowLayoutPanel { Width=540,Height=36 }; row.Controls.Add(windows);
  var refresh=new Button { Text="Refresh",Width=85 }; refresh.Click+=(s,e)=>RefreshWindows(); row.Controls.Add(refresh); panel.Controls.Add(row);
  panel.Controls.Add(colorButton);
  colorButton.Click+=(s,e)=> { Disable("OFF - target color changed."); using(var d=new ColorDialog { Color=targetColor,FullOpen=true }) if(d.ShowDialog(this)==DialogResult.OK) { targetColor=d.Color; colorButton.BackColor=targetColor; } };
  AddSetting(panel,"Color tolerance (RGB)",tolerance); AddSetting(panel,"Search radius (screen pixels)",radius); AddSetting(panel,"Mouse strength (%)",strength); AddSetting(panel,"Minimum matching samples",minimum);
  panel.Controls.Add(status);
  panel.Controls.Add(new Label { Width=530,Height=85,Text="Use a solid target color distinct from the scenery. Start with low strength.\nFocus changes turn assistance OFF; press T again in your trainer.\nUse borderless/windowed display. Firing stays manual.\nSettings apply to this session. Close this app to release T and Y." });
  windows.SelectedIndexChanged+=(s,e)=>Disable("OFF - window changed."); timer.Tick+=(s,e)=>Tick();
  Shown+=(s,e)=> { RefreshWindows(); if(!hotkeysReady) status.Text="OFF - T or Y is in use. Close the conflicting app and restart."; timer.Start(); };
  FormClosed+=(s,e)=> { timer.Dispose(); if(capture!=null) capture.Dispose(); };
 }
 void AddSetting(FlowLayoutPanel panel,string label,NumericUpDown control) {
  var row=new FlowLayoutPanel { Width=530,Height=30 }; row.Controls.Add(new Label { Text=label,Width=310 }); row.Controls.Add(control); panel.Controls.Add(row);
  control.ValueChanged+=(s,e)=>Disable("OFF - settings changed.");
 }
 protected override void OnHandleCreated(EventArgs e) {
  base.OnHandleCreated(e);
  bool on=Native.RegisterHotKey(Handle,1,0x4000,0x54),off=Native.RegisterHotKey(Handle,2,0x4000,0x59); hotkeysReady=on&&off;
  if(!hotkeysReady) { Native.UnregisterHotKey(Handle,1); Native.UnregisterHotKey(Handle,2); }
 }
 protected override void OnHandleDestroyed(EventArgs e) { Native.UnregisterHotKey(Handle,1); Native.UnregisterHotKey(Handle,2); base.OnHandleDestroyed(e); }
 protected override void WndProc(ref Message m) {
  if(m.Msg==0x0312) {
   if(m.WParam.ToInt32()==2) Disable("OFF - Y pressed.");
   if(m.WParam.ToInt32()==1 && hotkeysReady) {
    var choice=windows.SelectedItem as WindowChoice;
    if(choice!=null && Native.IsWindow(choice.Handle) && Native.GetForegroundWindow()==choice.Handle) { enabled=true; status.Text="ON - searching for target color."; }
    else Disable("OFF - focus the selected trainer before pressing T.");
   }
  }
  base.WndProc(ref m);
 }
 void Disable(string message) { enabled=false; status.Text=message; }
 void RefreshWindows() {
  Disable("OFF - select your trainer, focus it, then press T."); windows.Items.Clear();
  Native.EnumWindows((window,param)=> {
   if(window==Handle || !Native.IsWindowVisible(window)) return true;
   var text=new StringBuilder(512); Native.GetWindowText(window,text,text.Capacity);
   if(text.Length>0) windows.Items.Add(new WindowChoice { Handle=window,Title=text.ToString() }); return true;
  },IntPtr.Zero);
  if(windows.Items.Count>0) windows.SelectedIndex=0;
 }
 void Tick() {
  if(!enabled) return;
  var choice=windows.SelectedItem as WindowChoice;
  if(choice==null || !Native.IsWindow(choice.Handle) || Native.GetForegroundWindow()!=choice.Handle || Native.IsIconic(choice.Handle)) { Disable("OFF - trainer lost focus. Press T to resume."); return; }
  try {
   Native.Rect rect; Point origin=Point.Empty;
   if(!Native.GetClientRect(choice.Handle,out rect) || !Native.ClientToScreen(choice.Handle,ref origin)) { Disable("OFF - cannot read trainer window."); return; }
   int width=rect.Right-rect.Left,height=rect.Bottom-rect.Top,r=Math.Min((int)radius.Value,Math.Min(width,height)/2);
   if(r<10) { Disable("OFF - trainer window is too small."); return; }
   var area=new Rectangle(origin.X+width/2-r,origin.Y+height/2-r,r*2,r*2);
   if(!SystemInformation.VirtualScreen.Contains(area)) { Disable("OFF - move the trainer fully onto the screen."); return; }
   if(capture==null || capture.Width!=area.Width) { if(capture!=null) capture.Dispose(); capture=new Bitmap(area.Width,area.Height,PixelFormat.Format32bppRgb); pixels=new byte[area.Width*area.Height*4]; }
   using(var g=Graphics.FromImage(capture)) g.CopyFromScreen(area.Location,Point.Empty,area.Size,CopyPixelOperation.SourceCopy);
   BitmapData data=capture.LockBits(new Rectangle(Point.Empty,capture.Size),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb); Point? target;
   try { Marshal.Copy(data.Scan0,pixels,0,pixels.Length); target=TargetDetector.Find(pixels,capture.Width,capture.Height,data.Stride,targetColor,(int)tolerance.Value,(int)minimum.Value); }
   finally { capture.UnlockBits(data); }
   if(!target.HasValue) { status.Text="ON - no matching target in radius."; return; }
   Point move=TargetDetector.Movement(target.Value,(double)strength.Value/100,12);
   if(Native.GetForegroundWindow()!=choice.Handle) { Disable("OFF - trainer lost focus."); return; }
   if(move!=Point.Empty) {
    var input=new Native.Input { Type=0,Mouse=new Native.Mouse { X=move.X,Y=move.Y,Flags=1 } };
    if(Native.SendInput(1,new[] { input },Marshal.SizeOf(typeof(Native.Input)))!=1) { Disable("OFF - Windows rejected mouse input."); return; }
   }
   status.Text="ON - tracking matching target.";
  } catch(Exception error) { Disable("OFF - capture/input error: "+error.Message); }
 }
}
