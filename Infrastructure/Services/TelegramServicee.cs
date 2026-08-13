using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class TelegramServicee : ITelegramService
    {
        private readonly HttpClient _httpClient;

        // ⚠️ تنبيه: يفضل نقل هذه البيانات لملف appsettings.json
        private readonly string _botToken = "8976671570:AAHE9jgMoJSnmfSsIVyWe7RWOVg_xDqjm3Q";
        private readonly string _chatId = "-1003945488234";

        public TelegramServicee()
        {
            _httpClient = new HttpClient();
        }

        public async Task<bool> SendReportAsync(string message, string phone, List<IFormFile> images)
        {
            try
            {
                // 1. استخراج الأرقام فقط من المدخلات
                var cleanPhone = new string(phone?.Where(char.IsDigit).ToArray() ?? Array.Empty<char>());

                // 2. معالجة كود الدولة تلقائياً (مصر +20)
                if (cleanPhone.StartsWith("0"))
                {
                    cleanPhone = "20" + cleanPhone.Substring(1);
                }
                else if (!cleanPhone.StartsWith("20") && cleanPhone.Length == 10)
                {
                    cleanPhone = "20" + cleanPhone;
                }

                // 3. تنسيق نص الرسالة بالرابط المباشر الصحيح
                var formattedMessage = $"{message}\n\n📱 **رقم الواتساب:** {phone}\n💬 **رابط الواتساب المباشر:** https://wa.me/{cleanPhone}";

                // رسالة فقط
                if (images == null || images.Count == 0)
                {
                    return await SendMessage(formattedMessage);
                }

                // صورة واحدة
                if (images.Count == 1)
                {
                    return await SendSinglePhoto(formattedMessage, images[0]);
                }

                // أكثر من صورة
                return await SendMediaGroup(formattedMessage, images);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }

        private async Task<bool> SendMessage(string message)
        {
            var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";

            using var form = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string,string>("chat_id", _chatId),
                new KeyValuePair<string,string>("text", message),
                new KeyValuePair<string,string>("parse_mode", "Markdown")
            });

            var response = await _httpClient.PostAsync(url, form);
            return response.IsSuccessStatusCode;
        }

        private async Task<bool> SendSinglePhoto(string message, IFormFile file)
        {
            var url = $"https://api.telegram.org/bot{_botToken}/sendPhoto";

            using var form = new MultipartFormDataContent();

            form.Add(new StringContent(_chatId), "chat_id");
            form.Add(new StringContent(message), "caption");
            form.Add(new StringContent("Markdown"), "parse_mode");

            using var stream = file.OpenReadStream();
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

            form.Add(fileContent, "photo", file.FileName);

            var response = await _httpClient.PostAsync(url, form);
            return response.IsSuccessStatusCode;
        }

        private async Task<bool> SendMediaGroup(string message, List<IFormFile> images)
        {
            var url = $"https://api.telegram.org/bot{_botToken}/sendMediaGroup";

            using var form = new MultipartFormDataContent();
            form.Add(new StringContent(_chatId), "chat_id");

            var media = new List<Dictionary<string, object>>();

            for (int i = 0; i < images.Count; i++)
            {
                var file = images[i];
                var stream = file.OpenReadStream();
                var fileContent = new StreamContent(stream);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                var attachName = $"photo{i}";
                form.Add(fileContent, attachName, file.FileName);

                var item = new Dictionary<string, object>
                {
                    { "type", "photo" },
                    { "media", $"attach://{attachName}" }
                };

                if (i == 0)
                {
                    item.Add("caption", message);
                    item.Add("parse_mode", "Markdown");
                }

                media.Add(item);
            }

            var mediaJson = JsonSerializer.Serialize(media);
            form.Add(new StringContent(mediaJson), "media");

            var response = await _httpClient.PostAsync(url, form);
            return response.IsSuccessStatusCode;
        }
    }
}