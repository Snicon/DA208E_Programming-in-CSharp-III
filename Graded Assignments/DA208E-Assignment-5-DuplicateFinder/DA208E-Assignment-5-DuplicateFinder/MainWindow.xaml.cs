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

        private List<string> DetermineExtensions()
        {
            List<string> selectedExtensions = new();
            if (cbFileTypePictures.IsChecked == true)
            {
                selectedExtensions.Add(".jpg");
                selectedExtensions.Add(".png");
            }
            if (cbFileTypePdf.IsChecked == true) selectedExtensions.Add(".pdf");
            if (cbFileTypeTxt.IsChecked == true) selectedExtensions.Add(".txt");
            if (cbFileTypeAll.IsChecked == true) selectedExtensions.Add("*.*");

            return selectedExtensions;
        }

        private FileSearchParams DetermineSearchParams()
        {
            return new(
                cbAttributeDateModified.IsChecked == true,
                cbAttributeName.IsChecked == true,
                cbAtributeSize.IsChecked == true,
                cbAttributeDateCreated.IsChecked == true,
                cbAttributeHash.IsChecked == true
            );
        }

        private void SyncUICollection(List<FileData> data, ObservableCollection<FileData> uiCollection)
        {
            uiCollection.Clear();
            foreach (FileData file in data)
            {
                uiCollection.Add(file);
            }
        }

        private bool ValidateUISelection(List<string> extensions, FileSearchParams searchParams)
        {
            if (string.IsNullOrWhiteSpace(_path))
            {
                MessageBox.Show("Please select a folder first.", "Whoops!");
                return false;
            }

            if (!searchParams.HasAnyAttributeSelected)
            {
                MessageBox.Show("Please select at least one attribute");
                return false;
            }

            if (extensions.Count == 0)
            {
                MessageBox.Show("Please select at least one file type");
                return false;
            }

            return true;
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
            List<string> selectedExtensions = DetermineExtensions();
            FileSearchParams searchParams = DetermineSearchParams();

            if (!ValidateUISelection(selectedExtensions, searchParams))
                return;

            btnFind.IsEnabled = false; // Disabling button while performing file finding

            try
            {
                List<FileData> fileData = await FileManager.GetFilesAsync(_path);
                (List<FileData> originals, List<FileData> duplicates)  = await _duplicateFinder.FindDuplicateAsync(fileData, selectedExtensions, searchParams);

                SyncUICollection(originals, OriginalFiles);
                SyncUICollection(duplicates, DuplicateFiles);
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