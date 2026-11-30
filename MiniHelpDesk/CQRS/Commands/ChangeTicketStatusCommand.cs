namespace MiniHelpDesk.CQRS.Commands;

/*
 * Komenda zawiera identyfikator zgłoszenia i nowy status.
 */
public record ChangeTicketStatusCommand(
    Guid Id,
    string Status);
