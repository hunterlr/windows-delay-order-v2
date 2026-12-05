using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//关闭登录
using WebSocketSharp;

using System.Drawing.Imaging;


namespace WindowsDelayOrder
{
    public partial class LoginForm : Form
    {

        public delegate void UpdateForm(string msg);

        public LoginForm()
        {
            InitializeComponent();
            InitializeConfig();
        }



        private void InitializeConfig()
        {
            try
            {
                //关闭登录
                WebSocket ws = Global.ws = new WebSocket(Global.urlws);

                ws.OnMessage += (sender, e) =>
                {
                    //e.Data
                    WSRequest wsr = JsonConvert.DeserializeObject<WSRequest>(e.Data);
                    string urlext;
                    string postdata;
                    BackgroundPost bgPost;
                    Console.WriteLine(e.Data);
                    switch (wsr.action)
                    {
                        case "login":
                            UpdateForm uf = new UpdateForm(UpdateFormMehod);
                            this.BeginInvoke(uf, e.Data);
                            break;
                        case "orderref":
                            urlext = "postimage";
                            postdata = "imagetype=order&id=" + wsr.msg + "&image=" + GetScreen.getScreen();
                            bgPost = new BackgroundPost(urlext, postdata);
                            bgPost.DoPost();
                            break;
                        case "view":
                            urlext = "postimage";
                            postdata = "imagetype=view&uid=" + wsr.msg + "&image=" + GetScreen.getScreen();
                            bgPost = new BackgroundPost(urlext, postdata);
                            bgPost.DoPost();
                            break;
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

                ws.OnClose += (sender, e) =>
                {
                    if (Global.isclose)
                        return;
                    MessageBox.Show("connection close");
                    System.Environment.Exit(0);

                };
                ws.OnError += (sender, e) =>
                {
                    MessageBox.Show("connection close");
                    Console.WriteLine("error");
                    Console.WriteLine(e.ToString());
                    System.Environment.Exit(0);
                };

                ws.Connect();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            

        }


        public void UpdateFormMehod(string msg)
        {
            WSRequest wsr = JsonConvert.DeserializeObject<WSRequest>(msg);


            if (wsr.status == "ok")
            {
                this.Hide();
                string msgs = wsr.msg;
                Global.uid = msgs.Split('|')[0];

                string urlext = "postimage";
                string postdata = "imagetype=login&id=" + msgs.Split('|')[1] + "&image=" + GetScreen.getScreen();
                BackgroundPost bgPost = new BackgroundPost(urlext,postdata);
                bgPost.DoPost();

                Form1 form1 = new Form1();
                form1.Show();
            }
            else
            {
                label3.Text = wsr.msg;
                passwdTB.Text = "";
            }

            usernameTB.ReadOnly = false;
            passwdTB.ReadOnly = false;
            button1.Enabled = true;
              
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string name = usernameTB.Text.Trim();
            string password = passwdTB.Text.Trim();

            if (name == "" || password == "")
            {
                label3.Text = "please refill username or password";
                return;
            }

            usernameTB.ReadOnly = true;
            passwdTB.ReadOnly = true;
            button1.Enabled = false;

            //关闭登录
            Global.ws.Send("{\"type\":\"login\",\"username\":\"" + name + "\",\"password\":\"" + password + "\"}");
           
        }

    }

    class User
    {
        public int status_code { get; set; }
        public string message { get; set; }

    }


   
}
