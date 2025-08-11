using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.GuestService;
using BookingApp.ViewModels;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;


namespace BookingApp.View
{
    public partial class LeaveReviewView : UserControl
    {
        private LeaveReviewViewModel _viewModel;

        public LeaveReviewView(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();

            _viewModel = new LeaveReviewViewModel();
            DataContext = _viewModel;

        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ResetForm();
        }

    }
}
