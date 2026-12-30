using System;
using System.Linq;

namespace EchoLogyxErp.Accounting.Shared.Helper
{
    public static class UiDisplayText
    {
        public const string Empty = "-";

        public const string CodeNameSeparator = " to ";

        public const string TitleSeparator = " - ";

        public const string InlinePartSeparator = " | ";

        public static string FormatCodeAndName(string code, string name)
        {
            code = code ?? string.Empty;
            name = name ?? string.Empty;

            if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(name))
            {
                return Empty;
            }

            if (string.IsNullOrWhiteSpace(code))
            {
                return name;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return code;
            }

            return code + CodeNameSeparator + name;
        }

        public static string FormatTitle(string prefix, string suffix)
        {
            if (string.IsNullOrWhiteSpace(prefix))
            {
                return suffix ?? string.Empty;
            }

            if (string.IsNullOrWhiteSpace(suffix))
            {
                return prefix;
            }

            return prefix + TitleSeparator + suffix;
        }

        public static string OrEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? Empty : value;
        }

        public static string JoinInlineParts(params string[] parts)
        {
            if (parts == null || parts.Length == 0)
            {
                return Empty;
            }

            var nonEmpty = parts.Where(p => !string.IsNullOrWhiteSpace(p)).ToArray();
            return nonEmpty.Length == 0 ? Empty : string.Join(InlinePartSeparator, nonEmpty);
        }
    }
}