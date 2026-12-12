/* Sixten Peterson (AQ9300) 2026-12-11 */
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
        #region Fields
        DuplicateFinder _duplicateFinder = new();
        private string _path = string.Empty;
        #endregion

        #region Properties
        public ObservableCollection<FileData> OriginalFiles { get; set; } = new();
        public ObservableCollection<FileData> DuplicateFiles { get; set; } = new();
        #endregion

        #region Constructor
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
        #endregion

        #region UI Helpers
        /// <summary>
        /// Determines which file extensions are selected in the GUI.
        /// </summary>
        /// <returns>A list of file endings representing each file extension</returns>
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

        /// <summary>
        /// Creates and returns a new FileSearchParams record containing data about which attibutes to look for duplicates with.
        /// </summary>
        /// <returns>A FileSreachParams record consisting of which attributes to look for duplicates with.</returns>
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

        /// <summary>
        /// Reducing code duplicate by making a resuable method for clearing and adding data to ObservableCollections
        /// </summary>
        /// <param name="data">The data to add to the collection as a list</param>
        /// <param name="uiCollection">The collection to add the data to</param>
        private void SyncUICollection(List<FileData> data, ObservableCollection<FileData> uiCollection)
        {
            uiCollection.Clear();
            foreach (FileData file in data)
            {
                uiCollection.Add(file);
            }
        }

        /// <summary>
        /// Validates that all the necessary ui slections have been made to handle the find button click by validating the the provided list and record as well as if a path has been selected.
        /// </summary>
        /// <param name="extensions">The list of selected extensions, should not be empty to pass validation</param>
        /// <param name="searchParams">The serach params record, should have at least one attribute as true to pass validation</param>
        /// <returns>True when valid, false if invalid</returns>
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
        #endregion

        #region GUI event handlers
        /// <summary>
        /// Handles event click for Browse Folder button, opens a FileDialog and stores the selected path.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        /// <summary>
        /// Handles event click for Find button, validates GUI choices via helper and calls the FindDuplicateAsync method of the DuplicateFinder class. Additionally the UI is synced.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        /// <summary>
        /// Handles event click for Delete button, performs a simple validation to make sure there are duplicates before finally attempting to delete files after getting confirmation from user.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
        #endregion
    }
}