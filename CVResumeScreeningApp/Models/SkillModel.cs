using System.ComponentModel;

namespace CVResumeScreeningApp.Models
{
    public class SkillModel : INotifyPropertyChanged
    {
        private bool isSelected;

        public string SkillName { get; set; }

        public bool IsSelected
        {
            get { return isSelected; }
            set
            {
                isSelected = value;
                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}