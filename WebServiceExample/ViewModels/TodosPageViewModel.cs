using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using WebServiceExample.Models;
using WebServiceExample.Services;

namespace WebServiceExample.ViewModels
{
    public  class TodosPageViewModel:BaseViewModel
    {
        public ObservableCollection<Todo> Todos { get; set; }

        public ICommand LoadTodosCommand { get; private set; }

        private Service dataService;
        public string todoIdInput = string.Empty;
        public string errorMessage = string.Empty;

        public TodosPageViewModel(Service service)
        {
            dataService = service;
            Todos = new ObservableCollection<Todo>();
            LoadTodosCommand=new Command(async()=>await LoadTodosAsync());
        }
        /// <summary>
        ///Loads the todos from the data service and refreshes the current todo collection.
        /// </summary>
        /// <remarks>Displays an error alert when the todos cannot be loaded.</remarks>
        /// <returns>A task that represents the asynchronous load operation.</returns>
        private async Task LoadTodosAsync()
        {
            //קבלת תשובה מהשירות 
            ServiceResponse<List<Todo>> response = await dataService.GetTodosAsync();
            //טיפול במקרה של שגיאה
            if (!response.IsSuccess)
            {
                await AppShell.Current.DisplayAlertAsync("Error", "Failed to load todos.", "OK");
                return;
            }

            //טיפול במקרה של הצלחה
            Todos.Clear();
            foreach(Todo t in response.Data)
            {
                Todos.Add(t);
            }


        }
    }
}
