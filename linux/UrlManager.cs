using System;
using System.Text;
using System.Text.RegularExpressions;

class UrlManager
{
    public static string Beautifier(string url)
    {
        if (Regex.IsMatch(url, @"^[a-zA-Z][a-zA-Z0-9+.-]*://"))
            return url;

        if (url.StartsWith("/"))
            return $"file://{url}";

        return $"http://{url}";
    }

    public static async Task Parse(Communication communication,string url)
    {
        if (url.StartsWith("http://") || url.StartsWith("https://"))
        {

            byte[] byteArray;

            unsafe
            {
                Console.WriteLine("Befor Call");
                byte *ptr = Kurl.Katzi_Get(url, out int length);
                Console.WriteLine("After Call");

                if (ptr == null)
                {
                    throw new Exception("NULL Pointer");
                }
                else
                {
                    byteArray = new Span<byte>(ptr,length).ToArray();
                }
            }
            
            await communication.BroadcastAsync(3, byteArray);
        }

        if (url.StartsWith("file://"))
        {
            string filePath = url[7..^0];
            byte[] byteArrayFile = System.IO.File.ReadAllBytes(filePath);

            string htmlHeaders = "HTTP/1.1 200 OK\r\nContent-Length: "+byteArrayFile.Length+"\r\nContent-Type: text/html; charset=utf-8\r\nEtag: \""+filePath+"\"\r\n\r\n";
            byte[] byteArrayHeaders = Encoding.ASCII.GetBytes(htmlHeaders);

            byte[] byteArray = new byte[byteArrayHeaders.Length + byteArrayFile.Length];

            Buffer.BlockCopy(byteArrayHeaders, 0, byteArray, 0, byteArrayHeaders.Length);
            Buffer.BlockCopy(byteArrayFile, 0, byteArray, byteArrayHeaders.Length, byteArrayFile.Length);

            await communication.BroadcastAsync(3, byteArray);
        }
    }
}