using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Media;
using System.IO;
using System.Xml;
using System.Collections;
//关闭登录
using WebSocketSharp;
using System.Threading;
using Newtonsoft.Json;
//using System.Timers;

namespace WindowsDelayOrder
{
    public partial class Form1 : Form
    {

        //static string ptname;
        // static int baseAddress;
        private FrmShowRect m_frmRect;

        SimulateButton[] sb;
        SimulateButton[] fsb;

        SimulateButton[] cb;
        Invoker invoker;
        InvokerPrice invokerPrice;
        string soundfile = "\\sound.wav";

        bool autocreate = false;
        private System.Timers.Timer _timer;

        Form2 dwform;

        bool flag = false;

        int istest = 0;

        int issecond = 0;
        int time = 0;

        bool candrag = true;

        int delaytime;


        private IntPtr m_hWndTemp;                          //临时句柄
        private IntPtr m_hWndSelect;                        //选中的句柄
        private byte[] m_byTextBuffer;                      //GetWindowText GetClassName 需要的缓存


        public Form1()
        {
            InitializeComponent();
            InitializeConfig();

            InitializeWS();

            BackgroundWorker bgWorker = new BackgroundWorker();
            bgWorker.DoWork += new DoWorkEventHandler(bgWorker_DoWork);
            bgWorker.RunWorkerAsync("ping");

            m_frmRect = new FrmShowRect();
            m_byTextBuffer = new byte[256];
        }


        //初始化下拉菜单
        private void InitializeConfig()
        {

            
            //test 0:没有日志，1：监控后一直记录（去重）；2：关闭自动下单后，写入数组内数据
            try 
            {
                string xmlpath = Directory.GetCurrentDirectory() + "\\config.xml";

                DataSet xmlds = new DataSet();
                xmlds.ReadXml(xmlpath);
                comboBox1.DisplayMember = "name";
                comboBox1.ValueMember = "value";
                comboBox1.DataSource = xmlds.Tables["pt"];
                comboBox1.SelectedIndex = 0;

                comboBox2.DisplayMember = "name";
                comboBox2.ValueMember = "value";
                comboBox2.DataSource = xmlds.Tables["pt"];
                comboBox2.SelectedIndex = 0;

                DataTable dt = xmlds.Tables["button"];
                int col = dt.Rows.Count;
                fsb = new SimulateButton[col];
                for (int i = 0; i < col; i++)
                {
                    SimulateButton b = new SimulateButton();
                    b.PointX = int.Parse(dt.Rows[i]["pointx"].ToString());
                    b.PointY = int.Parse(dt.Rows[i]["pointy"].ToString());
                    b.Distance = int.Parse(dt.Rows[i]["distance"].ToString());
                    fsb[i] = b;
                }

                DataTable test = xmlds.Tables["Test"];
                istest = test == null?0:int.Parse(test.Rows[0]["test"].ToString());

                
                DataTable app = xmlds.Tables["App"];
                if (app != null)
                {
                    issecond = int.Parse(app.Rows[0]["second"].ToString());
                    time = int.Parse(app.Rows[0]["time"].ToString());
                }

                DataTable delay = xmlds.Tables["Delay"];
                if (delay != null)
                {
                    Global.delaytime = int.Parse(delay.Rows[0]["delaytime"].ToString());
                }

                DataTable cbuttont = xmlds.Tables["cbutton"];
                int count = cbuttont.Rows.Count;
                cb = new SimulateButton[count];
                for (int i = 0; i < col; i++)
                {
                    SimulateButton b = new SimulateButton();
                    b.PointX = int.Parse(cbuttont.Rows[i]["pointx"].ToString());
                    b.PointY = int.Parse(cbuttont.Rows[i]["pointy"].ToString());
                    cb[i] = b;
                }
                

                dwform = new Form2(cb);

            }
            catch(Exception ex)
            {
                MessageBox.Show("can not find config file!");
                Application.Exit();
            }
            

        }


        private void InitializeWS()
        {
            //重复登录
            //Global.ws.Send("{\"type\":\"loginuid\",\"uid\":\"" + Global.uid + "\"}");

            //关闭登录
            #if SOCKET
                        Global.ws.OnMessage += (sender, e) =>
                        {
                            //e.Data
                            WSRequest wsr = JsonConvert.DeserializeObject<WSRequest>(e.Data);
                            switch (wsr.action)
                            {
                                case "exit":
                                    Global.isclose = true;
                                    MessageBox.Show(wsr.msg);
                                    System.Environment.Exit(0);
                                    break;
                                default:
                                    break;
                            }
                            //MessageBox.Show(e.Data);
                        };
            #endif
        }


