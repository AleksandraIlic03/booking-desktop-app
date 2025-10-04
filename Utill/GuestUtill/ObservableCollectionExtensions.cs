using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Utill.GuestUtill
{
    public static class ObservableCollectionExtensions
    {
        public static void RefreshWith<T>(this ObservableCollection<T> target, IEnumerable<T> source, Func<T, IComparable> orderBy = null, bool descending = false)
        {
            target.Clear();
            IEnumerable<T> sorted = source;

            if (orderBy != null)
            {
                sorted = descending
                         ? source.OrderByDescending(orderBy)
                         : source.OrderBy(orderBy);
            }

            foreach (var item in sorted)
                target.Add(item);
        }
        public static void RefreshWith<T>(this ObservableCollection<T> target, IEnumerable<T> source)
        {
            target.Clear();
            foreach (var item in source)
                target.Add(item);
        }

    }
}
