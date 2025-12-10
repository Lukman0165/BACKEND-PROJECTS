using System.Security.Cryptography;
using System.Text;
using StringAnalyzerApi.Models;

namespace StringAnalyzerApi.Services
{
    public class StringAnalysisService
    {
        public StringRecord Analyze(string value)
        {
            string hash = ComputeSha256(value);

            return new StringRecord
            {
                Id = hash,
                Value = value,
                CreatedAt = DateTime.UtcNow,
                Properties = new StringProperties
                {
                    Length = value.Length,
                    IsPalindrome = IsPalindrome(value),
                    UniqueCharacters = value.Distinct().Count(),
                    WordCount = value.Split(" ", StringSplitOptions.RemoveEmptyEntries).Length,
                    Sha256Hash = hash,
                    CharacterFrequencyMap = BuildFrequency(value)
                }
            };
        }

        private bool IsPalindrome(string s)
        {
            string clean = s.ToLower();
            return clean.SequenceEqual(clean.Reverse());
        }

        private Dictionary<char, int> BuildFrequency(string s)
        {
            Dictionary<char, int> freq = new();
            foreach (char c in s)
            {
                if (!freq.ContainsKey(c)) freq[c] = 0;
                freq[c]++;
            }
            return freq;
        }

        private string ComputeSha256(string text)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }
    }
}