namespace MCPForUnity.Editor.Security
{
    /// <summary>Shared constants for the secure key store.</summary>
    internal static class SecureKeyStoreConstants
    {
        /// <summary>Service / target namespace used in the OS secure store.</summary>
        internal const string ServiceName = "MCPForUnity.AssetGen";

        /// <summary>Known asset-generation provider ids (lowercase).</summary>
        internal static readonly string[] ProviderIds =
        {
            "tripo", "meshy", "sketchfab", "fal", "openrouter"
        };

        /// <summary>Builds a ProcessStartInfo.Arguments string, quoting each argument so it round-trips as a single argv entry.</summary>
        internal static string JoinArguments(params string[] args)
        {
            var sb = new System.Text.StringBuilder();
            foreach (string arg in args)
            {
                if (sb.Length > 0) sb.Append(' ');
                if (arg.Length > 0 && arg.IndexOfAny(new[] { ' ', '\t', '\n', '\v', '"' }) < 0)
                {
                    sb.Append(arg);
                    continue;
                }

                sb.Append('"');
                int backslashes = 0;
                foreach (char c in arg)
                {
                    if (c == '\\')
                    {
                        backslashes++;
                    }
                    else if (c == '"')
                    {
                        sb.Append('\\', backslashes * 2 + 1).Append('"');
                        backslashes = 0;
                    }
                    else
                    {
                        sb.Append('\\', backslashes).Append(c);
                        backslashes = 0;
                    }
                }
                sb.Append('\\', backslashes * 2).Append('"');
            }
            return sb.ToString();
        }
    }
}
