using StudentskiServis.ViewModels;
using StudentskiSistem.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using System.Linq;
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

        private bool IndeksVecPostoji(string indeks, Student studentKojiSeMenja = null)
        {
            return Studenti.Any(s =>
                s != studentKojiSeMenja &&
                string.Equals(
                    s.Indeks?.Trim(),
                    indeks?.Trim(),
                    StringComparison.OrdinalIgnoreCase
                ));
        }

        private void DodajStudenta()
        {
            if (IndeksVecPostoji(NoviStudent.Indeks))
            {
                MessageBox.Show(
                    $"Student sa indeksom {NoviStudent.Indeks} već postoji.",
                    "Duplikat indeksa",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            Studenti.Add(NoviStudent);
            NoviStudent = new Student();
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
