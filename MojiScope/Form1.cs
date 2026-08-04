using System.Globalization;
using System.Text;

namespace MojiScope
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // フォント一覧を取得してコンボボックスに設定
            var fontFamilies = FontFamily.Families
                .Select(f => f.Name)
                .OrderBy(f => f)
                .ToList();
            cmbFont.Items.AddRange(fontFamilies.ToArray<object>());

            // デフォルト選択（IPAmj明朝がインストールされていればそれを優先）
            string defaultFont = fontFamilies.Contains("IPAmj明朝") ? "IPAmj明朝" : "Yu Gothic UI";
            int idx = cmbFont.Items.IndexOf(defaultFont);
            cmbFont.SelectedIndex = idx >= 0 ? idx : 0;

            // フォントサイズ一覧
            int[] sizes = [8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32, 36, 48, 72];
            cmbSize.Items.AddRange(sizes.Select(s => (object)(object)s.ToString()).ToArray());
            cmbSize.SelectedItem = "14";

            txtInput.Focus();
        }

        private void TxtInput_TextChanged(object sender, EventArgs e)
        {
            AnalyzeText(txtInput.Text);
        }

        private void CmbFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFont();
        }

        private void CmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFont();
        }

        private void ApplyFont()
        {
            if (cmbFont.SelectedItem is string fontName && cmbSize.SelectedItem is string sizeStr
                && float.TryParse(sizeStr, out float fontSize))
            {
                try
                {
                    txtInput.Font = new Font(fontName, fontSize);
                }
                catch
                {
                    // フォントが作成できない場合は無視
                }
            }
        }

        private void AnalyzeText(string text)
        {
            lvResult.BeginUpdate();
            lvResult.Items.Clear();

            if (string.IsNullOrEmpty(text))
            {
                lvResult.EndUpdate();
                return;
            }

            int displayIndex = 1;
            int i = 0;
            while (i < text.Length)
            {
                // サロゲートペアの判定
                int codePoint;
                int charLen;
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                    charLen = 2;
                }
                else
                {
                    codePoint = text[i];
                    charLen = 1;
                }

                // IVS（異体字シーケンス）の判定: 基底文字の直後に異体字セレクタ (U+E0100〜U+E01EF / U+FE00〜U+FE0F) が続く場合
                string ivsNote = "";
                int ivsExtraLen = 0;
                if (i + charLen < text.Length)
                {
                    int nextCp;
                    int nextLen;
                    if (char.IsHighSurrogate(text[i + charLen]) && i + charLen + 1 < text.Length && char.IsLowSurrogate(text[i + charLen + 1]))
                    {
                        nextCp = char.ConvertToUtf32(text[i + charLen], text[i + charLen + 1]);
                        nextLen = 2;
                    }
                    else
                    {
                        nextCp = text[i + charLen];
                        nextLen = 1;
                    }

                    if ((nextCp >= 0xE0100 && nextCp <= 0xE01EF) || (nextCp >= 0xFE00 && nextCp <= 0xFE0F))
                    {
                        ivsExtraLen = nextLen;
                        ivsNote = $"IVS: U+{nextCp:X5}";
                    }
                }

                string charStr = char.ConvertFromUtf32(codePoint);
                string codePointStr = codePoint <= 0xFFFF ? $"U+{codePoint:X4}" : $"U+{codePoint:X5}";
                string blockName = GetBlockName(codePoint);
                string categoryName = GetCategoryName(codePoint);
                string utf8Hex = BytesToHex(Encoding.UTF8.GetBytes(charStr));
                string utf16Hex = BytesToHex(Encoding.Unicode.GetBytes(charStr));

                // 制御文字・改行などの表示
                string displayChar;
                if (codePoint == 0x0D) displayChar = "[CR]";
                else if (codePoint == 0x0A) displayChar = "[LF]";
                else if (codePoint == 0x09) displayChar = "[TAB]";
                else if (codePoint < 0x20 || (codePoint >= 0x7F && codePoint <= 0x9F)) displayChar = $"[{codePoint:X2}]";
                else displayChar = charStr;

                var item = new ListViewItem(displayIndex.ToString());
                item.SubItems.Add(displayChar);
                item.SubItems.Add(codePointStr);
                item.SubItems.Add(blockName);
                item.SubItems.Add(categoryName);
                item.SubItems.Add(utf8Hex);
                item.SubItems.Add(utf16Hex);
                item.SubItems.Add(ivsNote);

                lvResult.Items.Add(item);
                displayIndex++;
                i += charLen + ivsExtraLen;
            }

            lvResult.EndUpdate();
        }

        private static string BytesToHex(byte[] bytes)
        {
            return string.Join(" ", bytes.Select(b => $"{b:X2}"));
        }

        private static string GetCategoryName(int codePoint)
        {
            try
            {
                string s = char.ConvertFromUtf32(codePoint);
                var cat = CharUnicodeInfo.GetUnicodeCategory(s, 0);
                return cat switch
                {
                    UnicodeCategory.UppercaseLetter        => "Lu 大文字",
                    UnicodeCategory.LowercaseLetter        => "Ll 小文字",
                    UnicodeCategory.TitlecaseLetter        => "Lt 頭文字",
                    UnicodeCategory.ModifierLetter         => "Lm 修飾文字",
                    UnicodeCategory.OtherLetter            => "Lo その他の文字",
                    UnicodeCategory.NonSpacingMark         => "Mn 非空白結合文字",
                    UnicodeCategory.SpacingCombiningMark   => "Mc 空白結合文字",
                    UnicodeCategory.EnclosingMark          => "Me 囲い結合文字",
                    UnicodeCategory.DecimalDigitNumber     => "Nd 十進数字",
                    UnicodeCategory.LetterNumber           => "Nl 文字数字",
                    UnicodeCategory.OtherNumber            => "No その他の数字",
                    UnicodeCategory.SpaceSeparator         => "Zs 空白区切り",
                    UnicodeCategory.LineSeparator          => "Zl 行区切り",
                    UnicodeCategory.ParagraphSeparator     => "Zp 段落区切り",
                    UnicodeCategory.Control                => "Cc 制御文字",
                    UnicodeCategory.Format                 => "Cf 書式文字",
                    UnicodeCategory.Surrogate              => "Cs サロゲート",
                    UnicodeCategory.PrivateUse             => "Co 私用領域",
                    UnicodeCategory.ConnectorPunctuation   => "Pc 接続句読点",
                    UnicodeCategory.DashPunctuation        => "Pd ダッシュ句読点",
                    UnicodeCategory.OpenPunctuation        => "Ps 開き句読点",
                    UnicodeCategory.ClosePunctuation       => "Pe 閉壳句読点",
                    UnicodeCategory.InitialQuotePunctuation => "Pi 始引用符",
                    UnicodeCategory.FinalQuotePunctuation  => "Pf 終引用符",
                    UnicodeCategory.OtherPunctuation       => "Po その他の句読点",
                    UnicodeCategory.MathSymbol             => "Sm 数学記号",
                    UnicodeCategory.CurrencySymbol         => "Sc 通貨記号",
                    UnicodeCategory.ModifierSymbol         => "Sk 修飾記号",
                    UnicodeCategory.OtherSymbol            => "So その他の記号",
                    UnicodeCategory.OtherNotAssigned       => "Cn 未割り当て",
                    _ => cat.ToString()
                };
            }
            catch
            {
                return "";
            }
        }

        private static string GetBlockName(int cp)
        {
            if (cp <= 0x007F) return "Basic Latin";
            if (cp <= 0x00FF) return "Latin-1 Supplement";
            if (cp <= 0x024F) return "Latin Extended";
            if (cp <= 0x02FF) return "IPA/Spacing Modifiers";
            if (cp <= 0x036F) return "Combining Diacritics";
            if (cp <= 0x03FF) return "Greek/Coptic";
            if (cp <= 0x04FF) return "Cyrillic";
            if (cp <= 0x05FF) return "Armenian/Hebrew";
            if (cp <= 0x06FF) return "Arabic";
            if (cp <= 0x09FF) return "インド系文字";
            if (cp <= 0x0FFF) return "東南アジア系文字";
            if (cp <= 0x109F) return "Georgian/Hangul";
            if (cp <= 0x1FFF) return "その他文字";
            if (cp <= 0x2BFF) return "記号・句読点";
            if (cp <= 0x2FFF) return "CJK部首・康熙部首";
            if (cp <= 0x303F) return "CJK記号・句読点";
            if (cp <= 0x309F) return "平仮名";
            if (cp <= 0x30FF) return "片仮名";
            if (cp <= 0x31FF) return "ボポモフォ・ハングル";
            if (cp <= 0x33FF) return "囲み文字・組文字";
            if (cp <= 0x4DBF) return "CJK統合漢字拡張A";
            if (cp <= 0x4DFF) return "易経記号";
            if (cp <= 0x9FFF) return "CJK統合漢字";
            if (cp <= 0xA4CF) return "Yi文字";
            if (cp <= 0xABFF) return "ハングル・その他";
            if (cp <= 0xD7FF) return "ハングル音節";
            if (cp <= 0xDFFF) return "サロゲート領域";
            if (cp <= 0xF8FF) return "私用領域(BMP)";
            if (cp <= 0xFAFF) return "CJK互換漢字";
            if (cp <= 0xFE0F) return "異体字セレクタ(VS1-16)";
            if (cp <= 0xFEFF) return "アラビア表示形/BOM";
            if (cp <= 0xFFEF) return "半角・全角形";
            if (cp <= 0xFFFF) return "特殊用途";
            if (cp <= 0x1F9FF) return "絵文字・記号(SMP)";
            if (cp <= 0x2A6DF) return "CJK統合漢字拡張B";
            if (cp <= 0x2FA1F) return "CJK互換漢字補完";
            if (cp >= 0xE0100 && cp <= 0xE01EF) return "異体字セレクタ(IVS)";
            if (cp >= 0xF0000 && cp <= 0xFFFFF) return "私用領域(Plane15)";
            if (cp >= 0x100000) return "私用領域(Plane16)";
            return "その他";
        }
    }
}

