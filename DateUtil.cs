using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.Windows;

public class DateUtil : MonoBehaviour
{
    public static string DateTimeToString(DateTime date) {
        string str = date.ToString("yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'");

        return str;
    }

    public static DateTime StringToDateTime(string str) {
        DateTime date = DateTime.ParseExact(
            str,
            "yyyy-MM-ddTHH:mm:ss.fffffffZ",
            CultureInfo.InvariantCulture,
            DateTimeStyles.AdjustToUniversal
        );

        return date;
    }
}
