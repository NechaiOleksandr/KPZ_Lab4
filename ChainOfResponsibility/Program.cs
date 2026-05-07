public abstract class SupportHandler
{
    protected SupportHandler NextHandler;

    public void SetNext(SupportHandler handler)
    {
        NextHandler = handler;
    }

    public abstract bool HandleRequest(int choice);
}

public class BillingHandler : SupportHandler
{
    public override bool HandleRequest(int choice)
    {
        if (choice == 1)
        {
            Console.WriteLine("\nПеренаправляємо у фінансовий відділ...");
            Console.WriteLine("Ваш баланс: 150.00 грн. Останній платіж: вчора.");
            return true;
        }
        return NextHandler?.HandleRequest(choice) ?? false;
    }
}

public class TechnicalHandler : SupportHandler
{
    public override bool HandleRequest(int choice)
    {
        if (choice == 2)
        {
            Console.WriteLine("\nЗ'єднуємо з технічним спеціалістом...");
            Console.WriteLine("Перевірте, чи світиться індикатор 'Internet' на роутері.");
            return true;
        }
        return NextHandler?.HandleRequest(choice) ?? false;
    }
}

public class TariffHandler : SupportHandler
{
    public override bool HandleRequest(int choice)
    {
        if (choice == 3)
        {
            Console.WriteLine("\nЗавантажуємо доступні тарифи...");
            Console.WriteLine("Ваш поточний тариф: 'Turbo 2026'. Доступно для переходу: 'Turbo Ultimate'.");
            return true;
        }
        return NextHandler?.HandleRequest(choice) ?? false;
    }
}

public class OperatorHandler : SupportHandler
{
    public override bool HandleRequest(int choice)
    {
        if (choice == 4)
        {
            Console.WriteLine("\n[Система]: Зачекайте на лінії, оператор відповість за 2 хвилини...");
            Console.WriteLine("Вас з'єднано з оператором.");
            return true;
        }
        return NextHandler?.HandleRequest(choice) ?? false;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var billing = new BillingHandler();
        var technical = new TechnicalHandler();
        var tariff = new TariffHandler();
        var humanOperator = new OperatorHandler();

        billing.SetNext(technical);
        technical.SetNext(tariff);
        tariff.SetNext(humanOperator);

        bool isHandled = false;

        while (!isHandled)
        {
            Console.WriteLine("\nВітаємо у службі підтримки Gemini-Telecom!");
            Console.WriteLine("Оберіть категорію питання:");
            Console.WriteLine("1. Фінанси та оплата");
            Console.WriteLine("2. Технічні несправності");
            Console.WriteLine("3. Зміна тарифного плану");
            Console.WriteLine("4. Зв'язок з оператором");
            Console.Write("Ваш вибір: ");

            if (int.TryParse(Console.ReadLine(), out int userChoice))
            {
                isHandled = billing.HandleRequest(userChoice);

                if (!isHandled)
                {
                    Console.WriteLine("\nНевірний вибір. Спробуйте ще раз.");
                }
                else
                {
                    Console.WriteLine("\nДякуємо, що скористалися нашими послугами!");
                }
            }
            else
            {
                Console.WriteLine("\nБудь ласка, введіть число.");
            }
        }
    }
}