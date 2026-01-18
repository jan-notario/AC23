// Act 1

// public class Calculator
// {
//     public int number1, number2, sum;

//     public void calculate()
//     {
//         number1 = 10;
//         number2 = 20;
//         sum = number1 + number2;
//     }

//     public void print()
//     {
//         Console.WriteLine(sum);
//     }
// } //FALTA 3

// Act 2

// public class UserManager
// {
//     public void p(string n, int a, string e)
//     {
//         if (a > 18)
//         {
//             if (n.Length > 0)
//             {
//                 if (e.Length > 0)
//                 {
//                     // Procesar usuario
//                     Console.WriteLine("Usuario creado");
//                 }
//                 else
//                 {
//                     Console.WriteLine("Email vacío");
//                 }
//             }
//             else
//             {
//                 Console.WriteLine("Nombre vacío");
//             }
//         }
//         else
//         {
//             Console.WriteLine("Usuario menor de edad");
//         }
//     }
// }

// 1. Se deberia de cambiar el nombre del metodo p a un nombre mas descriptivo como CreateUser, las variables n, a, e tambien deberian de tener nombres mas descriptivos como name, age, email  
// 2. Hay demasiados niveles de anidacion, se deberian de poner menos cantidad de ifs anidados
// 3. simplificar las condiciones para mejorar la legibilidad del codigo (poner que en caso de que falle alguna condicion se salga del metodo)

// Act 3

// using System.ComponentModel.DataAnnotations;

// public void ProcessOrder(Order o)
// {
//     // Validar
//     ValidateOrder(o);

//     // Calcular
//     CalculateTotal(o);

//     // Aplicar descuento
//     ApplyDiscount(o);

//     // Guardar
//     database.SaveOrder(o);

//     // Enviar email
//     string msg = "Tu pedido es: " + total;
//     emailService.Send(o.Customer.Email, msg);
// }

// public bool ValidateOrder(Order o)
// {
//     if (o.Items.Count == 0) return false;
//     if (o.Customer == null) return false;
//     return true;
// }

// public decimal CalculateTotal(Order o)
// {
//     decimal total = 0;
//     foreach (var item in o.Items)
//     {
//         total += item.Price * item.Quantity;
//     }
// }

// public void ApplyDiscount(Order o)
// {
//     if (o.Customer.IsVIP)
//     {
//         total = total * 0.9m;
//     }
// }

// ACT 4

// public int calculate(int a, int b)
// {
//     // Operaciones matemáticas
//     int sum = a + b;
//     int doubleSum = sum * 2;
//     int result = doubleSum - 5;

//     return result;
// }

// ACT 5

// public class User
// {
//     public int userId, age;
//     public string name, email;

//     public void set(int userId, int age, string name, string email)
//     {
//         this.userId = userId; this.age = age; this.name = name; this.email = email;
//     }

//     public void checkAge()
//     {
//         // chequear edad
//         if (age < 18)
//         {
//             Console.WriteLine("No");
//         }
//         else
//         {
//             Console.WriteLine("Si");
//         }
//     }

//     public void sendEmail()
//     {
//         // enviar datos
//         if (email.Length > 0)
//         {
//             // email es valido
//             Console.WriteLine("Email sent to: " + email);
//         }
//     }
// }

// ACT 6

// Console.WriteLine("Enter your name: "); 
// string name = Console.ReadLine();

// Console.WriteLine("Enter your address: "); 
// string address = Console.ReadLine();

// Console.WriteLine("Enter your age: ");
// int age = Convert.ToInt32(Console.ReadLine());

// Console.WriteLine("Enter your phone number: "); 
// string phoneNumber = Console.ReadLine();

// Console.WriteLine("Name: " + name); 
// Console.WriteLine("Address: " + address); 
// Console.WriteLine("Age: " + age); 
// Console.WriteLine("Phone Number: " + phoneNumber);

// Console.ReadLine();