using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsDelayOrder
{
    class BackgroundPost
    {
        private string _urlext;
        private string _msg;

        public BackgroundPost(string urlext,string msg) {
            this._urlext = urlext;
            this._msg = msg;
        }

        public void DoPost()
        {
            BackgroundWorker bgWorker = new BackgroundWorker();
            bgWorker.DoWork += new DoWorkEventHandler(bgWorker_DoWork);
            bgWorker.RunWorkerAsync();
        }

        public void bgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            string url = Global.url + this._urlext;
            string postdata = this._msg;
            try {
                string request = Httppost.request(url, postdata);
            }
            catch(Exception ex)
            {

            }

        }
    }
}
