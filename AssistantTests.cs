using System;
using System.Drawing;
using System.Runtime.InteropServices;
internal static class AssistantTests {
 static void Check(bool ok,string name) { if(!ok) throw new Exception(name); Console.WriteLine("PASS: "+name); }
 static void Block(byte[] b,int size,int x,int y,int width,int height) {
  for(int j=y;j<y+height;j++) for(int i=x;i<x+width;i++) { int n=(j*size+i)*4; b[n]=255;b[n+1]=255; }
 }
 [STAThread] static void Main() {
  const int size=100; byte[] b=new byte[size*size*4];
  Check(!TargetDetector.Find(b,size,size,size*4,Color.Cyan,10,8).HasValue,"no target on empty screen");
  Block(b,size,60,44,10,10); Block(b,size,80,44,10,10);
  Point? p=TargetDetector.Find(b,size,size,size*4,Color.Cyan,10,8);
  Check(p.HasValue && p.Value.X==14 && p.Value.Y==-2,"nearest component, separate target centroids");
  Check(!TargetDetector.Find(b,size,size,size*4,Color.Red,10,8).HasValue,"reject different target color");
  Check(!TargetDetector.Find(b,size,size,size*4,Color.Cyan,10,100).HasValue,"reject regions below minimum size");
  b=new byte[size*size*4]; Block(b,size,0,0,10,10);
  Check(!TargetDetector.Find(b,size,size,size*4,Color.Cyan,10,8).HasValue,"circular search excludes corner targets");
  Check(TargetDetector.Movement(new Point(1,1),.15,12)==Point.Empty,"center dead zone");
  Check(TargetDetector.Movement(new Point(300,-300),.5,12)==new Point(12,-12),"signed movement and per-tick cap");
  Check(TargetDetector.Movement(new Point(20,-20),.15,12)==new Point(3,-3),"proportional mouse correction");
  Check(Marshal.SizeOf(typeof(Native.Input))==(IntPtr.Size==8?40:28),"Windows INPUT ABI layout");
  using(var form=new AssistantForm()) { Check(form.Text.Contains("Mouse Assist"),"desktop form initializes"); }
 }
}
