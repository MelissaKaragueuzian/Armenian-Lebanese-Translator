using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace ArmenianLebaneseTranslator
{
    internal static class Phrasebook
    {
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };

        // Traditional Armenian spelling, paired with everyday Lebanese Arabic.
        public static readonly string[][] Entries = @"
Everyday|Բարեւ|مرحبا
Everyday|Բարի լոյս|صباح الخير
Everyday|Բարի երեկոյ|مسا الخير
Everyday|Շնորհակալութիւն|شكراً
Everyday|Խնդրեմ|تكرم
Everyday|Ներեցէք|عفواً
Everyday|Ցտեսութիւն|مع السلامة
Everyday|Այո|إيه
Everyday|Ոչ|لأ
Everyday|Ինչպէ՞ս ես|كيفك
Everyday|Լաւ եմ|منيح
Everyday|Բարի եկար|أهلا وسهلا
Everyday|Չեմ հասկնար|ما عم بفهم
Everyday|Ի՞նչ է անունդ|شو اسمك
Everyday|Ո՞ւր ես|وينك
Everyday|Որքա՞ն է|قدّيش
Everyday|Ես հայերէն կը խօսիմ։|بحكي أرمني.
Everyday|Դուն լիբանաներէն կը խօսի՞ս։|بتحكي لبناني؟
Everyday|Կրնա՞ս ինծի օգնել։|فيك تساعدني؟
Everyday|Շատ շնորհակալ եմ։|شكراً كتير.
Everyday|Ուրախ եմ քեզ տեսնել։|مبسوط إنّي شفتك.
Everyday|Ես Լիբանան կ՚ապրիմ։|أنا ساكن بلبنان.
Food & drink|Ջուր|ميّ
Food & drink|Հաց|خبز
Food & drink|Սուրճ|قهوة
Food & drink|Թէյ|شاي
Food & drink|Կաթ|حليب
Food & drink|Խնձոր|تفّاح
Food & drink|Սուրճ կ՚ուզեմ։|بدّي قهوة.
Food & drink|Գաւաթ մը ջուր, խնդրեմ։|كبّاية ميّ، لو سمحت.
Colors|Կարմիր|أحمر
Colors|Նարնջագոյն|برتقالي
Colors|Դեղին|أصفر
Colors|Կանաչ|أخضر
Colors|Կապոյտ|أزرق
Colors|Մանուշակագոյն|بنفسجي
Colors|Վարդագոյն|زهري
Colors|Ճերմակ|أبيض
Colors|Սեւ|أسود
Time & calendar|Այսօր|اليوم
Time & calendar|Վաղը|بكرا
Time & calendar|Երէկ|مبارح
Days|Երկուշաբթի|التنين
Days|Երեքշաբթի|التلاتا
Days|Չորեքշաբթի|الأربعا
Days|Հինգշաբթի|الخميس
Days|Ուրբաթ|الجمعة
Days|Շաբաթ|السبت
Days|Կիրակի|الأحد
Months|Յունուար|كانون التاني
Months|Փետրուար|شباط
Months|Մարտ|آذار
Months|Ապրիլ|نيسان
Months|Մայիս|أيّار
Months|Յունիս|حزيران
Months|Յուլիս|تمّوز
Months|Օգոստոս|آب
Months|Սեպտեմբեր|أيلول
Months|Հոկտեմբեր|تشرين الأول
Months|Նոյեմբեր|تشرين التاني
Months|Դեկտեմբեր|كانون الأول
Seasons|Գարուն|الربيع
Seasons|Ամառ|الصيف
Seasons|Աշուն|الخريف
Seasons|Ձմեռ|الشتي
Numbers|Մէկ|واحد
Numbers|Երկու|تنين
Numbers|Երեք|تلاتة
Numbers|Չորս|أربعة
Numbers|Հինգ|خمسة
Numbers|Վեց|ستّة
Numbers|Եօթը|سبعة
Numbers|Ութ|تمانية
Numbers|Ինը|تسعة
Numbers|Տասը|عشرة
Family|Մայր|إمّ
Family|Հայր|بيّ
Family|Քոյր|إخت
Family|Եղբայր|خيّ
Family|Մեծ մայր|ستّ
Family|Մեծ հայր|جدّ
Animals|Շուն|كلب
Animals|Կատու|بسّ
Animals|Ձի|حصان
Animals|Կով|بقرة
Animals|Ձուկ|سمكة
Animals|Թռչուն|عصفور"
            .Trim().Split('\n').Select(line => line.Trim().Split('|')).ToArray();

        public static string[][] LessonEntries(string category)
        {
            switch (category)
            {
                case "Colors":
                case "Days":
                case "Months":
                case "Seasons":
                    return Entries.Where(entry => entry[0] == category).ToArray();
                default:
                    return Array.Empty<string[]>();
            }
        }
        public static string Normalize(string text)
        {
            string result = Regex.Replace(text.Normalize(NormalizationForm.FormD), @"[\p{Mn}\p{P}\u0640]", "")
                .ToLowerInvariant();
            return Regex.Replace(result, @"\s+", " ").Trim();
        }

        public static string Lookup(string text, bool fromArabic)
        {
            int source = fromArabic ? 2 : 1;
            string query = Normalize(text);
            var entry = Entries.FirstOrDefault(item => Normalize(item[source]) == query);
            return entry == null ? null : entry[3 - source];
        }

        public static async Task<string> TranslateOnline(string text, bool fromArabic, CancellationToken cancellation)
        {
            if (Encoding.UTF8.GetByteCount(text) > 500)
                throw new InvalidOperationException("Online translation accepts up to 500 UTF-8 bytes. Try a shorter passage.");
            string pair = fromArabic ? "ar|hy" : "hy|ar";
            string url = "https://api.mymemory.translated.net/get?q=" + Uri.EscapeDataString(text)
                + "&langpair=" + Uri.EscapeDataString(pair);
            using (var response = await Client.GetAsync(url, cancellation))
            {
                response.EnsureSuccessStatusCode();
                var json = JObject.Parse(await response.Content.ReadAsStringAsync());
                string result = WebUtility.HtmlDecode((string)json["responseData"]?["translatedText"] ?? "").Trim();
                string targetScript = fromArabic ? @"[\u0531-\u0586]" : @"[\u0621-\u064A]";
                if ((int?)json["responseStatus"] != 200 || !Regex.IsMatch(result, targetScript))
                    throw new InvalidOperationException("The online service did not return a usable translation for this language pair.");
                return result;
            }
        }
    }
}

