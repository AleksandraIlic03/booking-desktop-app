using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
namespace BookingApp.Service.OwnerService.OwnerHelper
{
    public static class VisualTreeHelperService
    {
        public static Panel FindChildPanel(DependencyObject parent, string panelName)
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is Panel p && p.Name == panelName)
                    return p;

                var result = FindChildPanel(child, panelName);
                if (result != null) return result;
            }
            return null;
        }

        public static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            while (parent != null)
            {
                if (parent is T tParent)
                    return tParent;

                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }
    }
}
