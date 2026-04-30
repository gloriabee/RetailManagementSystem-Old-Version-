using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RetailManagementSystem.ViewModels
{
    public class PaginationVM
    {
        // Commands for pagination
        public ICommand FirstPageCommand { get; }
        public ICommand LastPageCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand PrevPageCommand { get; }
        public ICommand ChangePageSizeCommand { get; }

        //public PaginationVM() { 
        //   // Initialize pagination commands

        // FirstPageCommand= new RelayCommand(_ => GoToFirstPage(), _=> CurrentPage>1);
        // LastPageCommand= new RelayCommand(_ => GoToLastPage(), _=> CurrentPage<TotalPages);
        // NextPageCommand= new RelayCommand(_ => GoToNextPage(), _=> CurrentPage<TotalPages);
        // PrevPageCommand= new RelayCommand(_ => GoToPrevPage(), _=> CurrentPage>1);
        // ChangePageSizeCommand= new RelayCommand(param =>
        // {
        //     if(int.TryParse(param? .ToString(), out int newSize))
        //     {
        //         PageSize = newSize;
        //         CurrentPage = 1; // Reset to first page
        //         LoadData();
        //     }
        // }
        // );
        //}

        // Pagination functions
        private void GoToFirstPage()
        {
            throw new NotImplementedException();
        }


        

    }
}
