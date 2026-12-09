using StudentskiServis.ViewModels;
using StudentskiSistem.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using System.Windows;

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

        private string godinaUnos = string.Empty;

        public string GodinaUnos
        {
            get => godinaUnos;
            set
            {
                godinaUnos = value;
                OnPropertyChanged(nameof(GodinaUnos));
            }
        }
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
        private Student studentZaIzmenu;

        public Student SelektovaniStudent
        {
            get { return selektovaniStudent; }
            set
            {
                selektovaniStudent = value;
                OnPropertyChanged(nameof(SelektovaniStudent));
                CommandManager.InvalidateRequerySuggested();
            }
        }


        private void DodajStudenta()
        {
            if (string.IsNullOrWhiteSpace(NoviStudent.Ime))
            {
                MessageBox.Show("Ime ne sme biti prazno niti sadržati samo razmake.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NoviStudent.Prezime))
            {
                MessageBox.Show("Prezime ne sme biti prazno niti sadržati samo razmake.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NoviStudent.Indeks))
            {
                MessageBox.Show("Indeks ne sme biti prazan niti sadržati samo razmake.");
                return;
            }

            if (!int.TryParse(GodinaUnos, out int godina) || godina < 1 || godina > 4)
            {
                MessageBox.Show("Godina mora biti ceo broj od 1 do 4.");
                return;
            }

            NoviStudent.Godina = godina;

            Studenti.Add(NoviStudent);

            NoviStudent = new Student();
            GodinaUnos = string.Empty;
        }


        private void ObrisiStudenta()
        {
            if (selektovaniStudent != null)
            {
                if (selektovaniStudent == studentZaIzmenu)
                {
                    studentZaIzmenu = null;
                    NoviStudent = new Student();
                }
                Studenti.Remove(selektovaniStudent);
            }
        }

        private void IzmeniStudenta()
        {
            studentZaIzmenu = SelektovaniStudent;
            NoviStudent = SelektovaniStudent.Kopiraj();
            CommandManager.InvalidateRequerySuggested();
        }

        private void SacuvajIzmene()
        {
            int index = Studenti.IndexOf(studentZaIzmenu);
            if (index >= 0)
            {
                Studenti[index] = NoviStudent;
            }

            studentZaIzmenu = null;
            NoviStudent = new Student();
            CommandManager.InvalidateRequerySuggested();
        }

        public ICommand DodajStudentaCommand { get; }
        public ICommand ObrisiStudentaCommand { get; }
        public ICommand IzmeniStudentaCommand { get; }
        public ICommand SacuvajIzmeneCommand { get; }

        public StudentskiViewModel()
        {
            DodajStudentaCommand = new RelayComand(DodajStudenta);
            ObrisiStudentaCommand = new RelayComand(ObrisiStudenta, () => SelektovaniStudent != null);
            IzmeniStudentaCommand = new RelayComand(IzmeniStudenta, () => SelektovaniStudent != null);
            SacuvajIzmeneCommand = new RelayComand(SacuvajIzmene, () => studentZaIzmenu != null);   
        }
    }
}
