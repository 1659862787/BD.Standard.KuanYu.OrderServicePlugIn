
using Kingdee.BOS.WebApi.Client;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;

namespace BD.Standard.KY.OrderServicePlugIn
{
    class Http
    {
        static readonly string tokenURL = ConfigurationManager.AppSettings["tokenURL"];
        static readonly string client_id = ConfigurationManager.AppSettings["client_id"];
        static readonly string client_secret = ConfigurationManager.AppSettings["client_secret"];
        static readonly string redirect_uri = ConfigurationManager.AppSettings["redirect_uri"];
        static readonly string username = ConfigurationManager.AppSettings["username"];
        static readonly string password = ConfigurationManager.AppSettings["password"];
        static string access_token = string.Empty;

        static string clienturl = ConfigurationManager.AppSettings["clienturl"];
        static string loginid = ConfigurationManager.AppSettings["loginid"];
        static string user =  ConfigurationManager.AppSettings["user"];
        static string pass = ConfigurationManager.AppSettings["pass"];
        static string lau = ConfigurationManager.AppSettings["lau"];

        /// <summary>
        /// 获取宽域token
        /// </summary>
        /// <returns></returns>
        public static string GetToken()
        {

            string strData = "grant_type=password&client_id=" + client_id + "&client_secret=" + client_secret + "" +
                    "&redirect_uri=" + redirect_uri + "&username=" + username + "&password=" + password + "";

            string strtoken = GetHttpPost(tokenURL, strData);
            JObject token = JObject.Parse(strtoken);

            access_token = token["access_token"].ToString();
            //id = token["id"].ToString();
            //issued_at = token["issued_at"].ToString();
            //token_type = token["token_type"].ToString();

            return access_token;
        }

        /// <summary>
        /// 获取token的post请求
        /// </summary>
        /// <param name="strUrl">url地址</param>
        /// <param name="strData">参数</param>
        /// <returns></returns>
        public static string GetHttpPost(string strUrl, string strData)
        {
            string strReturn = string.Empty;
            try
            {
                byte[] bytData = Encoding.UTF8.GetBytes(strData);
                HttpWebRequest NewRequest = WebRequest.Create(strUrl) as HttpWebRequest;
                NewRequest.Method = "post";
                NewRequest.ContentType = "application/x-www-form-urlencoded";
                NewRequest.ContentLength = bytData.Length;
                if (!string.IsNullOrEmpty(access_token))
                    NewRequest.Headers.Add("Authorization", "Bearer " + access_token);
                Stream Writer = NewRequest.GetRequestStream();
                Writer.Write(bytData, 0, bytData.Length);
                Writer.Close();
                // 获取响应
                HttpWebResponse NewResponse = NewRequest.GetResponse() as HttpWebResponse;
                // 读取响应
                Stream ResponseStream = NewResponse.GetResponseStream();

                StreamReader ResponseReader = new StreamReader(ResponseStream, Encoding.UTF8);
                strReturn = ResponseReader.ReadToEnd();

                ResponseStream.Dispose();
                ResponseReader.Dispose();
            }
            catch (Exception e)
            {
                strReturn = e.Message;
            }

            return strReturn;
        }

        #region 数据get请求
        public static string Get(string url,string sql)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                url = "https://api.xiaoshouyi.com/rest/data/v2/query?q=select " + sql;
            }
            else url += sql;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.ContentType = "application/json;charset=UTF-8";
            if (!string.IsNullOrEmpty(access_token))  request.Headers.Add("Authorization", "Bearer " + access_token);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.UTF8);
            string retString = myStreamReader.ReadToEnd();
            
            myStreamReader.Close();
            myResponseStream.Close();
            return retString;
        }
        #endregion 数据get请求

        #region 数据post请求
        public static string PreOrgPost(string url, string data)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            if (!string.IsNullOrEmpty(access_token)) request.Headers.Add("Authorization", "Bearer " + access_token);
            string strContent = data;
            using (StreamWriter dataStream = new StreamWriter(request.GetRequestStream()))
            {
                dataStream.Write(strContent);
                dataStream.Close();
            }
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string encoding = response.ContentEncoding;
            if (encoding == null || encoding.Length < 1)
            {
                encoding = "UTF-8"; //默认编码  
            }
            StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding(encoding));
            string retString = reader.ReadToEnd();
            return retString;
        }
        #endregion

        /// <summary>
        /// 获取K3client
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, object> K3CloudApi()
        {
            Dictionary<string,object> hash = new Dictionary<string, object>();
            K3CloudApiClient client = new K3CloudApiClient(clienturl);
            var loginResult = client.ValidateLogin(loginid, user, pass, Convert.ToInt32(lau));
            var result = JObject.Parse(loginResult)["LoginResultType"].Value<int>();
            hash.Add("client", client);
            hash.Add("result", result);
            return hash;
        }

        public static Dictionary<string, object> K3CloudApi(string str)
        {
            Dictionary<string, object> hash = new Dictionary<string, object>();
            K3CloudApiClient client = new K3CloudApiClient(clienturl);
            var loginResult = client.ValidateLogin(loginid, user, pass, Convert.ToInt32(lau));
            var result = JObject.Parse(loginResult)["LoginResultType"].Value<int>();
            hash.Add("client", client);
            hash.Add("result", result);
            return hash;
        }




        public static string Delete(string url)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "DELETE";
            request.ContentType = "application/json;charset=UTF-8";
            if (!string.IsNullOrEmpty(access_token)) request.Headers.Add("Authorization", "Bearer " + access_token);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.UTF8);
            string retString = myStreamReader.ReadToEnd();

            myStreamReader.Close();
            myResponseStream.Close();
            return retString;
        }
    }
}
