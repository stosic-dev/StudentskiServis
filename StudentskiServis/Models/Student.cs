using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace StudentskiSistem.Models
{
    public class Student : INotifyPropertyChanged
    {
        private string ime;
        private string prezime;
        private int godina;
        private string indeks;

        public string Ime
        {
            get { return ime; }
            set
            {
                ime = value;
                OnPropertyChanged(nameof(Ime));
            }
        }
        public string Prezime
        {
            get { return prezime; }
            set
            {
                prezime = value;
                OnPropertyChanged(nameof(Prezime));
            }
        }
        public int Godina
        {
            get { return godina; }
            set
            {
                godina = value;
                OnPropertyChanged(nameof(Godina));
            }
        }
        public string Indeks
        {
            get { return indeks; }
            set
            {
                indeks = value;
                OnPropertyChanged(nameof(Indeks));
            }
        }
        public Student Kopiraj()
        {
            return new Student
            {
                Ime = this.Ime,
                Prezime = this.Prezime,
                Godina = this.Godina,
                Indeks = this.Indeks
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
