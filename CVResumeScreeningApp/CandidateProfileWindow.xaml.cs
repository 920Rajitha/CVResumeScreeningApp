using CVResumeScreeningApp.Models;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;

namespace CVResumeScreeningApp
{
    public partial class CandidateProfileWindow : Window
    {
        private CVModel cv;

        public CandidateProfileWindow(CVModel candidate)
        {
            InitializeComponent();

            cv = candidate;

            NameText.Text = candidate.FileName;

            SkillsText.Text = candidate.MatchedSkillsText;

            ScoreText.Text = candidate.Score + "%";

            ExperienceText.Text = DetectExperience(candidate.CVText);

            EducationText.Text = DetectEducation(candidate.CVText);
        }

        private string DetectExperience(string text)
        {
            text = text.ToLower();

            var match = Regex.Match(text, @"(\d+)\+?\s*(year|years)");

            if (match.Success)
                return match.Groups[1].Value + " Years";

            return "Not Detected";
        }

        private string DetectEducation(string text)
        {
            text = text.ToLower();

            if (text.Contains("bsc"))
                return "BSc";

            if (text.Contains("msc"))
                return "MSc";

            if (text.Contains("bachelor"))
                return "Bachelor Degree";

            if (text.Contains("computer science"))
                return "Computer Science Degree";

            if (text.Contains("software engineering"))
                return "Software Engineering";

            if (text.Contains("diploma"))
                return "Diploma";

            return "Not Detected";
        }

        // 🔵 FIXED METHOD
        private void OpenCV_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = cv.FilePath,
                UseShellExecute = true
            });
        }
    }
}