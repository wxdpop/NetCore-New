using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PXTNetCore.CommFramework
{
	public class HttpHelper
	{
		private static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        public static T Get<T>(string url, Dictionary<string, string> headers = null)
        {
            var str = Get(url, headers);
            return str.FromJson<T>();
        }

        public static string Get(string url, Dictionary<string, string> headers = null)
		{
			try
			{
				var request = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);
				if (request != null)
				{
					string retval = null;
					InitRequest(ref request);

                    // 加入api请求头
                    if (headers != null)
                    {
                        foreach (var item in headers)
                        {
                            request.Headers.Add(item.Key, item.Value);
                        }
                    }

                    using (var Response = request.GetResponse())
					{
						using (var reader = new System.IO.StreamReader(Response.GetResponseStream(), System.Text.Encoding.UTF8))
						{
							retval = reader.ReadToEnd();
						}
					}
					return retval;
				}
            }
            catch (Exception e)
            {
                logger.Error($"Request {url},Headers: {headers?.ToJson()} Failed message:{e.Message}");
            }
            return null;
		}
		/// <summary>
		/// 下载文件保存到本地
		/// </summary>
		/// <param name="url"></param>
		/// <param name="savePath"></param>
		/// <param name="headers"></param>
        public static void Download(string url, string savePath, Dictionary<string, string> headers = null)
        {
            try
            {
                var request = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);
                if (request != null)
                {
                    InitRequest(ref request);

                    // 加入api请求头
                    if (null != headers && headers.Count > 0)
                    {
                        foreach (var item in headers)
                        {
                            request.Headers.Add(item.Key, item.Value);
                        }
                    }

                    using (var stream = request.GetResponse().GetResponseStream())
                    {
                        var dir = Path.GetDirectoryName(savePath);
                        if (Directory.Exists(dir) == false)
                        {
                            Directory.CreateDirectory(dir);
                        }
                        //文件流，流信息读到文件流中，读完关闭
                        using (FileStream fs = File.Create(savePath))
                        {
                            //建立字节组，并设置它的大小是多少字节
                            byte[] bytes = new byte[102400];
                            int n = 1;
                            while (n > 0)
                            {
                                //一次从流中读多少字节，并把值赋给n，当读完后，n为0,并退出循环
                                n = stream.Read(bytes, 0, 10240);
                                fs.Write(bytes, 0, n); //将指定字节的流信息写入文件流中
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                logger.Error($"Download {url},Headers: {headers?.ToJson()} Failed message:{e.Message}");
            }
        }
        /// <summary>
        /// POST请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="headers"></param>
        /// <param name="body"></param>
        /// <param name="contentType">application/x-www-form-urlencoded; charset=utf-8 | application/json; charset=utf-8</param>
        /// <returns></returns>
        public static T Post<T>(string url, Dictionary<string, string> headers, string body, string contentType = "application/json; charset=utf-8")
        {
            var str = Post(url, headers, body, contentType);
            return str.FromJson<T>();
        }
        /// <summary>
        /// POST请求
        /// </summary>
        /// <param name="url"></param>
        /// <param name="headers"></param>
        /// <param name="body"></param>
        /// <param name="contentType">application/x-www-form-urlencoded; charset=utf-8 | application/json; charset=utf-8</param>
        /// <returns></returns>
		public static string Post(string url, Dictionary<string, string> headers, string body, string contentType = "application/json; charset=utf-8")
		{
            return Request("POST", url, headers, body, contentType);
		}

        /// <summary>
        /// Http请求
        /// </summary>
        /// <param name="method">请求方法：post,get...</param>
        /// <param name="url"></param>
        /// <param name="headers"></param>
        /// <param name="body"></param>
        /// <param name="contentType">application/x-www-form-urlencoded; charset=utf-8 | application/json; charset=utf-8</param>
        /// <returns></returns>
        public static T Request<T>(string method, string url, Dictionary<string, string> headers, string body, string contentType = "application/json; charset=utf-8")
        {
            var str = Request(method, url, headers, body, contentType);
            return str.FromJson<T>();
        }

        /// <summary>
        /// Http请求
        /// </summary>
        /// <param name="method">请求方法：post,get...</param>
        /// <param name="url"></param>
        /// <param name="headers"></param>
        /// <param name="body"></param>
        /// <param name="contentType">application/x-www-form-urlencoded; charset=utf-8 | application/json; charset=utf-8</param>
        /// <returns></returns>
        public static string Request(string method, string url, Dictionary<string, string> headers, string body, string contentType = "application/json; charset=utf-8")
        {
            try
            {
                var request = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(url);
                if (request != null)
                {
                    string retval = null;
                    InitRequest(ref request);

                    // 加入api请求头
                    if (headers != null)
                    {
                        foreach (var item in headers)
                        {
                            request.Headers.Add(item.Key, item.Value);
                        }
                    }

                    request.Method = method;
                    request.ServicePoint.Expect100Continue = false;
                    request.ContentType = contentType;
                    if (!string.IsNullOrWhiteSpace(body))
                    {
                        var bytes = System.Text.UTF8Encoding.UTF8.GetBytes(body);
                        request.ContentLength = bytes.Length;
                        using (var stream = request.GetRequestStream())
                        {
                            stream.Write(bytes, 0, bytes.Length);
                        }
                    }
                    using (var response = request.GetResponse())
                    {
                        using (var reader = new System.IO.StreamReader(response.GetResponseStream()))
                        {
                            retval = reader.ReadToEnd();
                        }
                    }
                    return retval;
                }
            }
            catch (Exception e)
            {
                logger.Error($"Request {url},Headers: {headers?.ToJson()},Body:{body} Failed message;{e.Message}");
            }
            return null;
        }

        /// <summary>
        /// POST 上传表单数据/上传文件
        /// </summary>
        /// <param name="url"></param>
        /// <param name="formItems">
        ///  文件上传 new DTOs.FormItemModel() { Key = "log1", Value = "", FileName = "log1.txt", FileContent = File.OpenRead("path") };
        ///  文本数据 new DTOs.FormItemModel() { Key = "id", Value = "id-test-id-test-id-test-id-test-id-test-" };
        /// </param>
        /// <param name="cookieContainer"></param>
        /// <param name="refererUrl"></param>
        /// <param name="encoding"></param>
        /// <param name="timeOut"></param>
        /// <param name="headers"></param>
        /// <returns></returns>
        public static string Post(string url, Dictionary<string, string> headers, List<FormItem> formItems, System.Net.CookieContainer cookieContainer = null, string refererUrl = null, Encoding encoding = null, int timeOut = 20000)
		{
			System.Net.HttpWebRequest request = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);

			#region 初始化请求对象  
			request.Method = "POST";
			request.Timeout = timeOut;
			request.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,*/*;q=0.8";
			request.KeepAlive = true;
			request.UserAgent = "Mozilla/5.0 (Windows NT 6.1; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/31.0.1650.57 Safari/537.36";

            // 加入api请求头
            if (headers != null)
            {
                foreach (var item in headers)
                {
                    request.Headers.Add(item.Key, item.Value);
                }
            }

            if (!string.IsNullOrEmpty(refererUrl))
				request.Referer = refererUrl;
			if (cookieContainer != null)
				request.CookieContainer = cookieContainer;
			#endregion

			string boundary = "----" + DateTime.Now.Ticks.ToString("x");//分隔符  
			request.ContentType = string.Format("multipart/form-data; boundary={0}", boundary);
			//请求流  
			var postStream = new MemoryStream();
			#region 处理Form表单请求内容  
			//是否用Form上传文件  
			var formUploadFile = formItems != null && formItems.Count > 0;
			if (formUploadFile)
			{
				//文件数据模板  
				string fileFormdataTemplate =
					"\r\n--" + boundary +
					"\r\nContent-Disposition: form-data; name=\"{0}\"; filename=\"{1}\"" +
					"\r\nContent-Type: application/octet-stream" +
					"\r\n\r\n";
				//文本数据模板  
				string dataFormdataTemplate =
					"\r\n--" + boundary +
					"\r\nContent-Disposition: form-data; name=\"{0}\"" +
					"\r\n\r\n{1}";
				foreach (var item in formItems)
				{
					string formdata = null;
					if (item.IsFile)
					{
						//上传文件  
						formdata = string.Format(
							fileFormdataTemplate,
							item.Key, //表单键  
							item.FileName);
					}
					else
					{
						//上传文本  
						formdata = string.Format(
							dataFormdataTemplate,
							item.Key,
							item.Value);
					}

					//统一处理  
					byte[] formdataBytes = null;
					//第一行不需要换行  
					if (postStream.Length == 0)
						formdataBytes = Encoding.UTF8.GetBytes(formdata.Substring(2, formdata.Length - 2));
					else
						formdataBytes = Encoding.UTF8.GetBytes(formdata);
					postStream.Write(formdataBytes, 0, formdataBytes.Length);

					//写入文件内容  
					if (item.FileContent != null && item.FileContent.Length > 0)
					{
						using (var stream = item.FileContent)
						{
							byte[] buffer = new byte[1024];
							int bytesRead = 0;
							while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
							{
								postStream.Write(buffer, 0, bytesRead);
							}
						}
					}
				}
				//结尾  
				var footer = Encoding.UTF8.GetBytes("\r\n--" + boundary + "--\r\n");
				postStream.Write(footer, 0, footer.Length);

			}
			else
			{
				request.ContentType = "application/x-www-form-urlencoded";
			}
			#endregion

			request.ContentLength = postStream.Length;

			#region 输入二进制流  
			if (postStream != null)
			{
				postStream.Position = 0;
				//直接写入流  
				Stream requestStream = request.GetRequestStream();

				byte[] buffer = new byte[1024];
				int bytesRead = 0;
				while ((bytesRead = postStream.Read(buffer, 0, buffer.Length)) != 0)
				{
					requestStream.Write(buffer, 0, bytesRead);
				}

				////debug  
				//postStream.Seek(0, SeekOrigin.Begin);  
				//StreamReader sr = new StreamReader(postStream);  
				//var postStr = sr.ReadToEnd();  
				postStream.Close();//关闭文件访问  
			}
			#endregion

			System.Net.HttpWebResponse response = (System.Net.HttpWebResponse)request.GetResponse();
			if (cookieContainer != null)
			{
				response.Cookies = cookieContainer.GetCookies(response.ResponseUri);
			}

			using (Stream responseStream = response.GetResponseStream())
			{
				using (StreamReader myStreamReader = new StreamReader(responseStream, encoding ?? Encoding.UTF8))
				{
					string retString = myStreamReader.ReadToEnd();
					return retString;
				}
			}
		}

		private static void InitRequest(ref System.Net.HttpWebRequest request)
		{
			request.Accept = "text/json,*/*;q=0.5";
			request.Headers.Add("Accept-Charset", "utf-8;q=0.7,*;q=0.7");
			request.Headers.Add("Accept-Encoding", "gzip, deflate, x-gzip, identity; q=0.9");
			request.AutomaticDecompression = System.Net.DecompressionMethods.GZip;
			request.Timeout = 60000;
		}
	}
	/// <summary>  
	/// 表单数据项  
	/// </summary>  
	public class FormItem
	{
		/// <summary>  
		/// 表单键，request["key"]  
		/// </summary>  
		public string Key { set; get; }
		/// <summary>  
		/// 表单值,上传文件时忽略，request["key"].value  
		/// </summary>  
		public string Value { set; get; }
		/// <summary>  
		/// 是否是文件  
		/// </summary>  
		public bool IsFile
		{
			get
			{
				if (FileContent == null || FileContent.Length == 0)
					return false;

				if (FileContent != null && FileContent.Length > 0 && string.IsNullOrWhiteSpace(FileName))
					throw new Exception("FileName is required");
				return true;
			}
		}
		/// <summary>  
		/// 上传的文件名  
		/// </summary>  
		public string FileName { set; get; }
		/// <summary>  
		/// 上传的文件内容  
		/// </summary>  
		public Stream FileContent { set; get; }
	}

}
