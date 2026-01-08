using PicOrder.Utils;
using Prism.Mvvm;

namespace PicOrder.ViewModels;

public class MainWindowViewModel : BindableBase
{
    private readonly AppVersionInfo appVersionInfo = new ();

    public string Title => appVersionInfo.Title;
}