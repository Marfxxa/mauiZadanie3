using Microsoft.Maui;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHelpDesk.CQRS;
using MiniHelpDesk.CQRS.Commands;
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;
using System.ComponentModel;

namespace MiniHelpDesk.Tests;

/*
 * Klasa TicketTests zawiera testy jednostkowe logiki aplikacji.
 * Testy wykorzystują framework MSTest i jego asercje.
 */
[TestClass]
public class TicketTests
{
    /*
     * Test sprawdza poprawność prawidłowych danych.
     */
    [TestMethod]
    public void ValidData_ShouldHaveNoErrors()
    {
        var validator = new TicketValidator();

        var errors = validator.Validate(
            "Komputer",
            "Komputer nie uruchamia się",
            "Wysoki");

        Assert.AreEqual(0, errors.Count);
    }

    /*
     * Test sprawdza odrzucenie zbyt krótkiej nazwy.
     */
    [TestMethod]
    public void ShortName_ShouldReturnError()
    {
        var validator = new TicketValidator();

        var errors = validator.Validate(
            "PC",
            "Komputer nie uruchamia się",
            "Wysoki");

        Assert.IsTrue(errors.ContainsKey("Name"));
    }

    /*
     * Test sprawdza odrzucenie zbyt krótkiego opisu.
     */
    [TestMethod]
    public void ShortDescription_ShouldReturnError()
    {
        var validator = new TicketValidator();

        var errors = validator.Validate(
            "Komputer",
            "Problem",
            "Niski");

        Assert.IsTrue(errors.ContainsKey("Description"));
    }

    /*
     * Test sprawdza dodawanie zgłoszenia przez CommandBus.
     */
    [TestMethod]
    public void AddTicket_ShouldSaveTicket()
    {
        var repository = new InMemoryTicketRepository();
        var bus = new CommandBus(repository);

        var ticket = bus.Send(new AddTicketCommand(
            "Drukarka",
            "Drukarka nie odpowiada",
            "Średni"));

        Assert.AreEqual(1, repository.GetAll().Count);
        Assert.AreEqual("Nowe", ticket.Status);
    }

    /*
     * Test sprawdza zmianę statusu i powiadomienie obserwatora.
     */
    [TestMethod]
    public void ChangeStatus_ShouldNotifyObserver()
    {
        var repository = new InMemoryTicketRepository();
        var bus = new CommandBus(repository);

        var ticket = bus.Send(new AddTicketCommand(
            "Internet",
            "Brak połączenia z internetem",
            "Wysoki"));

        bool notified = false;

        ticket.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(Ticket.Status))
                notified = true;
        };

        bus.Send(new ChangeTicketStatusCommand(
            ticket.Id, "W trakcie"));

        Assert.AreEqual("W trakcie", ticket.Status);
        Assert.IsTrue(notified);
    }

    /*
     * Pomocniczy runner uruchamia testy w ramach aplikacji.
     * Nie zastępuje standardowego dotnet test.
     */
    public static void RunAll()
    {
        var tests = new TicketTests();

        tests.ValidData_ShouldHaveNoErrors();
        tests.ShortName_ShouldReturnError();
        tests.ShortDescription_ShouldReturnError();
        tests.AddTicket_ShouldSaveTicket();
        tests.ChangeStatus_ShouldNotifyObserver();
    }
}
