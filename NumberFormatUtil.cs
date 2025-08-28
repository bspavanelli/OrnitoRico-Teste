using UnityEngine;

public static class NumberFormatUtil {
    public static string FormatNumber(double number) {
        string[] suffixes = { "", "K", "M", "B", "T", "Q", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

        int suffixIndex = 0;

        while (number >= 1000 && suffixIndex < suffixes.Length - 1) {
            number /= 1000;
            suffixIndex++;
        }

        if (suffixIndex == 0) return number.ToString("F0");

        if (number < 100) {
            return $"{number.ToString("F3")} {suffixes[suffixIndex]}";
        } else {
            return $"{number.ToString("F2")} {suffixes[suffixIndex]}";
        }
    }

    public static string FormatTime(double seconds) {
        if (seconds < 60) {
            return $"{Mathf.Round((float)seconds)} sec";
        } else if (seconds < 3600) // até 59 minutos
    {
            double minutes = seconds / 60;
            return $"{Mathf.Round((float)minutes)} min";
        } else // 1 hora ou mais
          {
            double hours = seconds / 3600;
            return $"{Mathf.Round((float)hours)}+ h";
        }
    }
}
