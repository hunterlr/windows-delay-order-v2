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
using System.Windows.Forms;

namespace WindowsDelayOrder
{
    public class Invoker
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

        //[DllImport("user32.dll")]
        //[return: MarshalAs(UnmanagedType.Bool)]
        //private static extern bool IsWindowVisible(IntPtr hWnd);



        private Thread t;
        private int wrongnum = 5;
        //private int timelimit = 10;

        private string ptname;
        private int[] baseAddress;
        private int comtime;
        private double value;

        private int istest;
        private int issecond;
        private int time;

        SimulateButton[] sb;

        private int buyaddr;
        private int selladdr;

        private const int BM_CLICK = 0xF5;

        private const int WM_LBUTTONDOWN = 0x0201;

        private const int WM_LBUTTONUP = 0x0202;


        //Form2 dwform;

        /*
         * msg[0]最新价3个,msg[1]成功提示,msg[2]失败提示,msg[3]线程停止标记,msg[4]线程运行时间
         */

        public delegate void CallbackFunc(string msg);
        public CallbackFunc AsynCallback;


        //public Invoker(string ptname, int baseAddress, int comtime, double value, SimulateButton[] sb, int istest,int issecond,int time, CallbackFunc callback)
        public Invoker(string ptname, int[] baseAddress, int comtime, double value, SimulateButton[] sb, int buyaddr, int selladdr, int istest,int issecond,int time, CallbackFunc callback)

        {
            this.ptname = ptname;
            this.baseAddress = baseAddress;
            this.comtime = comtime;
            this.value = value;
            this.sb = sb;
            this.buyaddr = buyaddr;
            this.selladdr = selladdr;

            this.istest = istest;
            this.issecond = issecond;
            this.time = time;
            AsynCallback = callback;
        }



