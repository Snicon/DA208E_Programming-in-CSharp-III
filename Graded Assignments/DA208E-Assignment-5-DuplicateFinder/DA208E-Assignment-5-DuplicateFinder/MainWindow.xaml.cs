using DA208E_Assignment_5_DuplicateFinder.Files;
using System.Collections.ObjectModel;
using System.Windows;
using WindowsAPICodePack.Dialogs;
namespace DA208E_Assignment_5_DuplicateFinder
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DuplicateFinder _duplicateFinder = new();
        private string _path = string.Empty;

        public ObservableCollection<FileData> OriginalFiles { get; set; } = new();
        public ObservableCollection<FileData> DuplicateFiles { get; set; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void btnBrowseFolder_Click(object sender, RoutedEventArgs e)
        {
            using CommonOpenFileDialog dialog = new()
            {
                IsFolderPicker = true,
            };

            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                _path = dialog.FileName;
                lblSelectedFolder.Content = _path;
            }
        }

        private async void btnFind_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_path))
            {
                MessageBox.Show("Please select a folder first.", "Whoops!");
                return;
            }

            List<String> selectedExtensions = new();
            if (cbFileTypePictures.IsChecked == true)
            {
                selectedExtensions.Add(".jpg");
                selectedExtensions.Add(".png");
            }
            if (cbFileTypePdf.IsChecked == true) selectedExtensions.Add(".pdf");
            if (cbFileTypeTxt.IsChecked == true) selectedExtensions.Add(".txt");
            if (cbFileTypeAll.IsChecked == true) selectedExtensions.Add("*.*");

            bool dateModified = cbAttributeDateModified.IsChecked == true;
            bool checkName = cbAttributeName.IsChecked == true;
            bool checkSize = cbAtributeSize.IsChecked == true;
            bool checkCreated = cbAttributeDateCreated.IsChecked == true;
            bool checkHash = cbAttributeHash.IsChecked == true;

            btnFind.IsEnabled = false; // Disabling button while performing file finding

            try
            {
                (List<FileData> originals, List<FileData> duplicates)  = await _duplicateFinder.FindDuplicateAsync(_path, selectedExtensions, dateModified, checkName, checkSize, checkCreated, checkHash);

                // TODO: Turn the code below into reusable method
                DuplicateFiles.Clear();
                foreach (FileData file in duplicates)
                {
                    DuplicateFiles.Add(file);
                }

                OriginalFiles.Clear();
                foreach(FileData file in originals)
                {
                    OriginalFiles.Add(file);
                }
            }
            finally
            {
                btnFind.IsEnabled = true; // Re-enable the find button since file finding is complete (successful or failed)
            }
        }

        private async void btnDeleteDuplicates_Click(object sender, RoutedEventArgs e)
        {
            if (DuplicateFiles.Count == 0)
                MessageBox.Show("No duplicates have been found yet, please make sure the program has found any duplicate files before you press this button.", "Whoops!");

            MessageBoxResult deletionConfirmationResult = MessageBox.Show($"Are you absolutley sure you want to delete {DuplicateFiles.Count} duplicate files? This action cannot be reversed later.", "Confirm deletion", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (deletionConfirmationResult != MessageBoxResult.Yes)
                return;

            int deletedCount = await FileManager.DeleteFilesAsync(DuplicateFiles.ToList());

            if (deletedCount < 0)
            {
                MessageBox.Show("Failed to delete duplicate files, something went wrong. Please try again.", "Deletion failed");
                return;
            }

            DuplicateFiles.Clear();
            OriginalFiles.Clear();

            MessageBox.Show($"Succesfully deleted {deletedCount} files.", "File deletion completed");
        }
    }
}