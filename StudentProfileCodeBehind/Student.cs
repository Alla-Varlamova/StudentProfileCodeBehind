using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace StudentProfileCodeBehind
{
    public class Student : INotifyPropertyChanged
    {
        private string _firstName;
        private string _lastName;
        private DateTime? _dateOfBirth;
        private string _gender;
        private string _email;
        private string _phone;
        private string _course;
        private string _specialization;
        private double _grade;
        private string _photoPath;

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged(nameof(FirstName));
                OnPropertyChanged(nameof(FullName));
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged(nameof(LastName));
                OnPropertyChanged(nameof(FullName));
            }
        }
        public string FullName => $"{FirstName} {LastName}".Trim();

        public int Age
        {
            get
            {
                if (_dateOfBirth.HasValue)
                {
                    // Расчёт возраста: текущая дата минус дата рождения, делённая на среднее количество дней в году (365.25)
                    return (int)((DateTime.Now - _dateOfBirth.Value).TotalDays / 365.25);
                }
                return 0;  // Если дата не указана, возраст = 0
            }
        }

        public DateTime? DateOfBirth
        {
            get { return _dateOfBirth; }
            set
            {
                _dateOfBirth = value;
                OnPropertyChanged(nameof(DateOfBirth));
                OnPropertyChanged(nameof(Age));
            }
        }

        public string Gender
        {
            get { return _gender; }
            set
            {
                _gender = value;
                OnPropertyChanged(nameof(Gender));
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        public string Phone
        {
            get { return _phone; }
            set
            {
                _phone = value;
                OnPropertyChanged(nameof(Phone));
            }
        }

        public string Course
        {
            get { return _course; }
            set
            {
                _course = value;
                OnPropertyChanged(nameof(Course));
            }
        }

        public string Specialization
        {
            get { return _specialization; }
            set
            {
                _specialization = value;
                OnPropertyChanged(nameof(Specialization));
            }
        }

        public double Grade
        {
            get { return _grade; }
            set
            {
                _grade = value;
                OnPropertyChanged(nameof(Grade));
            }
        }

        public string PhotoPath
        {
            get { return _photoPath; }
            set
            {
                _photoPath = value;
                OnPropertyChanged(nameof(PhotoPath));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Clear()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            DateOfBirth = null;
            Gender = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Course = string.Empty;
            Specialization = string.Empty;
            Grade = 0.0;
            PhotoPath = string.Empty;
        }

        public override string ToString()
        {
            return $"Студент: {FullName}\n" +
                   $"Возраст: {Age}\n" +
                   $"Пол: {Gender}\n" +
                   $"Email: {Email}\n" +
                   $"Телефон: {Phone}\n" +
                   $"Курс: {Course}\n" +
                   $"Специализация: {Specialization}\n" +
                   $"Успеваемость: {Grade:F1}%";
        }
    }
}