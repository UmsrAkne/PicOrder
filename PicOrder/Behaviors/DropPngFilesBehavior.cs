using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;
using PicOrder.ViewModels;

namespace PicOrder.Behaviors
{
    public class DropPngFilesBehavior : Behavior<ListBox>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            if (AssociatedObject == null)
            {
                return;
            }

            AssociatedObject.AllowDrop = true;
            AssociatedObject.PreviewDragOver += OnPreviewDragOver;
            AssociatedObject.PreviewDrop += OnPreviewDrop;
        }

        protected override void OnDetaching()
        {
            if (AssociatedObject != null)
            {
                AssociatedObject.PreviewDragOver -= OnPreviewDragOver;
                AssociatedObject.PreviewDrop -= OnPreviewDrop;
            }

            base.OnDetaching();
        }

        private static bool TryGetPngFiles(DragEventArgs e, out List<string> pngFiles)
        {
            pngFiles = new List<string>();
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                return false;
            }

            if (e.Data.GetData(DataFormats.FileDrop) is not string[] files)
            {
                return false;
            }

            foreach (var f in files)
            {
                try
                {
                    var path = Path.GetFullPath(f);
                    var ext = Path.GetExtension(path);
                    if (File.Exists(path) && ext != null && ext.Equals(".png", StringComparison.OrdinalIgnoreCase))
                    {
                        pngFiles.Add(path);
                    }
                }
                catch
                {
                    // ignore invalid paths
                }
            }

            return pngFiles.Count > 0;
        }

        private void OnPreviewDragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;
            e.Effects = TryGetPngFiles(e, out _) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void OnPreviewDrop(object sender, DragEventArgs e)
        {
            e.Handled = true;
            if (!TryGetPngFiles(e, out var pngFiles))
            {
                e.Effects = DragDropEffects.None;
                return;
            }

            e.Effects = DragDropEffects.Copy;

            if (AssociatedObject?.DataContext is MainWindowViewModel vm)
            {
                // Replace collection with the dropped files order
                vm.SetPngFilePaths(pngFiles);
            }
        }
    }
}