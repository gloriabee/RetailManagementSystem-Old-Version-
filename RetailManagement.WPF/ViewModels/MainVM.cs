using RetailManagement.WPF.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RetailManagement.WPF.ViewModels;

public class MainVM:BaseVM {
    private BaseVM _selectedViewModel=new HomeVM();
    public BaseVM SelectedViewModel
    {
        get => _selectedViewModel;
        set
        {
            _selectedViewModel = value;
            onPropertyChanged(nameof(SelectedViewModel));
        }
    }
    
    public ICommand UpdateViewCommand { get; set; }
    public MainVM()
    {
        UpdateViewCommand = new UpdateViewCommand(this);
    }
}
