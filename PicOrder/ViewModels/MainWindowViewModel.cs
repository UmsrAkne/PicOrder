using System.Collections.Generic;
using System.Collections.ObjectModel;
using PicOrder.Utils;
using Prism.Commands;
using Prism.Mvvm;

namespace PicOrder.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly AppVersionInfo appVersionInfo = new ();
        private int selectedIndex = -1;

        public string Title => appVersionInfo.Title;

        public ObservableCollection<string> PngFilePaths { get; } = new ();

        public int SelectedIndex
        {
            get => selectedIndex;
            set => SetProperty(ref selectedIndex, value);
        }

        public DelegateCommand<string> MoveItemCommand => new (MoveItem);

        public DelegateCommand RenameFilesCommand => new DelegateCommand(() =>
        {
            var newList = PngRenameUtils.RenamePngFilesInListOrder(PngFilePaths);
            SetPngFilePaths(newList);
        });

        public void SetPngFilePaths(IEnumerable<string> paths)
        {
            PngFilePaths.Clear();
            if (paths == null)
            {
                return;
            }

            foreach (var p in paths)
            {
                if (!string.IsNullOrWhiteSpace(p))
                {
                    PngFilePaths.Add(p);
                }
            }
        }

        private void MoveItem(string direction)
        {
            if (PngFilePaths.Count <= 1 || SelectedIndex < 0 || SelectedIndex >= PngFilePaths.Count)
            {
                return;
            }

            int newIndex;
            switch (direction)
            {
                case "Left":
                    newIndex = SelectedIndex - 1;
                    break;
                case "Right":
                    newIndex = SelectedIndex + 1;
                    break;
                default:
                    return;
            }

            if (newIndex < 0 || newIndex >= PngFilePaths.Count)
            {
                return;
            }

            if (newIndex == SelectedIndex)
            {
                return;
            }

            PngFilePaths.Move(SelectedIndex, newIndex);
            SelectedIndex = newIndex;
        }
    }
}