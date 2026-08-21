
class Engine { }

class AgregatedCar
{
    private readonly Engine _engine;

    public AgregatedCar()
    {
        _engine = new Engine();
    }
}

class ComposedCar
{
    private readonly Engine _engine;

    public ComposedCar(Engine engine)
    {
        _engine = engine;
    }
}