using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MiniHelpDesk.Models;

/*
 * Klasa Ticket reprezentuje pojedyncze zgłoszenie techniczne.
 *
 * Właściwości:
 * Id - unikalny identyfikator zgłoszenia.
 * Name - nazwa zgłoszenia.
 * Description - opis problemu.
 * Priority - priorytet zgłoszenia.
 * Status - aktualny status zgłoszenia.
 *
 * Klasa implementuje INotifyPropertyChanged, aby informować
 * interfejs użytkownika o zmianach właściwości.
 */
public class Ticket : INotifyPropertyChanged
{
    public Guid Id { get; set; } = Guid.NewGuid();

    private string name = "";
    private string description = "";
    private string priority = "";
    private string status = "Nowe";

    public string Name
    {
        get => name;
        set => SetProperty(ref name, value);
    }

    public string Description
    {
        get => description;
        set => SetProperty(ref description, value);
    }

    public string Priority
    {
        get => priority;
        set => SetProperty(ref priority, value);
    }

    public string Status
    {
        get => status;
        set => SetProperty(ref status, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /*
     * Ustawia nową wartość właściwości.
     * Jeśli wartość uległa zmianie, wysyła powiadomienie
     * PropertyChanged do obserwatorów.
     */
    private void SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;

        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}