using ArmenianLebaneseTranslator.Forms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ArmenianLebaneseTranslator.Resources
{
    public class History
    {
        public string Source_Language;
        public string Target_Language;
        public string Source_Text;
        public string Target_Text;

        public History(string source_language, string target_language, string source_text, string target_text)
        {
            this.Source_Language = source_language;
            this.Target_Language = target_language;
            this.Source_Text = source_text;
            this.Target_Text = target_text;
        }

        public static void CreateHistory(string source_language, string target_language, string source_text, string target_text)
        {
            Translator_Form.history.Add(new History(source_language, target_language, source_text, target_text));
        }

        public string GetHistory()
        {
            return $"{this.Source_Language} -> {this.Target_Language} : {this.Source_Text} -> {this.Target_Text}";
        }
    }
}


