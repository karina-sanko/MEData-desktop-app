namespace MEDataApp.Models
{
    public class BaseNoteClass : BaseChangedClass
    {
        public event EventHandler? DateChanged;

        private string comments = String.Empty;
        private DateTime noteDate;
        public int Id { get; set; }

        public string Comments
        {
            get => comments;
            set
            {
                if (comments != value)
                {
                    comments = value;
                    OnPropertyChanged();
                }
            }
        }
        public DateTime NoteDate
        {
            get => noteDate;
            set
            {
                if (noteDate != value)
                {
                    noteDate = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(StringNoteDate));
                    OnPropertyChanged(nameof(OnlyNoteTime));
                    OnPropertyChanged(nameof(OnlyNoteDate));
                    DateChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public DateOnly OnlyNoteDate => DateOnly.FromDateTime(NoteDate);
        public TimeOnly OnlyNoteTime => TimeOnly.FromDateTime(NoteDate);
        public string StringNoteDate => NoteDate.ToString("dd.MM.yyyy");
    }
}
