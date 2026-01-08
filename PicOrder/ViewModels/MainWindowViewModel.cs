using System.Collections.Generic;
using System.Collections.ObjectModel;
using PicOrder.Utils;
using Prism.Mvvm;

namespace PicOrder.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly AppVersionInfo appVersionInfo = new ();

        public string Title => appVersionInfo.Title;

        public ObservableCollection<string> PngFilePaths { get; } = new ();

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
    }
}