using StudentskiServis.ViewModels;
using StudentskiSistem.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace StudentskiViewSistem.ViewModels
{
    public class StudentskiViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public ObservableCollection<Student> Studenti { get; set; } = new ObservableCollection<Student>();

        private Student noviStudent = new();
        public Student NoviStudent
        {
            get { return noviStudent; }
            set
            {
                noviStudent = value;
                OnPropertyChanged(nameof(NoviStudent));
            }
        }
        private Student selektovaniStudent;

        public Student SelektovaniStudent
        {
            get { return selektovaniStudent; }
            set
            {
                selektovaniStudent = value;
                OnPropertyChanged(nameof(SelektovaniStudent));
            }
        }

        private void DodajStudenta()
        {
            Studenti.Add(noviStudent);
            NoviStudent = new Student();
        }

        private void ObrisiStudenta()
        {
            if (selektovaniStudent != null)
            {
                Studenti.Remove(selektovaniStudent);
            }
        }

        public ICommand DodajStudentaCommand { get; }
        public ICommand ObrisiStudentaCommand { get; }


        public StudentskiViewModel()
        {
            DodajStudentaCommand = new RelayComand(DodajStudenta);
            ObrisiStudentaCommand = new RelayComand(ObrisiStudenta, () => SelektovaniStudent != null);
        }
    }
}
