using StudentskiServis.ViewModels;
using StudentskiSistem.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Data;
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

        // Pogled (View) nad kolekcijom Studenti koji omogućava filtriranje bez menjanja originalne liste
        public ICollectionView StudentiView { get; }

        // Opcije za ComboBox za filter po godini
        public List<string> OpcijeGodina { get; } = new List<string>
        {
            "Sve godine", "1", "2", "3", "4"
        };

        private string izabranaGodina = "Sve godine";
        public string IzabranaGodina
        {
            get { return izabranaGodina; }
            set
            {
                if (izabranaGodina != value)
                {
                    izabranaGodina = value;
                    OnPropertyChanged(nameof(IzabranaGodina));
                    // Osvežava filter; TekstPretrage ostaje netaknut čak i kad se izabere "Sve godine"
                    StudentiView.Refresh();
                }
            }
        }

        // Svojstvo za pretragu (radi zajedno sa filterom po godini)
        private string tekstPretrage = string.Empty;
        public string TekstPretrage
        {
            get { return tekstPretrage; }
            set
            {
                if (tekstPretrage != value)
                {
                    tekstPretrage = value;
                    OnPropertyChanged(nameof(TekstPretrage));
                    StudentiView.Refresh();
                }
            }
        }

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
            StudentiView.Refresh();
            CommandManager.InvalidateRequerySuggested();
        }

        // Glavna metoda koja kombinuje PRETRAGU i FILTER PO GODINI (oba uslova moraju biti ispunjena)
        private bool FiltrirajStudente(object obj)
        {
            if (obj is not Student student)
                return false;

            // 1. Uslov za godinu: "Sve godine" pušta sve, inače mora da se poklopi godina
            bool poklapanjeGodine = string.IsNullOrEmpty(IzabranaGodina)
                                    || IzabranaGodina == "Sve godine"
                                    || student.Godina.ToString() == IzabranaGodina;

            // 2. Uslov za pretragu: prazno pušta sve, inače traži tekst u Ime, Prezime ili Indeks
            bool poklapanjeTeksta = string.IsNullOrWhiteSpace(TekstPretrage)
                                    || (!string.IsNullOrEmpty(student.Ime) && student.Ime.Contains(TekstPretrage, StringComparison.OrdinalIgnoreCase))
                                    || (!string.IsNullOrEmpty(student.Prezime) && student.Prezime.Contains(TekstPretrage, StringComparison.OrdinalIgnoreCase))
                                    || (!string.IsNullOrEmpty(student.Indeks) && student.Indeks.Contains(TekstPretrage, StringComparison.OrdinalIgnoreCase));

            return poklapanjeGodine && poklapanjeTeksta;
        }

        public ICommand DodajStudentaCommand { get; }
        public ICommand ObrisiStudentaCommand { get; }
        public ICommand IzmeniStudentaCommand { get; }
        public ICommand SacuvajIzmeneCommand { get; }

        public StudentskiViewModel()
        {
            StudentiView = CollectionViewSource.GetDefaultView(Studenti);
            StudentiView.Filter = FiltrirajStudente;

            DodajStudentaCommand = new RelayComand(DodajStudenta);
            ObrisiStudentaCommand = new RelayComand(ObrisiStudenta, () => SelektovaniStudent != null);
            IzmeniStudentaCommand = new RelayComand(IzmeniStudenta, () => SelektovaniStudent != null);
            SacuvajIzmeneCommand = new RelayComand(SacuvajIzmene, () => studentZaIzmenu != null);
        }
    }
}