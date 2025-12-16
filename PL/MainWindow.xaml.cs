using System;
using System.Windows;
using BlApi;


namespace PL
{
    public partial class MainWindow : Window
    {
        static readonly IBl s_bl = Factory.Get();

        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow));


        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }
        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow), new PropertyMetadata(new BO.Config()));


        public void ClockObserver()
        {

            CurrentTime = s_bl.Admin.GetClock();
        }


        public void ConfigObserver()
        {

            Configuration = s_bl.Admin.GetConfig();
        }
        /// <summary>
        /// function that runs when the main window is loaded
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {

            CurrentTime = s_bl.Admin.GetClock();
            Configuration = s_bl.Admin.GetConfig();


            s_bl.Admin.AddClockObserver(ClockObserver);
            s_bl.Admin.AddConfigObserver(ConfigObserver);
        }


        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(TimeSpan.FromMinutes(1));
        }

        private void btnAddOneHour_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(TimeSpan.FromHours(1));
        }

        private void btnAddOneDay_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(TimeSpan.FromDays(1));
        }

        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(TimeSpan.FromDays(30));
        }

        private void btnAddOneYear_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(TimeSpan.FromDays(365));
        }

        private void OnMainWindowClosed(object sender, EventArgs e)
        {
            s_bl.Admin.RemoveClockObserver(ClockObserver);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
        }
        private void btnInitializeDataBase_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.InitializeDB();
        }

        private void btnResetDataBase_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ResetDB();
        }

        private void btnShowLists_Click(object sender, RoutedEventArgs e)
        {
            new PL.Order.OrderListWindow().Show();
            new PL.Courier.CourierListWindow().Show();
        }


    }
}