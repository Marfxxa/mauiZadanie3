using MiniHelpDesk.CQRS.Commands;
using MiniHelpDesk.Data;

namespace MiniHelpDesk.CQRS.Handlers;

/*
 * Handler odpowiada za zmianę statusu zgłoszenia.
 */
public class ChangeTicketStatusHandler
{
    private readonly ITicketRepository repository;

    private static readonly string[] AllowedStatuses =
    {
        "Nowe", "W trakcie", "Zamknięte"
    };

    public ChangeTicketStatusHandler(
        ITicketRepository repository)
    {
        this.repository = repository;
    }

    /*
     * Zmienia status istniejącego zgłoszenia.
     * Modyfikuje obiekt bez usuwania go z listy.
     */
    public void Handle(ChangeTicketStatusCommand command)
    {
        if (!AllowedStatuses.Contains(command.Status))
            throw new ArgumentException("Niepoprawny status.");

        var ticket = repository.GetById(command.Id);

        if (ticket == null)
            throw new ArgumentException("Nie znaleziono zgłoszenia.");

        ticket.Status = command.Status;
    }
}
