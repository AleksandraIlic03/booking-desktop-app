using System.Windows.Input;

namespace BookingApp.Utill
{
    public interface IKeyboardShortcuts
    {
        void ExecuteShortcut(Key key, ModifierKeys modifiers);
    }
}
