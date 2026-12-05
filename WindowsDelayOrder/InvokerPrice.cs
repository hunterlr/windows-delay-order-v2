using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace WindowsDelayOrder
{
    public class InvokerPrice
    {

        //得到窗体句柄的函数,FindWindow函数用来返回符合指定的类名( ClassName )和窗口名( WindowTitle )的窗口句柄
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindow(
        string lpClassName, // pointer to class name
        string lpWindowName // pointer to window name
        );


        [DllImport("User32.dll", CharSet = CharSet.Auto)]
        public static extern int GetWindowThreadProcessId(IntPtr hwnd, out int ID);


        //从指定内存中读取字节集数据
        [DllImportAttribute("kernel32.dll", EntryPoint = "ReadProcessMemory")]

        public static extern bool ReadProcessMemory(int hProcess, int lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesRead);

        //打开一个已存在的进程对象，并返回进程的句柄
        [DllImportAttribute("kernel32.dll", EntryPoint = "OpenProcess")]
        public static extern int OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);


        [DllImport("user32.dll ", CharSet = CharSet.Auto, ExactSpelling = true)]
        public static extern IntPtr GetDesktopWindow();
        [DllImport("user32.dll", EntryPoint = "GetDCEx", CharSet = CharSet.Auto, ExactSpelling = true)]
        private static extern IntPtr GetDCEx(IntPtr hWnd, IntPtr hrgnClip, int flags);

        [DllImport("user32.dll")]
        public static extern uint GetLastError();

        [DllImport("user32.dll", EntryPoint = "GetWindowText")]
        public static extern int GetWindowText(int hwnd, StringBuilder lpString, int cch);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int PostMessage(int hwnd, uint wMsg, int wParam, int lParam);


        private Thread t;
        private int wrongnum = 15;
        //private int timelimit = 10;

        private string ptname;
        private int buyAddress;
        private int sellAddress;
        private int newAddress;
        private int istest;
        private double pricediffrence;



        private int buyaddr;
        private int selladdr;

        private const int BM_CLICK = 0xF5;

        private const int WM_LBUTTONDOWN = 0x0201;

        private const int WM_LBUTTONUP = 0x0202;

        //Form2 dwform;

        /*
         * msg[0]最新价,msg[1]成功提示,msg[2]失败提示,msg[3]线程停止标记
         */

        public delegate void CallbackFunc(string msg);
        public CallbackFunc AsynCallback;


        public InvokerPrice(string ptname, int buyAddress, int sellAddress, int newAddress, int buyaddr, int selladdr, double pricediffrence, int istest, CallbackFunc callback)
        {
            this.ptname = ptname;
            this.buyAddress = buyAddress;
            this.sellAddress = sellAddress;
            this.newAddress = newAddress;
            this.istest = istest;
            this.pricediffrence = pricediffrence;
            this.buyaddr = buyaddr;
            this.selladdr = selladdr;
          
            AsynCallback = callback;
        }



        public void TheadMethod()
        {
            string[] msg = { "", "", "", "","" };
            string str;

            int i = 0;

            Int64 timeold;
            Int64 timenew;


            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            Int64 time = Convert.ToInt64(ts.TotalMilliseconds);

            timeold = time;

            while (i < wrongnum)
            {

                

                try
                {
                    double buyprice = GetMem(buyAddress);
                    double sellprice = GetMem(sellAddress);
                    double newprice = GetMem(newAddress);

                    msg[0] = buyprice + "," + sellprice + "," + newprice;


 


                    if (istest != 0) 
                    {
                        using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"logprice" + time + ".txt", true))
                        {
                            file.WriteLine("buyprice:" + buyprice + ",sellprice:" + sellprice + ",newprice:" + newprice + ",time:" + time);
                            file.Close();
                        }
                    }


                    //不勾选auto不判断
                    if (Global.isauto)
                    {
                        if (sellprice - newprice + 0.00001 >= pricediffrence)
                        {
                            AutoClick(true);
                            string s = "{0:yyyy/MM/dd HH:mm:ss} buy,sellprice:{1} newprice:{2}";
                            msg[1] = string.Format(s, DateTime.Now, sellprice, newprice);
                            msg[3] = "1";
                            str = string.Join("|", msg);
                            AsynCallback(str);
                            Global.isauto = false;

                            continue;
                        }

                        if (newprice - buyprice + 0.00001 >= pricediffrence)
                        {
                            AutoClick(false);
                            string s = "{0:yyyy/MM/dd HH:mm:ss} sell,buyprice:{1} newprice:{2}";
                            msg[1] = string.Format(s, DateTime.Now, buyprice, newprice);
                            msg[3] = "1";
                            str = string.Join("|", msg);
                            AsynCallback(str);
                            Global.isauto = false;

                            continue;
                        }

                    }

                    var tsnew = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                    timenew = Convert.ToInt64(tsnew.TotalMilliseconds);

                    
                    Int64 t = timenew - timeold;

                    timeold = timenew;
                    if (t == 0) { continue; }

                    msg[4] = t.ToString();

                    msg[1] = msg[2] = msg[3] = "";
                    str = string.Join("|", msg);
                    AsynCallback(str);
                
                }
                catch (Exception ex)
                {

                    string wrongcode = ex.Message;
                    if (wrongcode == "-1")
                    {
                        i++;
                    }
                    else if (wrongcode == "-99")
                    {
                        msg[2] = "can not find the window!";
                        msg[3] = "1";
                        str = string.Join("|", msg);
                        AsynCallback(str);
                        return;
                    }
                }
            }

            msg[2] = "failed to read data!";
            msg[3] = "1";
            str = string.Join("|", msg);
            AsynCallback(str);
        }


        private void AutoClick(bool isbuy)
        {
            if (isbuy)
            {
                //PostMessage(buyaddr, BM_CLICK, 0, 0);
                PostMessage(buyaddr, WM_LBUTTONDOWN, 0, 0);
                PostMessage(buyaddr, WM_LBUTTONUP, 0, 0);


            }
            else
            {
                //PostMessage(selladdr, BM_CLICK, 0, 0);
                PostMessage(selladdr, WM_LBUTTONDOWN, 0, 0);
                PostMessage(selladdr, WM_LBUTTONUP, 0, 0);
            }

        }

        //private void AutoClick(bool isbuy)
        //{
        //    if (isbuy)
        //    {
        //        foreach (SimulateButton button in sb)
        //        {
        //            MouseHelper.SetCursorPos(button.PointX, button.PointY);
        //            MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        //            MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        //            //if (issecond != 0)
        //            //{
        //            //    Thread.Sleep(time);
        //            //    MouseHelper.SetCursorPos(button.PointX + button.Distance, button.PointY);
        //            //    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);                        
        //            //}
        //        }

        //    }
        //    else
        //    {
        //        foreach (SimulateButton button in sb)
        //        {
        //            MouseHelper.SetCursorPos(button.PointX + button.Distance, button.PointY);
        //            MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        //            MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        //            //if (issecond != 0)
        //            //{
        //            //    Thread.Sleep(time);
        //            //    MouseHelper.SetCursorPos(button.PointX, button.PointY);
        //            //    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        //            //}
        //        }
        //    }

        //}


        private double GetMem(int address)
        {
            if (ptname.Equals("极星"))
            {
                StringBuilder s = new StringBuilder(512);
                int h = GetWindowText(address, s, s.Capacity);
                double d = Convert.ToDouble(s.ToString());
                return d;
            }

            IntPtr hwnd = FindWindow(null, ptname);
            if (hwnd != IntPtr.Zero)
            {

                const int PROCESS_ALL_ACCESS = 0x1F0FFF;
                //const int PROCESS_VM_READ = 0x0010;
                //const int PROCESS_VM_WRITE = 0x0020;
                int calcID;
                int calcProcess;

                int readByte;
                byte[] buffer1 = new byte[8];
                byte[] buffer2 = new byte[8];


                GetWindowThreadProcessId(hwnd, out calcID);
                calcProcess = OpenProcess(PROCESS_ALL_ACCESS, false, calcID);

                if (calcProcess == 0)
                {
                    Console.WriteLine(GetLastError());
                }
                
                //var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                //string time = Convert.ToInt64(ts.TotalMilliseconds).ToString();

                bool flag1 = ReadProcessMemory(calcProcess, address, buffer1, sizeof(double), out readByte);

                //test
                //bool flag2 = ReadProcessMemory(calcProcess, baseAddress + 8, buffer2, sizeof(double), out readByte);
                bool flag2 = true;

                if (flag1 && flag2)
                {
                    return BitConverter.ToDouble(buffer1, 0);
                }
                else
                {
                    
                    
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"error.txt", true))
                    {
                        file.WriteLine(calcID + "," + calcProcess + "," + address + "," + BitConverter.ToDouble(buffer1, 0));
                        file.Close();
                    }
                    throw (new Exception("-1"));
                }
            }
            else
            {
                throw (new Exception("-99"));
            }
        }



        public void DoThread()
        {
            t = new Thread(new ThreadStart(delegate
            {
                TheadMethod();
            }));
            t.IsBackground = true;

            t.Start();
        }

        public void Stop()
        {
            t.Abort();
        }
    }
}
