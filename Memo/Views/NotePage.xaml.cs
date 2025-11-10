namespace Memo.Views;

[QueryProperty(nameof(ItemId), nameof(ItemId))]
public partial class NotePage : ContentPage
{
    string _FileName = Path.Combine(FileSystem.AppDataDirectory, "notes.txt");
    public string ItemId
    {
        set { LoadNote(value); }
    }
    public NotePage()
    {  
       InitializeComponent();

        string appDataPath = FileSystem.AppDataDirectory;
        string randomFileName = $"{Path.GetRandomFileName()}.notes.txt";

        LoadNote(Path.Combine(appDataPath, randomFileName));
    }

private void LoadNote(string fileName)
    {
        Models.Notes noteModel = new Models.Notes();
        noteModel.Filename = fileName;

        if (File.Exists(fileName))
        {
            noteModel.Date = File.GetCreationTime(fileName);
            noteModel.Text = File.ReadAllText(fileName);
        }

        BindingContext = noteModel;
    }


private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (BindingContext is Models.Notes note)
            File.WriteAllText(note.Filename, TextEditor.Text);

        await Shell.Current.GoToAsync("..");
    }
private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        if (BindingContext is Models.Notes note)
        {
            note.Delete();
        }

        await Shell.Current.GoToAsync("..");
    }
}