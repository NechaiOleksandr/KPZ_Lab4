class CommandCentre
{
    private List<Runway> _runways = new List<Runway>();
    private List<Aircraft> _aircrafts = new List<Aircraft>();

    public void RegisterRunway(Runway runway) => _runways.Add(runway);
    public void RegisterAircraft(Aircraft aircraft) => _aircrafts.Add(aircraft);

    public void RequestLanding(Aircraft aircraft)
    {
        Console.WriteLine($"[Командний центр]: Літак {aircraft.Name} запитує дозвіл посадку.");

        var freeRunway = _runways.FirstOrDefault(r => !r.IsBusy);

        if (freeRunway != null)
        {
            Console.WriteLine($"[Командний центр]: Смуга {freeRunway.Id} доступна для {aircraft.Name}.");
            freeRunway.IsBusy = true;
            freeRunway.HighLightRed();

            aircraft.SetLandingStatus(freeRunway.Id);
            Console.WriteLine($"[Командний центр]: Літак {aircraft.Name} успішно приземлився.");
        }
        else
        {
            Console.WriteLine($"[Командний центр]: Відмовлено запит на посадку для {aircraft.Name}. Всі смуги зайняті.");
        }
    }

    public void RequestTakeOff(Aircraft aircraft)
    {
        if (aircraft.CurrentRunwayId == Guid.Empty) return;

        Console.WriteLine($"[Командний центр]: Літак {aircraft.Name} запитує дозвіл на зліт.");

        var runway = _runways.FirstOrDefault(r => r.Id == aircraft.CurrentRunwayId);
        if (runway != null)
        {
            runway.IsBusy = false;
            runway.HighLightGreen();

            aircraft.ClearLandingStatus();
            Console.WriteLine($"[Командний центр]: Літаку {aircraft.Name} погоджено запит на зліт.");
        }
    }
}

class Aircraft
{
    public string Name { get; }
    private CommandCentre _mediator;
    public Guid CurrentRunwayId { get; private set; }

    public Aircraft(string name, CommandCentre mediator)
    {
        Name = name;
        _mediator = mediator;
        _mediator.RegisterAircraft(this);
    }

    public void Land()
    {
        _mediator.RequestLanding(this);
    }

    public void TakeOff()
    {
        _mediator.RequestTakeOff(this);
    }

    public void SetLandingStatus(Guid runwayId) => CurrentRunwayId = runwayId;
    public void ClearLandingStatus() => CurrentRunwayId = Guid.Empty;
}

class Runway
{
    public readonly Guid Id = Guid.NewGuid();
    public bool IsBusy { get; set; }

    public Runway(CommandCentre mediator)
    {
        mediator.RegisterRunway(this);
    }

    public void HighLightRed()
    {
        Console.WriteLine($"[Злітна смуга]: Смуга {Id} стала зайнятою.");
    }

    public void HighLightGreen()
    {
        Console.WriteLine($"[Злітна смуга]: Runway {Id} вільною.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        CommandCentre atc = new CommandCentre();

        Runway runway1 = new Runway(atc);
        Runway runway2 = new Runway(atc);

        Aircraft boeing = new Aircraft("Boeing 747", atc);
        Aircraft airbus = new Aircraft("Airbus A320", atc);
        Aircraft cessna = new Aircraft("Cessna 172", atc);

        boeing.Land();
        Console.WriteLine();
        airbus.Land();
        Console.WriteLine();

        cessna.Land();
        Console.WriteLine();

        boeing.TakeOff();
        Console.WriteLine();

        cessna.Land();
    }
}