        public void bgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            //关闭登录
#if SOCKET
            while (true)
            {
                if (Global.uid == "" || Global.ws == null)
                {
                    MessageBox.Show("error");
                    System.Environment.Exit(0);
                }
                Global.ws.Send("{\"type\":\"ping\"}");
                Console.WriteLine("ping");
                Thread.Sleep(10000);
            }
#endif
            
        }


        //msg 0 显示价格，1成功标识，2成功后弹框，3,4时间
        public void UpdateTxtMethod(string str)
        {
            string[] msg = str.Split('|');
            if (radioButton1.Checked) 
            {
                string[] prices = msg[0].Split(',');
                newpricetLB1.Text = prices[0];
                newpricetLB2.Text = prices[1];
                newpricetLB3.Text = prices[2];
            }
            else
            {
                string[] prices = msg[0].Split(',');
                buypricelb.Text = prices[0];
                sellpricelb.Text = prices[1];
                newpricelb2.Text = prices[2];
            }
            timelb.Text = msg[4];
            if (msg[1] != "")
            {
                SoundPlay();
                resulttb.SelectionStart = resulttb.Text.Length;
                resulttb.AppendText(msg[1] + "\r\n");
                resulttb.ScrollToCaret();
                if (checkBox3.Checked == true) {
                    _timer = new System.Timers.Timer(delaytime * 1000); // 10000毫秒=10秒
                    _timer.Elapsed += OnTimedEvent;
                    _timer.AutoReset = false; // 设置为false，触发一次之后停止
                    _timer.Enabled = true; // 启动计时器
                }

                //关闭登陆
#if SOCKET
                string pmsg = "{\"type\":\"orderref\",\"uid\":\"" + Global.uid + "\",\"orderstring\":\"" + msg[1] + "\"}";
                Global.ws.Send(pmsg);
#endif

                if (Global.autocancel) {
                    //点击取消
                    BackgroundWorker bgWorker = new BackgroundWorker();
                    bgWorker.DoWork += new DoWorkEventHandler(bgWorker_AutoCancel);
                    bgWorker.RunWorkerAsync();
                }
                

                //string url = Global.url + "postmsg";
                //string postdata = "name=" + Global.uid + "&orderstring=" + msg[1];
                //string request = Httppost.request(url, postdata);

            }

            if (msg[2] != "")
            {
                MessageBox.Show(msg[2]);
                checkBox1.Checked = false;
            }

            if (msg[3] != "")
            {
                checkBox2.Checked = false;
            }


        }

        public void bgWorker_AutoCancel(object sender, DoWorkEventArgs e)
        {
            if (cb != null) {
                Thread.Sleep(Global.delaytime);

                if (cb != null) {
                    foreach (SimulateButton b in cb)
                    {
                        MouseHelper.SetCursorPos(b.PointX, b.PointY);
                        MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    }
                }
                

               
                //Thread.Sleep(500);
                //MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                //Thread.Sleep(150);
                //MouseHelper.mouse_event(MouseHelper.MOUSEEVENTF_LEFTDOWN | MouseHelper.MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
            }
            
        }



        public void AsynUpdateTxtMethod(string msg)
        {
            if (this.InvokeRequired)
            {
                if (radioButton1.Checked)
                {
                    this.BeginInvoke(new Invoker.CallbackFunc(UpdateTxtMethod), msg);
                }
                else
                {
                    this.BeginInvoke(new InvokerPrice.CallbackFunc(UpdateTxtMethod), msg);
                }

            }
            else
            {
                UpdateTxtMethod(msg);
            }
        }


        private void clearbtn_Click(object sender, EventArgs e)
        {
            resulttb.Text = "";
        }

        private void shbtn_Click(object sender, EventArgs e)
        {
            Tabttb();
        }

