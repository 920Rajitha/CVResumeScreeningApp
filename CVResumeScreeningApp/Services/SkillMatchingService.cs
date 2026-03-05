using System.Collections.Generic;

namespace CVResumeScreeningApp.Services
{
    public class SkillMatchingService
    {
        public int CalculateScore(
            string text,
            List<string> skills,
            out List<string> matched,
            out List<string> missing)
        {
            matched = new List<string>();
            missing = new List<string>();

            text = text.ToLower();

            foreach (var skill in skills)
            {
                if (text.Contains(skill.ToLower()))
                {
                    matched.Add(skill);
                }
                else
                {
                    missing.Add(skill);
                }
            }

            int total = skills.Count;
            int matchedCount = matched.Count;

            if (total == 0)
                return 0;

            double percentage = (double)matchedCount / total * 100;

            return (int)percentage;
        }
    }
}