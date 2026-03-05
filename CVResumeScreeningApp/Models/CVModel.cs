using System.Collections.Generic;

namespace CVResumeScreeningApp.Models
{
    public class CVModel
    {
        public string FileName { get; set; }

        public string FilePath { get; set; }

        public string CVText { get; set; }

        public int Score { get; set; }

        public List<string> MatchedSkills { get; set; } = new List<string>();

        public List<string> MissingSkills { get; set; } = new List<string>();

        public string MatchedSkillsText => string.Join(", ", MatchedSkills);

        public string MissingSkillsText => string.Join(", ", MissingSkills);
    }
}