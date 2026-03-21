using System;
using System.IO;
using System.Net;
using System.Text;

namespace progressquest.Core
{
    /// <summary>
    /// 网络请求 - 移植自 Delphi Web.pas
    /// </summary>
    public class WebClient
    {
        private static bool proxyOK = true;

        public static bool ProxyOK
        {
            get => proxyOK;
            set => proxyOK = value;
        }

        /// <summary>
        /// 下载字符串
        /// </summary>
        public static string DownloadString(string url)
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "PQ6.4";
                request.Timeout = 10000;

                if (!proxyOK)
                {
                    request.Proxy = null;
                }

                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                throw new Exception($"Network error: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// URL 认证处理
        /// </summary>
        public static string AuthenticateUrl(string url, string login, string password)
        {
            if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(password))
            {
                // 在 URL 中插入认证信息
                var uri = new Uri(url);
                var builder = new UriBuilder(uri)
                {
                    UserName = Utilities.UrlEncode(login),
                    Password = Utilities.UrlEncode(password)
                };
                return builder.Uri.ToString();
            }
            return url;
        }
    }
}
