using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model;
using BookingApp.ViewModels.GuideViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class ActiveTourView : Page
    {
        public ActiveTourView(TourExecutionDTO execution)
        {
            InitializeComponent();
            DataContext = new ActiveTourViewModel(execution);
        }

        private void TouristGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is ActiveTourViewModel vm)
            {
                vm.SelectedTourists = TouristGrid.SelectedItems
                    .OfType<TouristInfoDTO>()
                    .ToList();
            }
        }
    }
}
