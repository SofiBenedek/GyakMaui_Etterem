using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using GyakMaui.Repo;
using GyakMaui.Model;
using CommunityToolkit.Mvvm.Input;

namespace GyakMaui.ViewModel
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private readonly sales _repo = new sales();
        [ObservableProperty]
        private object _currentview = new object();
        public MainWindowViewModel()
        {
            SaledFoodCount = _repo.SaledFoodCount();
            AllIncome = _repo.AllIncome();
            PaidCount = _repo.PaidCount();
        }
        [ObservableProperty]
        private int _saledFoodCount;
        [ObservableProperty]
        private int _allIncome;
        [ObservableProperty]
        private int _paidCount;

    }
}
