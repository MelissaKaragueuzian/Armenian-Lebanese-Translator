using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace ArmenianLebaneseTranslator
{
    internal sealed class TranslationEntry
    {
        public string Source { get; set; }
        public string Target { get; set; }
        public bool FromArabic { get; set; }
        public bool Online { get; set; }
        public DateTime When { get; set; }
    }

    internal sealed class Profile
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Salt { get; set; }
        public string PasswordHash { get; set; }
        public List<LegacyPassword> AlternatePasswords { get; set; } = new List<LegacyPassword>();
        public bool FromArabic { get; set; }
        public bool OfflineOnly { get; set; } = true;
        public int Points { get; set; }
        public int Correct { get; set; }
        public int Attempts { get; set; }
        public int CompletedLessons { get; set; }
        public List<TranslationEntry> History { get; set; } = new List<TranslationEntry>();
        public List<TranslationEntry> Favorites { get; set; } = new List<TranslationEntry>();
    }

    internal sealed class LegacyPassword
    {
        public string Salt { get; set; }
        public string Hash { get; set; }
    }

    internal sealed class ProfileStore
    {
        private const int PasswordIterations = 600000;
        private readonly string file;
        private readonly string legacyFile;
        private readonly List<Profile> profiles;

        public ProfileStore(string folder, string legacyFile = null)
        {
            file = Path.Combine(folder, "Profiles.json");
            this.legacyFile = legacyFile;
            if (File.Exists(file))
            {
                profiles = JsonConvert.DeserializeObject<List<Profile>>(File.ReadAllText(file))
                    ?? throw new InvalidDataException("The profiles file is empty.");
                return;
            }

            profiles = new List<Profile>();
        }

        public Profile Find(string email)
        {
            return profiles.FirstOrDefault(profile => string.Equals(profile.Email, email.Trim(),
                StringComparison.OrdinalIgnoreCase));
        }

        public bool Verify(Profile profile, string password)
        {
            if (profile == null) return false;
            return Matches(password, profile.Salt, profile.PasswordHash) ||
                profile.AlternatePasswords.Any(item => Matches(password, item.Salt, item.Hash));
        }

        private static bool Matches(string password, string salt, string hash)
        {
            byte[] expected = Convert.FromBase64String(hash);
            byte[] actual = Hash(password, Convert.FromBase64String(salt));
            if (expected.Length != actual.Length) return false;
            int difference = 0;
            for (int i = 0; i < actual.Length; i++) difference |= expected[i] ^ actual[i];
            return difference == 0;
        }

        public Profile SignIn(string email, string password)
        {
            var existing = Find(email);
            return Verify(existing, password) ? existing : null;
        }

        public Profile Register(string name, string email, string password)
        {
            if (Find(email) != null)
                throw new InvalidOperationException("That email already has a profile. Sign in to use it.");
            return Add(name, email, password);
        }

        public bool HasLegacyFile => legacyFile != null && File.Exists(legacyFile);

        public void MigrateLegacy()
        {
            if (!HasLegacyFile) return;
            var rows = File.ReadLines(legacyFile)
                .Where(line => !string.IsNullOrWhiteSpace(line) &&
                    !line.Trim().Equals("FirstName,LastName,Email,Password", StringComparison.OrdinalIgnoreCase))
                .Select(line => line.Split(new[] { ',' }, 4)).ToArray();
            if (rows.Any(fields => fields.Length != 4 || !fields[2].Contains("@") || fields[3].Length == 0))
                throw new InvalidDataException("The legacy accounts file contains an unsupported row.");

            string snapshot = JsonConvert.SerializeObject(profiles);
            try
            {
                foreach (var group in rows.GroupBy(fields => fields[2].Trim(), StringComparer.OrdinalIgnoreCase))
                {
                    var credentials = group.GroupBy(fields => fields[3], StringComparer.Ordinal)
                        .Select(duplicates => duplicates.First());
                    var existing = Find(group.Key);
                    foreach (string[] fields in credentials)
                    {
                        if (existing == null)
                        {
                            existing = Create(fields[0] + " " + fields[1], group.Key, fields[3]);
                            profiles.Add(existing);
                        }
                        else if (!Verify(existing, fields[3]))
                        {
                            var extra = Create(existing.Name, group.Key, fields[3]);
                            existing.AlternatePasswords.Add(new LegacyPassword { Salt = extra.Salt, Hash = extra.PasswordHash });
                        }
                    }
                }
                Save();
            }
            catch
            {
                profiles.Clear();
                profiles.AddRange(JsonConvert.DeserializeObject<List<Profile>>(snapshot));
                throw;
            }
            // The replacement is already on disk and retains every distinct credential.
            File.Delete(legacyFile);
        }

        private Profile Add(string name, string email, string password)
        {
            Profile profile = Create(name, email, password);
            profiles.Add(profile);
            try { Save(); }
            catch { profiles.Remove(profile); throw; }
            return profile;
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            string pending = file + ".tmp";
            try
            {
                File.WriteAllText(pending, JsonConvert.SerializeObject(profiles, Formatting.Indented));
                if (File.Exists(file)) File.Replace(pending, file, null);
                else File.Move(pending, file);
            }
            finally
            {
                if (File.Exists(pending)) File.Delete(pending);
            }
        }

        public void SaveWithFeedback(Label status)
        {
            try { Save(); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                status.Text = "Could not save to the Data folder. Changes are available in this session.";
            }
        }

        private static Profile Create(string name, string email, string password)
        {
            var salt = new byte[16];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            return new Profile
            {
                Name = name.Trim(),
                Email = email.Trim(),
                Salt = Convert.ToBase64String(salt),
                PasswordHash = Convert.ToBase64String(Hash(password, salt))
            };
        }

        private static byte[] Hash(string password, byte[] salt)
        {
            using (var derivation = new Rfc2898DeriveBytes(password, salt, PasswordIterations, HashAlgorithmName.SHA256))
                return derivation.GetBytes(32);
        }
    }
}