        private void Tabttb()
        {
            if (flag)
            {
                flag = !flag;
                shbtn.Text = "show";
                dwform.Hide();

                
            }
            else
            {
                flag = !flag;
                shbtn.Text = "hide";
                dwform.Show();
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            Tabttb();
        }

        private void SoundPlay()
        {
            string soundfileall = Directory.GetCurrentDirectory() + soundfile;
            if (File.Exists(soundfileall))
            {
                SoundPlayer player = new SoundPlayer();
                player.SoundLocation = soundfileall;
                player.Play();
            }
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                if (((CheckBox)sender).Checked == true)
                {

                    //if (bg.IsBusy)
                    //    return;
                    comboBox1.Enabled = false;
                    buymemtb1.Enabled = false;
                    buymemtb2.Enabled = false;
                    buymemtb3.Enabled = false;

                    comtimetb.Enabled = false;
                    valuetb.Enabled = false;

                    radioButton1.Enabled = false;
                    radioButton2.Enabled = false;

                    checkBox2.Enabled = true;

                    buyaddrtb.Enabled = false;
                    selladdrtb.Enabled = false;

                    candrag = false;



                    try
                    {
                        string ptname = comboBox1.SelectedValue.ToString();
                        int[] baseAddress = { 0, 0, 0 };

                        if (buymemtb1.Text != "")
                        {
                            baseAddress[0] = Convert.ToInt32(buymemtb1.Text, 16);
                        }
                        if (buymemtb2.Text != "")
                        {
                            baseAddress[1] = Convert.ToInt32(buymemtb2.Text, 16);
                        }
                        if (buymemtb3.Text != "")
                        {
                            baseAddress[2] = Convert.ToInt32(buymemtb3.Text, 16);
                        }

                        if (buymemtb1.Text == "" && buymemtb2.Text == "" && buymemtb3.Text == "") {
                            throw new Exception();
                        }



                        int comtime = Convert.ToInt32(comtimetb.Text);
                        double value = Convert.ToDouble(valuetb.Text);

                        int buyaddr = 0;
                        int selladdr = 0;

                        if (!IsMouseCB.Checked)
                        {
                            buyaddr = Convert.ToInt32(buyaddrtb.Text, 16);
                            selladdr = Convert.ToInt32(selladdrtb.Text, 16);
                        }

                        if (sb == null && (buyaddr == 0 || selladdr == 0))
                        {
                            throw new Exception();
                        }

                       


                        //invoker = new Invoker(ptname, baseAddress, comtime, value, sb, istest, issecond, time, AsynUpdateTxtMethod);
                        invoker = new Invoker(ptname, baseAddress, comtime, value,sb, buyaddr, selladdr, istest, issecond, time, AsynUpdateTxtMethod);
                        invoker.DoThread();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("please refill these configurations");
                        ((CheckBox)sender).Checked = false;
                    }



                }
                else
                {
                    comboBox1.Enabled = true;
                    buymemtb1.Enabled = true;
                    buymemtb2.Enabled = true;
                    buymemtb3.Enabled = true;

                    comtimetb.Enabled = true;
                    valuetb.Enabled = true;

                    buyaddrtb.Enabled = true;
                    selladdrtb.Enabled = true;

                    radioButton1.Enabled = true;
                    radioButton2.Enabled = true;

                    checkBox2.Checked = false;
                    checkBox2.Enabled = false;

                    candrag = true;

                    if (invoker != null)
                    {
                        invoker.Stop();

                    }
                }
            }
            else 
            {
                if (((CheckBox)sender).Checked == true)
                {
                    differencetb.Enabled = false;
                    selltb.Enabled = false;
                    buytb.Enabled = false;
                    newtb.Enabled = false;

                    radioButton1.Enabled = false;
                    radioButton2.Enabled = false;


                    checkBox2.Enabled = true;
                    candrag = false;
                    try
                    {
                        string ptname = comboBox2.SelectedValue.ToString();
                        int buyAddress = Convert.ToInt32(buytb.Text, 16);
                        int sellAddress = Convert.ToInt32(selltb.Text, 16);
                        int newAddress = Convert.ToInt32(newtb.Text, 16);
                        double pricediffrence = Convert.ToDouble(differencetb.Text);

                        int buyaddr = Convert.ToInt32(buyaddrtb.Text, 16);
                        int selladdr = Convert.ToInt32(selladdrtb.Text, 16);

                        invokerPrice = new InvokerPrice(ptname, buyAddress, sellAddress, newAddress, buyaddr, selladdr, pricediffrence, istest, AsynUpdateTxtMethod);
                        invokerPrice.DoThread();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("please refill these configurations");
                        ((CheckBox)sender).Checked = false;
                    }
                }
                else 
                {
                    differencetb.Enabled = true;
                    selltb.Enabled = true;
                    buytb.Enabled = true;
                    newtb.Enabled = true;

                    radioButton1.Enabled = true;
                    radioButton2.Enabled = true;
                    candrag = true;

                    checkBox2.Enabled = false;
                    if (invokerPrice != null)
                    {
                        invokerPrice.Stop();

                    }
                }
            }
            
        }


        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Global.isauto = ((CheckBox)sender).Checked;
            if (!((CheckBox)sender).Checked)
            {
                Global.flag = true;
            }
            else
            {
                string urlext = "postimage";
                string postdata = "imagetype=clickauto&uid=" + Global.uid + "&image=" + GetScreen.getScreen();
                BackgroundPost bgPost = new BackgroundPost(urlext, postdata);
                bgPost.DoPost();
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                groupTime.Visible = true;
                groupPrice.Visible = false;
            }
            else
            {
                groupTime.Visible = false;
                groupPrice.Visible = true;
            }
        }

        private void autocancelcb_CheckedChanged(object sender, EventArgs e)
        {
            Global.autocancel = autocancelcb.Checked;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag) {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
           
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag) {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.buymemtb1.Text = m_hWndTemp.ToString("X8");
            }
            
        }


        private void buypb_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag) { 
                m_frmRect.Show();
                timer1.Enabled = true;
            }
            
        }

        private void buypb_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag) {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.buyaddrtb.Text = m_hWndTemp.ToString("X8");
            }
            
        }

        private void sellpb_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
        }

        private void sellpb_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.selladdrtb.Text = m_hWndTemp.ToString("X8");
            }
            
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            Win32API.POINT pt = new Win32API.POINT();
            pt.X = MousePosition.X;
            pt.Y = MousePosition.Y;
            IntPtr hWnd = Win32API.WindowFromPoint(pt);
            if (hWnd == m_hWndTemp) return;
            Console.WriteLine(hWnd + "\t" + MousePosition.ToString());
            m_hWndTemp = hWnd;
            WindowInfo wi = this.GetWindowInfo(hWnd);
            //ucWindowInfo1.SetShow(wi, true);
            m_frmRect.AnimateSelect(wi.WndInfo.rcWindow.ToRectangle());
        }

        private WindowInfo GetWindowInfo(IntPtr hWnd)
        {
            WindowInfo windowInfo = new WindowInfo(hWnd);
            Win32API.WINDOWINFO wi = new Win32API.WINDOWINFO();
            Win32API.GetWindowInfo(hWnd, ref wi);
            //GetWindowInfo返回的ExStyle貌似有些问题
            wi.dwExStyle = (uint)Win32API.GetWindowLong(hWnd, Win32API.GWL_EXSTYLE);
            int len = Win32API.GetClassName(hWnd, m_byTextBuffer, m_byTextBuffer.Length);
            windowInfo.ClassName = Encoding.Default.GetString(m_byTextBuffer, 0, len);
            len = Win32API.GetWindowText(hWnd, m_byTextBuffer, m_byTextBuffer.Length);
            windowInfo.WindowText = Encoding.Default.GetString(m_byTextBuffer, 0, len);
            windowInfo.WndInfo = wi;
            return windowInfo;
        }


        private void IsMouseCB_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked == false)
            {
                sb = null;
                dwform.repaint(sb);
                ButtonBox.Show();
            }
            else
            {
                sb = fsb;
                dwform.repaint(sb);
                ButtonBox.Hide();
            }
        }

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
        }

        private void pictureBox2_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.buymemtb2.Text = m_hWndTemp.ToString("X8");
            }
        }

        private void pictureBox3_MouseDown(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Show();
                timer1.Enabled = true;
            }
        }

        private void pictureBox3_MouseUp(object sender, MouseEventArgs e)
        {
            if (candrag)
            {
                m_frmRect.Hide();
                timer1.Enabled = false;
                this.buymemtb3.Text = m_hWndTemp.ToString("X8");
            }
        }

        private void OnTimedEvent(Object source, System.Timers.ElapsedEventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    // 更新Form上的控件
                    checkBox2.Checked = true;

                }));
            }
            else
            {
                // 更新Form上的控件
                checkBox2.Checked = true;

            }
        }
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked == true) {
                //this.autocreate = false;
                try
                {
                    delaytime = Convert.ToInt32(timetb.Text);
                    timetb.Enabled = false;
                }
                catch {
                    MessageBox.Show("please refill these configurations");
                    ((CheckBox)sender).Checked = false;
                }
            }
            else
            {
                timetb.Enabled = true;
                if (_timer != null) {
                    _timer.Stop();
                    _timer.Dispose();
                }
                
            }
        }
    }

    class WSRequest
    {
        public string action { get; set; }
        public string status { get; set; }
        public string msg { get; set; }

    }

}
