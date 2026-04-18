using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ModulEkz.Models;
using ModulEkz.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ModulEkz.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        private readonly GusenkovContext _context;

        public LoginViewModel() : this(new GusenkovContext()) { }

        [ObservableProperty] string? login;
        [ObservableProperty] string? password;
        [ObservableProperty] string? message;

        public LoginViewModel(GusenkovContext context)
        {
            _context = context;
        }

        [RelayCommand]

        public void Enter()
        {
            try
            {
                var user = _context.Users.FirstOrDefault(x=>x.Email == login && x.Password == password);
                if (user != null)
                {
                    MainWindowViewModel.Instance!.LoginUser = user;
                    MainWindowViewModel.Instance!.PageSwitcher = new MainViewModel(_context, user);
                }
                else
                {
                    message = "Неверный логин или пароль";
                }
            }
            catch
            {
                message = "idi nahuy";
            }
        }
    }
}

