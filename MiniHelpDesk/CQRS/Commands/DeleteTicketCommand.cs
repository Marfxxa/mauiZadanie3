namespace MiniHelpDesk.CQRS.Commands;

/*
 * Komenda określa zgłoszenie przeznaczone do usunięcia.
 */
public record DeleteTicketCommand(Guid Id);
