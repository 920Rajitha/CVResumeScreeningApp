using CVResumeScreeningApp.Models;
using CVResumeScreeningApp.Services;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace CVResumeScreeningApp
{
    public partial class MainWindow : Window
    {
        CVParserService parser = new CVParserService();
        SkillMatchingService matcher = new SkillMatchingService();

        ObservableCollection<CVModel> CVList =
            new ObservableCollection<CVModel>();

        ObservableCollection<SkillModel> Skills =
            new ObservableCollection<SkillModel>();

        public MainWindow()
        {
            InitializeComponent();

            CVGrid.ItemsSource = CVList;

            LoadSkills();

            SkillsList.ItemsSource = Skills;
        }

        private void LoadSkills()
        {
            Skills.Add(new SkillModel { SkillName = ".NET" });
            Skills.Add(new SkillModel { SkillName = "C#" });
            Skills.Add(new SkillModel { SkillName = "ASP.NET" });
            Skills.Add(new SkillModel { SkillName = "HTML" });
            Skills.Add(new SkillModel { SkillName = "CSS" });
            Skills.Add(new SkillModel { SkillName = "JavaScript" });
            Skills.Add(new SkillModel { SkillName = "SQL" });
            Skills.Add(new SkillModel { SkillName = "Git" });
        }

        private async void UploadCV_Click(object sender, RoutedEventArgs e)
        {
            var selectedSkills = Skills
                .Where(s => s.IsSelected)
                .Select(s => s.SkillName)
                .ToList();

            if (selectedSkills.Count == 0)
            {
                MessageBox.Show("Select at least one skill.");
                return;
            }

            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Multiselect = true;
            dialog.Filter = "CV Files (*.pdf;*.docx)|*.pdf;*.docx";

            if (dialog.ShowDialog() == true)
            {
                LoadingBar.Visibility = Visibility.Visible;

                await Task.Run(() =>
                {
                    foreach (var file in dialog.FileNames)
                    {
                        string text = parser.ExtractText(file);

                        int score = matcher.CalculateScore(
                            text,
                            selectedSkills,
                            out List<string> matched,
                            out List<string> missing);

                        Dispatcher.Invoke(() =>
                        {
                            CVList.Add(new CVModel
                            {
                                FileName = Path.GetFileName(file),
                                FilePath = file,
                                CVText = text,
                                Score = score,
                                MatchedSkills = matched,
                                MissingSkills = missing
                            });
                        });
                    }
                });

                LoadingBar.Visibility = Visibility.Collapsed;
            }
        }

        private void CVGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (CVGrid.SelectedItem is CVResumeScreeningApp.Models.CVModel selectedCV)
            {
                CandidateProfileWindow profile = new CandidateProfileWindow(selectedCV);
                profile.ShowDialog();
            }
        }
    }
}