        public void TheadMethod()
        {
            string[] msg = { "", "", "", "","" };
            string str;

            int i = 0;
            int j = 0;
            //List<Price> old = new List<Price>();

            Queue<Price[]> old = new Queue<Price[]>();

            int loopnum = comtime;

            //List<double> old = new List<double>();

            while (i < wrongnum)
            {
                try
                {
                    if (j < 10000)
                    {
                        j++;
                    }
                    else
                    {
                        GC.Collect();
                        j = 0;
                    }
                   

                    var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                    Int64 time = Convert.ToInt64(ts.TotalMilliseconds);
                    

                    if (old.Count > 0 && time == old.Last()[0].time)
                    {
                        continue;
                    }
                    //if (looptype == 1)
                    //{

                    //}
                    //else if(looptype == 2)
                    //{
                    //    loopnum = comtime / 2;
                    //    Thread.Sleep(1);

                    //}
                    //else
                    //{
                    //    loopnum = 1;
                    //    Thread.Sleep(comtime);

                    //file.WriteLine("");
                    Price[] p = new Price[3];
                    Price[] pold = new Price[3];

                    for (int n = 0; n < 3; n++)
                    {
                        p[n] = new Price();
                        p[n].time = time;
                        p[n].price = GetMem(baseAddress[n]);
                    }
                    
                    //if (istest == 1)
                    //{
                    //    using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"log.txt", true))
                    //    {
                    //        file.WriteLine(p.time + "," + p.price);
                    //        file.Close();
                    //    }
                    //}
                    msg[0] = p[0].price.ToString() + "," + p[1].price.ToString() + "," + p[2].price.ToString();

                    if (old.Count != 0)
                    {
                        msg[4] = (p[0].time - old.Last()[0].time).ToString();
                    }

                    //if (p.price == 0)
                    //{
                    //    //i++;
                    //    continue;
                    //}
                    i = 0;
                    //判断
                    if (old.Count == 0 || p[0].time - old.First()[0].time < loopnum)
                    {
                        old.Enqueue(p);
                        continue;
                    }
                    else
                    {
                        do
                        {
                            pold = old.Dequeue();
                        }
                        while (p[0].time - old.First()[0].time >= loopnum);
                        old.Enqueue(p);
                    }
                    
                    
                    //不勾选auto不判断
                    if (!Global.isauto)
                    {
                        if (Global.flag && istest == 2)
                        {
                            using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"log.txt", true))
                            {
                                foreach (Price[] pr in old)
                                {
                                    int k = 0;
                                    foreach (Price pn in pr) {
                                        file.WriteLine(pn.time + "," + pn.price + "," + k.ToString());
                                        k++;
                                    }
                                }
                                file.Close();
                            }
                            Global.flag = false;

                        }

                        msg[1] = msg[2] = msg[3] = "";
                        str = string.Join("|", msg);
                        AsynCallback(str);
                        continue;
                    }

                    int m = 0;
                    for (; m < p.Length ;m++)
                    {
                        if (p[m].price == 0)
                            continue;
                        //买涨，卖价涨幅超过万分之value时
                        if (p[m].price - pold[m].price + 0.00001 >= value)
                        {
                            if (sb != null)
                            {
                                AutoClickM(true);
                            }
                            if (buyaddr != 0 && selladdr != 0)
                            {
                                AutoClickB(true);
                            }

                            string s = "{0:yyyy/MM/dd HH:mm:ss} buy,from:{1} to:{2}";
                            msg[1] = string.Format(s, DateTime.Now, pold[m].price, p[m].price);
                            msg[3] = "1";
                            str = string.Join("|", msg);
                            AsynCallback(str);
                            Global.isauto = false;
                            if (istest != 0)
                            {
                                using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"order.txt", true))
                                {
                                    file.WriteLine(msg[1]);
                                    file.WriteLine("from:" + pold[m].time + "," + pold[m].price);
                                    file.WriteLine("to:" + p[m].time + "," + p[m].price);
                                    file.WriteLine("");
                                    file.Close();
                                }
                            }
                            m = 99;
                            break;
                        }
                        //买跌, 买家跌幅超过万分之value时
                        else if (pold[m].price - p[m].price + 0.00001 >= value)
                        {
                            if (p[m].price == 0)
                                continue;
                            if (sb != null)
                            {
                                AutoClickM(false);
                            }
                            if (buyaddr != 0 && selladdr != 0)
                            {
                                AutoClickB(false);
                            }
                            string s = "{0:yyyy/MM/dd HH:mm:ss} sell,from:{1} to:{2}";
                            msg[1] = string.Format(s, DateTime.Now, pold[m].price, p[m].price);
                            msg[3] = "1";
                            str = string.Join("|", msg);
                            AsynCallback(str);
                            Global.isauto = false;
                            if (istest != 0)
                            {
                                using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"order.txt", true))
                                {
                                    file.WriteLine(msg[1]);
                                    file.WriteLine("from:" + pold[m].time + "," + pold[m].price);
                                    file.WriteLine("to:" + p[m].time + "," + p[m].price);
                                    file.WriteLine("");
                                    file.Close();
                                }
                            }
                            m = 99;
                            break;
                        }
                    }
                    if (m == 99) {
                        continue;
                    }
                    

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

        private void AutoClickB(bool isbuy)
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



        private void AutoClickM(bool isbuy)
        {
            if (isbuy)
            {
                foreach (SimulateButton button in sb)
                {
                    MouseHelper.SetCursorPos(button.PointX, button.PointY);
                    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    //MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    //if (issecond != 0)
                    //{
                    //    Thread.Sleep(time);
                    //    MouseHelper.SetCursorPos(button.PointX + button.Distance, button.PointY);
                    //    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);                        
                    //}
                }

            }
            else
            {
                foreach (SimulateButton button in sb)
                {
                    MouseHelper.SetCursorPos(button.PointX + button.Distance, button.PointY);
                    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    //MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    //if (issecond != 0)
                    //{
                    //    Thread.Sleep(time);
                    //    MouseHelper.SetCursorPos(button.PointX, button.PointY);
                    //    MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    //}
                }
            }

        }


        private double GetMem(int baseAddress)
        {
            if (baseAddress == 0) {
                return 0;
            }

            //IntPtr hWnd = new IntPtr(baseAddress);
            //bool f = IsWindowVisible(hWnd);

            //if (!f) {
                //for (int i = 0; i < this.baseAddress.Length; i++)
                //{
                //    if (this.baseAddress[i] == baseAddress)
                //    {
                //        this.baseAddress[i] = 0;
                //    }
                //}
            //}
            

            if (ptname.Equals("极星"))
            {
                StringBuilder s = new StringBuilder(512);
                int h = GetWindowText(baseAddress, s, s.Capacity);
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

                bool flag1 = ReadProcessMemory(calcProcess, baseAddress, buffer1, sizeof(double), out readByte);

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
                        file.WriteLine(calcID + "," + calcProcess + "," + baseAddress + "," + BitConverter.ToDouble(buffer1, 0));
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
