using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;
using Pol_Laminat.Models;

namespace Pol_Laminat.Windows
{
    public partial class Partner : Window
    {
        private Models.Partner? CurrentPartner; //Редактируемый/создаваемый партнёр
        private readonly SolidColorBrush SelectionBrush = new(Color.FromRgb(103, 186, 128)); //Кисточка цвета выделения данного стиля
        private readonly SolidColorBrush BlackBrush = new(Color.FromRgb(0, 0, 0));


        //Окно для редактирования/создания партнёра, при передаче null создание, при передаче id редактирование
        public Partner(int? partner)
        {
            InitializeComponent();
            PolLaminatContext context = new();
            CurrentPartner = context.Partners.Find(partner);
            TypeBox.ItemsSource = context.Partners.Select(p => p.PaType).Distinct().ToList();
            context.Dispose();
            if (CurrentPartner != null)
            {
                NameBox.Text = CurrentPartner.PaName;
                TypeBox.SelectedValue = CurrentPartner.PaType;
                RatingBox.Text = CurrentPartner.PaRating.ToString();
                AddressBox.Text = CurrentPartner.PaLegalAddress;
                DirectorBox.Text = CurrentPartner.PaDirector;
                PhoneBox.Text = CurrentPartner.PaPhoneNumber.ToString();
                EmailBox.Text = CurrentPartner.PaEmail;
            }
        }

        private void ButtonCloseClick(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(this, "Вы уверены что хотите выйти без сохранения?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Yes, MessageBoxOptions.None) == MessageBoxResult.Yes)
                Close();
        }


        //Все поля с кистями организуют подсветку полей с неверно введённым текстом
        private void ButtonSaveClick(object sender, RoutedEventArgs e)
        {
            NameBox.BorderBrush = BlackBrush;
            TypeBox.BorderBrush = BlackBrush;
            RatingBox.BorderBrush = BlackBrush;
            AddressBox.BorderBrush = BlackBrush;
            DirectorBox.BorderBrush = BlackBrush;
            PhoneBox.BorderBrush = BlackBrush;
            EmailBox.BorderBrush = BlackBrush;
            PolLaminatContext context = new();
            bool somethingIsMissing = false;
            if (NameBox.Text == string.Empty)
            {
                somethingIsMissing = true;
                NameBox.BorderBrush = SelectionBrush;
            }
            if (TypeBox.SelectedItem == null)
            {
                somethingIsMissing = true;
                TypeBox.BorderBrush = SelectionBrush;
            }
            if (RatingBox.Text == string.Empty)
            {
                somethingIsMissing = true;
                RatingBox.BorderBrush = SelectionBrush;
            }
            if (AddressBox.Text == string.Empty)
            {
                somethingIsMissing = true;
                AddressBox.BorderBrush = SelectionBrush;
            }
            if (DirectorBox.Text == string.Empty)
            {
                somethingIsMissing = true;
                DirectorBox.BorderBrush = SelectionBrush;
            }
            if (PhoneBox.Text == string.Empty)
            {
                somethingIsMissing = true;
                PhoneBox.BorderBrush = SelectionBrush;
            }
            if (EmailBox.Text == string.Empty)
            {
                somethingIsMissing = true;
                EmailBox.BorderBrush = SelectionBrush;
            }
            if (somethingIsMissing)
            {
                MessageBox.Show(this, "Часть полей пустые!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.Yes, MessageBoxOptions.None);
                context.Dispose();
                return;
            }
            try
            {
                if (Convert.ToDouble(PhoneBox.Text) % 1 != 0 || Convert.ToInt64(PhoneBox.Text) / 10000000000 != 7)
                {
                    MessageBox.Show(this, "Номер телефона должен иметь 11 цифр и начинаться с 7 (без +)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.Yes, MessageBoxOptions.None);
                    PhoneBox.BorderBrush = SelectionBrush;
                    context.Dispose();
                    return;
                }
            }
            catch
            {
                MessageBox.Show(this, "Номер телефона должен иметь 11 цифр и начинаться с 7 (без +)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.Yes, MessageBoxOptions.None);
                PhoneBox.BorderBrush = SelectionBrush;
                context.Dispose();
                return;
            }
            try
            {
                if (Convert.ToDouble(RatingBox.Text) % 1 != 0 || Convert.ToInt64(RatingBox.Text) < 0)
                {
                    MessageBox.Show(this, "Рейтинг партнёра должен быть целым неотрицательным числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.Yes, MessageBoxOptions.None);
                    RatingBox.BorderBrush = SelectionBrush;
                    context.Dispose();
                    return;
                }
            }
            catch
            {
                MessageBox.Show(this, "Рейтинг партнёра должен быть целым неотрицательным числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.Yes, MessageBoxOptions.None);
                RatingBox.BorderBrush = SelectionBrush;
                context.Dispose();
                return;
            }
            if (CurrentPartner == null)
            {
                CurrentPartner = new();
                somethingIsMissing = true;
            }
            CurrentPartner.PaName = NameBox.Text;
            CurrentPartner.PaType = TypeBox.SelectedValue.ToString();
            CurrentPartner.PaRating = Convert.ToInt32(RatingBox.Text);
            CurrentPartner.PaLegalAddress = AddressBox.Text;
            CurrentPartner.PaDirector = DirectorBox.Text;
            CurrentPartner.PaPhoneNumber = Convert.ToInt64(PhoneBox.Text);
            CurrentPartner.PaEmail = EmailBox.Text;
            if (somethingIsMissing)
            {
                context.Partners.Add(CurrentPartner);
            }
            context.SaveChanges();
            context.Dispose();
            Close();
        }
    }
}
