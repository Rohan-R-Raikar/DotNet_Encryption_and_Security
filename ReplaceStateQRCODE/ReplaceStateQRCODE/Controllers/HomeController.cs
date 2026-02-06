using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using ReplaceStateQRCODE.Models;

namespace ReplaceStateQRCODE.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            string baseUrl = $"{Request.Scheme}://{Request.Host}";
            string token = GenerateRandomToken(20);

            string url1 = $"{baseUrl}/Home/Pay1?token={token}";
            string url2 = $"{baseUrl}/Home/Pay2?token={token}";

            ViewData["QrCode1"] = GenerateQrCodeBase64(url1);
            ViewData["QrCode2"] = GenerateQrCodeBase64(url2);

            ViewData["Url1"] = url1;
            ViewData["Url2"] = url2;

            return View();
        }

        private string GenerateRandomToken(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            var token = new char[length];

            for (int i = 0; i < length; i++)
            {
                token[i] = chars[random.Next(chars.Length)];
            }

            return new string(token);
        }


        private string GenerateQrCodeBase64(string url)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            qrCodeImage.Save(ms, ImageFormat.Png);
                            string base64Image = Convert.ToBase64String(ms.ToArray());
                            return $"data:image/png;base64,{base64Image}";
                        }
                    }
                }
            }
        }


        public IActionResult Pay1(string token)
        {
            ViewData["Token"] = token;
            ViewData["UseReplaceState"] = true;
            return View("Pay");
        }

        public IActionResult Pay2(string token)
        {
            ViewData["Token"] = token;
            ViewData["UseReplaceState"] = false;
            return View("Pay");
        }

    }
}
