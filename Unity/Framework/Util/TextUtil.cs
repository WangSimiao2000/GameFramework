using System;
using System.Text;

public static class TextUtil
{
    private static StringBuilder sb = new StringBuilder();

    public static string[] SplitStr(string str, char separator = ';')
    {
        if (string.IsNullOrEmpty(str)) return Array.Empty<string>();
        return str.Split(separator);
    }

    public static int[] SplitStrToIntArr(string str, char separator = ';')
    {
        string[] strs = SplitStr(str, separator);
        return Array.ConvertAll(strs, int.Parse);
    }

    public static string GetNumStr(int value, int len) => value.ToString($"D{len}");

    public static string GetDecimalStr(float value, int decimals) => value.ToString($"F{decimals}");

    public static string SecondToHMS(int totalSeconds, bool trimZero = false, bool padTwo = false,
                                      string hSuffix = "h", string mSuffix = "m", string sSuffix = "s")
    {
        if (totalSeconds < 0) totalSeconds = 0;
        int h = totalSeconds / 3600;
        int m = (totalSeconds % 3600) / 60;
        int s = totalSeconds % 60;

        sb.Clear();
        if (h != 0 || !trimZero)
        {
            sb.Append(padTwo ? GetNumStr(h, 2) : h.ToString());
            sb.Append(hSuffix);
        }
        if (m != 0 || !trimZero || h != 0)
        {
            sb.Append(padTwo ? GetNumStr(m, 2) : m.ToString());
            sb.Append(mSuffix);
        }
        if (s != 0 || !trimZero || h != 0 || m != 0)
        {
            sb.Append(padTwo ? GetNumStr(s, 2) : s.ToString());
            sb.Append(sSuffix);
        }
        if (sb.Length == 0) { sb.Append("0"); sb.Append(sSuffix); }
        return sb.ToString();
    }

    public static string SecondToColonFormat(int totalSeconds)
    {
        return SecondToHMS(totalSeconds, true, true, ":", ":", "");
    }

    public static string BigNumberToString(long num)
    {
        if (num >= 100000000) return $"{num / 100000000}亿{num % 100000000 / 10000000}千万";
        if (num >= 10000) return $"{num / 10000}万{num % 10000 / 1000}千";
        return num.ToString();
    }
}
