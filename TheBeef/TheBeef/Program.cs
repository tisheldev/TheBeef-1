using TheBeef.entities;
using TheBeef.Services;
using TheBeef.Factory;
using TheBeef.Interfaces;
using TheBeef.pricing;
using TheBeef.Repository;
using TheBeef.Enums;
using TheBeef.Utils;

public static class Program
{
    public static void Main(string[] args)
    {
        var baseDir = AppContext.BaseDirectory;
        var dataDir = Path.Combine(baseDir, "data");
        var usersPath = Path.Combine(dataDir, "users.json");
        var ordersPath = Path.Combine(dataDir, "orders.json");
        var tablesPath = Path.Combine(dataDir, "Table.json");
        var dishPath = Path.Combine(dataDir, "dish.json");
        IPricingStrategyProvider pricingProvider = new PricingStrategyProvider();
        IUserRepository usersRepo = new JsonUserRepository(usersPath);
        IOrderRepository ordersRepo = new JsonOrderRepository(ordersPath);
        ITableRepository tablesRepo = new JsonTableRepository(tablesPath);
        IDishRepository dishRepo = new JsonDishRepository(dishPath);
        IUserIdGenerator userIdGenerator = new UserIdGenerator();
        IOrderIdGenerator orderIdGenerator = new OrderIdGenerator();
        IOrderFactory orderFactory = new OrderFactory(orderIdGenerator);
        IOrderService orderService = new OrderService(pricingProvider, ordersRepo, orderFactory); 
        IPasswordHasher hasher = new Pbkdf2PasswordHasher();
        IPaymentService paymentService = new PaymentService(usersRepo);
        ISeatingService seatingService = new SeatingService(tablesRepo);
        var auth = new AuthenticationService(usersRepo, hasher, userIdGenerator);
        

        var username = "dana";
        var password = "Passw0rd!";
        var displayName = "Dana";


        var user = auth.SignIn(username, password);
        Console.WriteLine(user is not null ? "Sign-in succeeded" : "Sign-in failed");

        var signedInWrong = auth.SignIn(username, "wrong");
        Console.WriteLine(signedInWrong is null ? "Sign-in with wrong password failed as expected" : "Bug: sign-in should have failed");

        List<Dish> dishes = new List<Dish>();
        dishes.Add(dishRepo.GetByName("Milkshake"));
        Table table = seatingService.Assign(2);
        Console.WriteLine(table.Id);
        var checkout = new CheckoutService(orderService,paymentService);
       // paymentService.Deposit(user.Id, 10);
        checkout.placeOrder(user, table, dishes);
        seatingService.releaseTable(table.Id);
        
    }
}
