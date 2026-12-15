using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.PalindromeChecker
{
    /// <summary>
    /// Query options for the Palindrome Checker API
    /// </summary>
    public class PalindromeCheckerQueryOptions
    {
        /// <summary>
        /// The text to check for palindrome. Maximum 20000 characters
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// Ignore case when checking (default: true)
        /// </summary>
        [JsonProperty("ignorecase")]
        public bool? Ignorecase { get; set; }

        /// <summary>
        /// Ignore spaces when checking (default: true)
        /// </summary>
        [JsonProperty("ignorespaces")]
        public bool? Ignorespaces { get; set; }

        /// <summary>
        /// Ignore punctuation when checking (default: true)
        /// </summary>
        [JsonProperty("ignorepunctuation")]
        public bool? Ignorepunctuation { get; set; }

        /// <summary>
        /// Ignore accents and other diacritics, so é matches e (default: same as ignorecase)
        /// </summary>
        [JsonProperty("ignoreaccents")]
        public bool? Ignoreaccents { get; set; }
    }
}
