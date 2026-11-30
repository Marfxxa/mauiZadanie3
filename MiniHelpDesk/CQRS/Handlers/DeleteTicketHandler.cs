using MiniHelpDesk.CQRS.Commands;
using MiniHelpDesk.Data;

namespace MiniHelpDesk.CQRS.Handlers;

/*
 * Handler odpowiada za usuwanie zgłoszeń.
 */
public class DeleteTicketHandler
{
    private readonly ITicketRepository repository;

    public DeleteTicketHandler(ITicketRepository repository)
    {
        this.repository = repository;
    }

    /*
     * Usuwa zgłoszenie o wskazanym identyfikatorze.
     */
    public void Handle(DeleteTicketCommand command)
    {
        repository.Delete(command.Id);
    }
}
