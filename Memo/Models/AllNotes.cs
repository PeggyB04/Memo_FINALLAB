using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Memo.Models
{
    public class AllNotes
    {
        public ObservableCollection<Notes> Notes { get; set; } = new ObservableCollection<Notes>();

        public ICommand NewCommand { get; }
        public AllNotes()
        { LoadNotes();
            NewCommand = new Command(async () =>
            await Shell.Current.GoToAsync("NotePage")); }

        public void LoadNotes()
        {
            Notes.Clear();

            string appDataPath = FileSystem.AppDataDirectory;

            IEnumerable<Notes> notes = Directory

                .EnumerateFiles(appDataPath, "*.notes.txt")

                .Select(filename => new Models.Notes()
                {
                    Filename = filename,
                    Text = File.ReadAllText(filename),
                    Date = File.GetLastWriteTime(filename)
                })

                .OrderBy(note => note.Date);

            foreach (Notes note in notes)
                Notes.Add(note);
        }
    }
}
