using MiniHelpDesk.CQRS.Commands;
using MiniHelpDesk.CQRS.Handlers;
using MiniHelpDesk.CQRS.Queries;
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;

namespace MiniHelpDesk.CQRS;

/*
 * CommandBus centralizuje obsługę komend i zapytań.
 * Przekazuje operacje do odpowiednich handlerów.
 */
public class CommandBus
{
    private readonly AddTicketHandler addHandler;
    private readonly DeleteTicketHandler deleteHandler;
    private readonly ChangeTicketStatusHandler statusHandler;
    private readonly ITicketRepository repository;

    public CommandBus(ITicketRepository repository)
    {
        this.repository = repository;

        addHandler = new AddTicketHandler(
            repository, new Validation.TicketValidator());

        deleteHandler = new DeleteTicketHandler(repository);
        statusHandler = new ChangeTicketStatusHandler(repository);
    }

    /*
     * Przekazuje komendę dodawania do handlera.
     */
    public Ticket Send(AddTicketCommand command)
        => addHandler.Handle(command);

    /*
     * Przekazuje komendę usuwania do handlera.
     */
    public void Send(DeleteTicketCommand command)
        => deleteHandler.Handle(command);

    /*
     * Przekazuje komendę zmiany statusu do handlera.
     */
    public void Send(ChangeTicketStatusCommand command)
        => statusHandler.Handle(command);

    /*
     * Obsługuje zapytanie o listę zgłoszeń.
     */
    public IReadOnlyList<Ticket> Query(GetTicketsQuery query)
        => repository.GetAll();
}
