using RetailManagement.WPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RetailManagement.WPF.Commands;

public class UpdateViewCommand : ICommand
{
    private MainVM viewModel;

    public UpdateViewCommand(MainVM viewModel)
    {
        this.viewModel = viewModel;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public void Execute(object? parameter)
    {
        if (parameter.ToString() == "Home")
        {
            viewModel.SelectedViewModel = new HomeVM();
        }
        else if (parameter.ToString() == "Customers")
        {
            viewModel.SelectedViewModel = new CustomersVM();
        }

    }
}
