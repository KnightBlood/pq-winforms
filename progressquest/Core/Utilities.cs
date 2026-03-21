using System;
using System.Collections.Generic;
using System.Linq;

namespace progressquest.Core
{
    /// <summary>
    /// 工具函数库 - 移植自 Delphi Main.pas
    /// </summary>
    public static class Utilities
    {
        private static readonly Random random = new Random();

        #region 字符串处理

        /// <summary>
        /// Split 函数 - 分割字符串
        /// </summary>
        public static string Split(string s, int field, char separator = '|')
        {
            var parts = s.Split(separator);
            if (field >= 0 && field < parts.Length)
                return parts[field];
            return "";
        }

        /// <summary>
        /// 检查字符串是否以指定后缀结尾
        /// </summary>
        public static bool Ends(string s, string e)
        {
            return s.EndsWith(e);
        }

        /// <summary>
        /// 复数形式
        /// </summary>
        public static string Plural(string s)
        {
            if (Ends(s, "y"))
                return s.Substring(0, s.Length - 1) + "ies";
            else if (Ends(s, "us"))
                return s.Substring(0, s.Length - 2) + "i";
            else if (Ends(s, "ch") || Ends(s, "x") || Ends(s, "s"))
                return s + "es";
            else if (Ends(s, "f"))
                return s.Substring(0, s.Length - 1) + "ves";
            else if (Ends(s, "man") || Ends(s, "Man"))
                return s.Substring(0, s.Length - 2) + "en";
            else
                return s + "s";
        }

        /// <summary>
        /// 不定冠词 (a/an)
        /// </summary>
        public static string Indefinite(string s, int qty)
        {
            if (string.IsNullOrEmpty(s))
                return "";
                
            if (qty == 1)
            {
                if ("AEIOUÀEIOUaeiouàeiou".IndexOf(s[0]) >= 0)
                    return "an " + s;
                else
                    return "a " + s;
            }
            else
            {
                return qty + " " + Plural(s);
            }
        }

        /// <summary>
        /// 定冠词 (the)
        /// </summary>
        public static string Definite(string s, int qty)
        {
            if (qty > 1)
                s = Plural(s);
            return "the " + s;
        }

        #endregion

        #region 随机选择

        /// <summary>
        /// 从列表中随机选择一个
        /// </summary>
        public static T Pick<T>(IList<T> list)
        {
            if (list.Count == 0)
                return default(T)!;
            return list[random.Next(list.Count)];
        }

        /// <summary>
        /// 随机选择两个中的较小值
        /// </summary>
        public static int RandomLow(int below)
        {
            return Math.Min(random.Next(below), random.Next(below));
        }

        /// <summary>
        /// 概率判断
        /// </summary>
        public static bool Odds(int chance, int outof)
        {
            return random.Next(outof) < chance;
        }

        /// <summary>
        /// 随机符号 (+1/-1)
        /// </summary>
        public static int RandSign()
        {
            return random.Next(2) * 2 - 1;
        }

        #endregion

        #region 罗马数字转换

        /// <summary>
        /// 整数转罗马数字
        /// </summary>
        public static string IntToRoman(int n)
        {
            string result = "";
            while (Rome(n, 10000, ref result, "T")) ;
            Rome(n, 9000, ref result, "MT");
            Rome(n, 5000, ref result, "A");
            Rome(n, 4000, ref result, "MA");
            while (Rome(n, 1000, ref result, "M")) ;
            Rome(n, 900, ref result, "CM");
            Rome(n, 500, ref result, "D");
            Rome(n, 400, ref result, "CD");
            while (Rome(n, 100, ref result, "C")) ;
            Rome(n, 90, ref result, "XC");
            Rome(n, 50, ref result, "L");
            Rome(n, 40, ref result, "XL");
            while (Rome(n, 10, ref result, "X")) ;
            Rome(n, 9, ref result, "IX");
            Rome(n, 5, ref result, "V");
            Rome(n, 4, ref result, "IV");
            while (Rome(n, 1, ref result, "I")) ;
            return result;
        }

        /// <summary>
        /// 罗马数字转整数
        /// </summary>
        public static int RomanToInt(string n)
        {
            int result = 0;
            while (UnRome(ref n, 10000, ref result, "T")) ;
            UnRome(ref n, 9000, ref result, "MT");
            UnRome(ref n, 5000, ref result, "A");
            UnRome(ref n, 4000, ref result, "MA");
            while (UnRome(ref n, 1000, ref result, "M")) ;
            UnRome(ref n, 900, ref result, "CM");
            UnRome(ref n, 500, ref result, "D");
            UnRome(ref n, 400, ref result, "CD");
            while (UnRome(ref n, 100, ref result, "C")) ;
            UnRome(ref n, 90, ref result, "XC");
            UnRome(ref n, 50, ref result, "L");
            UnRome(ref n, 40, ref result, "XL");
            while (UnRome(ref n, 10, ref result, "X")) ;
            UnRome(ref n, 9, ref result, "IX");
            UnRome(ref n, 5, ref result, "V");
            UnRome(ref n, 4, ref result, "IV");
            while (UnRome(ref n, 1, ref result, "I")) ;
            return result;
        }

        private static bool Rome(int n, int dn, ref string s, string ds)
        {
            if (n >= dn)
            {
                n -= dn;
                s += ds;
                return true;
            }
            return false;
        }

        private static bool UnRome(ref string s, int dn, ref int n, string ds)
        {
            if (s.StartsWith(ds))
            {
                s = s.Substring(ds.Length);
                n += dn;
                return true;
            }
            return false;
        }

        #endregion

        #region 名字生成

        /// <summary>
        /// 生成随机名字
        /// </summary>
        public static string GenerateName()
        {
            string[] part1 = { "br", "cr", "dr", "fr", "gr", "j", "kr", "l", "m", "n", "pr", "", "", "r", "sh", "tr", "v", "wh", "x", "y", "z" };
            string[] part2 = { "a", "a", "e", "e", "i", "i", "o", "o", "u", "u", "ae", "ie", "oo", "ou" };
            string[] part3 = { "b", "ck", "d", "g", "k", "m", "n", "p", "t", "v", "x", "z" };

            string result = "";
            for (int i = 0; i < 6; i++)
            {
                switch (i % 3)
                {
                    case 0: result += Pick(part1); break;
                    case 1: result += Pick(part2); break;
                    case 2: result += Pick(part3); break;
                }
            }

            if (result.Length > 0)
                result = char.ToUpper(result[0]) + result.Substring(1);

            return result;
        }

        #endregion

        #region 其他工具

        /// <summary>
        /// 首字母大写
        /// </summary>
        public static string ProperCase(string s)
        {
            if (string.IsNullOrEmpty(s))
                return s;
            return char.ToUpper(s[0]) + s.Substring(1);
        }

        /// <summary>
        /// URL 编码
        /// </summary>
        public static string UrlEncode(string s)
        {
            return Uri.EscapeDataString(s);
        }

        /// <summary>
        /// LFSR 哈希 (用于多人游戏验证)
        /// </summary>
        public static int LFSR(string pt, int salt)
        {
            int result = salt;
            for (int k = 1; k <= pt.Length; k++)
            {
                result = pt[k - 1] ^ (result << 1) ^ (1 & ((result >> 31) ^ (result >> 5)));
            }
            for (int k = 1; k <= 10; k++)
            {
                result = (result << 1) ^ (1 & ((result >> 31) ^ (result >> 5)));
            }
            return result;
        }

        #endregion
    }
}
