using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MiniHelpDesk.CQRS;
using MiniHelpDesk.CQRS.Commands;
using MiniHelpDesk.CQRS.Queries;
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.ViewModels;

/*
 * MainViewModel zarządza danymi prezentowanymi na głównym ekranie.
 * Wykorzystuje ObservableCollection i INotifyPropertyChanged.
 */
public class MainViewModel : INotifyPropertyChanged
{
    private readonly CommandBus bus;
    private readonly TicketValidator validator = new();

    public ObservableCollection<Ticket> Tickets { get; } = new();

    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Priority { get; set; } = "";

    private string nameError = "";
    private string descriptionError = "";
    private string priorityError = "";
    private string message = "";

    public string NameError
    {
        get => nameError;
        set => SetProperty(ref nameError, value);
    }

    public string DescriptionError
    {
        get => descriptionError;
        set => SetProperty(ref descriptionError, value);
    }

    public string PriorityError
    {
        get => priorityError;
        set => SetProperty(ref priorityError, value);
    }

    public string Message
    {
        get => message;
        set => SetProperty(ref message, value);
    }

    public int TotalCount => Tickets.Count;

    public int OpenCount =>
        Tickets.Count(t => t.Status != "Zamknięte");

    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand RefreshCommand { get; }

    /*
     * Inicjalizuje repozytorium, CommandBus oraz komendy.
     */
    public MainViewModel()
    {
        var repository = new InMemoryTicketRepository();
        bus = new CommandBus(repository);

        AddCommand = new Command(AddTicket);
        DeleteCommand = new Command<Ticket>(DeleteTicket);
        RefreshCommand = new Command<Ticket>(ChangeStatus);

        LoadTickets();
    }

    /*
     * Odczytuje zgłoszenia przez Query i uzupełnia kolekcję.
     */
    private void LoadTickets()
    {
        Tickets.Clear();

        foreach (var ticket in bus.Query(new GetTicketsQuery()))
            Tickets.Add(ticket);

        UpdateCounters();
    }

    /*
     * Sprawdza poprawność formularza i dodaje zgłoszenie.
     * Niepoprawne dane nie są wysyłane do repozytorium.
     */
    private void AddTicket()
    {
        var errors = validator.Validate(Name, Description, Priority);

        NameError = errors.GetValueOrDefault("Name", "");
        DescriptionError = errors.GetValueOrDefault("Description", "");
        PriorityError = errors.GetValueOrDefault("Priority", "");

        if (errors.Count > 0)
        {
            Message = "Popraw błędy w formularzu.";
            return;
        }

        try
        {
            var ticket = bus.Send(new AddTicketCommand(
                Name, Description, Priority));

            Tickets.Add(ticket);

            Name = "";
            Description = "";
            Priority = "";

            NameError = "";
            DescriptionError = "";
            PriorityError = "";

            Message = "Dodano zgłoszenie.";
            UpdateCounters();
        }
        catch (Exception ex)
        {
            Message = ex.Message;
        }
    }

    /*
     * Usuwa wskazane zgłoszenie z repozytorium i kolekcji.
     */
    private void DeleteTicket(Ticket? ticket)
    {
        if (ticket == null)
            return;

        bus.Send(new DeleteTicketCommand(ticket.Id));
        Tickets.Remove(ticket);

        Message = "Usunięto zgłoszenie.";
        UpdateCounters();
    }

    /*
     * Zmienia status wybranego zgłoszenia.
     * Obiekt pozostaje w ObservableCollection.
     */
    private void ChangeStatus(Ticket? ticket)
    {
        if (ticket == null)
            return;

        string nextStatus = ticket.Status switch
        {
            "Nowe" => "W trakcie",
            "W trakcie" => "Zamknięte",
            _ => "Nowe"
        };

        bus.Send(new ChangeTicketStatusCommand(
            ticket.Id, nextStatus));

        UpdateCounters();
        Message = "Zmieniono status zgłoszenia.";
    }

    /*
     * Aktualizuje liczbę wszystkich i niezakończonych zgłoszeń.
     */
    private void UpdateCounters()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(OpenCount));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /*
     * Informuje interfejs o zmianie właściwości ViewModelu.
     */
    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(propertyName));
    }

    private void SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        OnPropertyChanged(propertyName);
    }
}
