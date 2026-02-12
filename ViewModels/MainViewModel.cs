using MauiApp12.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MauiApp12.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TodoItem> TodoItems { get; set; }

        private TodoItem selectedItem;
        public TodoItem SelectedItem
        {
            get => selectedItem;
            set
            {
                selectedItem = value;
                OnPropertyChanged();

                if (selectedItem != null)
                {
                    Title = selectedItem.Title;
                    Description = selectedItem.Description;
                    DueDate = selectedItem.DueDate;
                    IsDone = selectedItem.IsDone;
                }

                UpdateCommand.ChangeCanExecute();
                DeleteCommand.ChangeCanExecute();
            }
        }

        private string title;
        public string Title
        {
            get => title;
            set { title = value; OnPropertyChanged(); }
        }

        private string description;
        public string Description
        {
            get => description;
            set { description = value; OnPropertyChanged(); }
        }

        private DateTime dueDate = DateTime.Today;
        public DateTime DueDate
        {
            get => dueDate;
            set { dueDate = value; OnPropertyChanged(); }
        }

        private bool isDone;
        public bool IsDone
        {
            get => isDone;
            set { isDone = value; OnPropertyChanged(); }
        }

        public Command AddCommand { get; }
        public Command UpdateCommand { get; }
        public Command DeleteCommand { get; }

        public MainViewModel()
        {
            TodoItems = new ObservableCollection<TodoItem>();

            AddCommand = new Command(AddItem);
            UpdateCommand = new Command(UpdateItem, () => SelectedItem != null);
            DeleteCommand = new Command(DeleteItem, () => SelectedItem != null);
        }

        private void AddItem()
        {
            TodoItems.Add(new TodoItem
            {
                Title = Title,
                Description = Description,
                DueDate = DueDate,
                IsDone = IsDone
            });

            ClearForm();
        }

        private void UpdateItem()
        {
            if (SelectedItem == null) return;

            SelectedItem.Title = Title;
            SelectedItem.Description = Description;
            SelectedItem.DueDate = DueDate;
            SelectedItem.IsDone = IsDone;

            ClearForm();
        }

        private void DeleteItem()
        {
            if (SelectedItem == null) return;

            TodoItems.Remove(SelectedItem);
            ClearForm();
        }

        private void ClearForm()
        {
            Title = string.Empty;
            Description = string.Empty;
            DueDate = DateTime.Today;
            IsDone = false;
            SelectedItem = null;

            UpdateCommand.ChangeCanExecute();
            DeleteCommand.ChangeCanExecute();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
