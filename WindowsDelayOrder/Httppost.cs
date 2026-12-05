using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace WindowsDelayOrder
{
    class Httppost
    {
        public static string request(string url,string postdata)
        {
            WebRequest request = WebRequest.Create(url);
            request.Method = "POST";

            //post传参数  
            byte[] bytes = Encoding.ASCII.GetBytes(postdata);
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = postdata.Length;
            Stream sendStream = request.GetRequestStream();
            sendStream.Write(bytes, 0, bytes.Length);
            sendStream.Close();

            //得到返回值  
            WebResponse response = request.GetResponse();
            string msg = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("gb2312")).ReadToEnd();
            return msg;
        }
    }
}
