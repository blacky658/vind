using CommunityToolkit.Mvvm.ComponentModel;
using ModulEkz.Models;

namespace ModulEkz.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly GusenkovContext _context;

        [ObservableProperty] ViewModelBase? pageSwitcher;

        public static MainWindowViewModel Instance { get; set; }

        [ObservableProperty] User? loginUser;

        public MainWindowViewModel(): this(new  GusenkovContext()) { }

        public MainWindowViewModel(GusenkovContext context)
        {
            _context = context;
            Instance = this;
            pageSwitcher = new LoginViewModel();
        }
    }
}
