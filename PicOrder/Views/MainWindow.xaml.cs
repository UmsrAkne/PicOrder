using System.Windows.Controls;
using System.Windows.Input;

namespace PicOrder.Views;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ImageList_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is not ListBox listBox)
        {
            return;
        }

        if (Keyboard.Modifiers != ModifierKeys.Control)
        {
            return;
        }

        if (e.Key != Key.Left && e.Key != Key.Right)
        {
            return;
        }

        // VM のコマンドは既に別で動いてる前提
        // ScrollIntoView だけを保証する
        if (listBox.SelectedItem != null)
        {
            listBox.Dispatcher.BeginInvoke(() =>
            {
                listBox.ScrollIntoView(listBox.SelectedItem);
            });
        }
    }
}