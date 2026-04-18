using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using ModulEkz.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace ModulEkz.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        private readonly GusenkovContext _context;

        [ObservableProperty] User? currentUser;
        [ObservableProperty] User? selecteduser;
        [ObservableProperty] private string _searchText = string.Empty;
        [ObservableProperty] private string _selectedSortOption = "Имени";
        [ObservableProperty] private ObservableCollection<string> _sortOptions = new();

        [ObservableProperty] private ObservableCollection<User> users = new();

        [RelayCommand]
        private void Search() => Load();

        [RelayCommand]
        private void Sort() => Load();

        public void Load()
        {
            var query = _context.Users.Include(x => x.Role).AsQueryable();

            // Фильтрация по тексту поиска
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(u => u.FullName.Contains(SearchText) ||
                                        u.Email.Contains(SearchText) ||
                                        u.Phone.Contains(SearchText));
            }

            // Сортировка
            query = SelectedSortOption switch
            {
                "Имени" => query.OrderBy(u => u.Name),
                "Email" => query.OrderBy(u => u.Email),
                "Роли" => query.OrderBy(u => u.Role.Name),
                _ => query.OrderBy(u => u.Name)
            };

            var list = query.ToList();

            Users.Clear();
            foreach (var user in list)
            {
                Users.Add(user);
            }
        }

        [RelayCommand]
        public void ResetFilter()
        {
            SearchText = string.Empty;
            SelectedSortOption = "Имени";
            Load();
        }

        partial void OnSearchTextChanged(string value) => Search();
        partial void OnSelectedSortOptionChanged(string value) => Sort();

        public MainViewModel(GusenkovContext context, User currentUser)
        {
            _context = context;
            CurrentUser = currentUser;

            // Загрузка вариантов сортировки
            SortOptions = new ObservableCollection<string> { "Имени", "Email", "Роли" };

            Load();
        }
    }
}