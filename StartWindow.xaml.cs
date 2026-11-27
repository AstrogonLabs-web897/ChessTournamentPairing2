using System;
using System.Collections.Generic;
using System.Windows;

namespace ChessTournamentPairing2
{
    /// <summary>
    /// Логика взаимодействия для StartWindow.xaml
    /// </summary>
    public partial class StartWindow : Window
    {
        public StartWindow()
        {
            InitializeComponent();
        }
        // Кнопка "Начать турнир" -> Открывает FormOne
        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            // Создаем экземпляр вашей главной формы Windows Forms
            FormOne tournamentForm = new FormOne();

            // Скрываем стартовую заставку WPF
            this.Hide();

            // Подписываемся на событие закрытия главной формы:
            // Если пользователь нажмет "Назад" или закроет форму крестиком, решаем, что делать дальше
            tournamentForm.FormClosed += (s, args) =>
            {
                if (tournamentForm.IsReturningToMenu)
                {
                    // Если нажали кнопку "Назад", снова показываем заставку
                    this.Show();
                }
                else
                {
                    // Если закрыли окно крестиком, полностью завершаем работу приложения
                    System.Windows.Application.Current.Shutdown();
                }
            };

            tournamentForm.Show();
        }
        // Кнопка "Выход" -> Полностью закрывает программу
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }

        private void StartingWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var result = System.Windows.MessageBox.Show(
            "Вы действительно хотите выйти из программы?",
            "Подтверждение выхода",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);

            // Если пользователь нажал "Нет" — отменяем закрытие окна
            if (result == System.Windows.MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        // Срабатывает ПОСЛЕ окончательного закрытия окна (полностью завершает процесс приложения)
        private void StartingWindow_Closed(object sender, EventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }
    }
}
