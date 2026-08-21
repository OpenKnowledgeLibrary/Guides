#region 1

Animal animal = new Cat();

// List<Animal> list = new List<Cat>();
// IEnumerable<Animal> en = new List<Cat>().AsEnumerable();

// Box<Animal> box = new Box<Cat>();
// ICoBox<Animal> box = new Box<Cat>();
// IContrBox<Cat> box = new Box<Animal>();

#endregion

#region 2
Action<Animal> animalAction = animal => animal.Walk();
Action<Cat> catAction = cat => cat.Meow();

DoActionWithAnimal(animalAction);
DoActionWithCat(catAction);

// DoActionWithAnimal(catAction);
// DoActionWithCat(animalAction);
#endregion 2

#region Actions

static void DoActionWithAnimal(Action<Animal> action)
{
    action(new Animal());
}

static void DoActionWithCat(Action<Cat> action)
{
    action(new Cat());
}

#endregion Actions

#region Animals

public class Animal
{
    public void Walk()
    {
        Console.WriteLine("Walking");
    }
}

public class Cat : Animal
{
    public void Meow()
    {
        Console.WriteLine("Meowing");
    }
}

#endregion Animals

#region Box

public interface ICoBox<out T>
{
    T Item { get; }
}

public interface IContrBox<in T>
{
    T Item { set; }
}

public class Box<T> : ICoBox<T>
{
    public T Item => throw new NotImplementedException();
}

#endregion Box