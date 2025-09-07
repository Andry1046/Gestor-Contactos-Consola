using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

class GestorContactos()
{
    public static void Main(string[] args)
    {
        int me = 0;
        Contact num = new();

        while (me != 6)
        {
            if (!System.Diagnostics.Debugger.IsAttached)
            {
                Console.Clear();
            }
            Console.WriteLine("1.Agregar\n2. Editar\n3. Eliminar\n4. Buscar\n5. Listar\n6. Salir");
            while (true)
            {
                Console.Write("Ingresa un número: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out me))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Entrada inválida, intenta de nuevo.");
                }
                
            }
            Menu(me,num);
            Console.WriteLine("Precione cualquier tecla para avanzar");
            Console.ReadKey();

        }

    }
    public static string Indata(string a)
    {
        Console.WriteLine(a);
        string? enter = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(enter))
        {
            throw new ArgumentException("El dato no puede estar vacio", nameof(a));
        }
            return enter;
    }
    static void Menu(int me,Contact entra)
    {
        
        switch (me)
        {
            case 1:
                entra.Add(Indata);
                Console.WriteLine("Contacto agregado");
                break;
            case 2:

                break;
            case 3:

                break;
            case 4:

                break;
            case 5:
                entra.List();
                break;
        }
    }

    class Contact
    {
        public string Name { get; private set; }
        public string Phone { get; private set; }
        public List<Contact> Agenda { get; private set; }
        public Contact()
        {
            Name = "";
            Phone = "";
            Agenda = [];
        }
        public Contact(string Name, string Phone)
        {
            this.Name = Name;
            this.Phone = Phone;
            Agenda = [];
        }

        public void Add(Func<string, string> entrada)
        {
            string name = entrada("Ingrese el Nombre");
            string phone = entrada("Ingrese el telefono");

            Agenda.Add(new Contact(name, phone));

        }
        public void List()
        {
            Console.WriteLine("---------Lista de Contactos----------\n");
            foreach (var salida in Agenda)
            {
                Console.WriteLine($"{salida.Name} - {salida.Phone}");
            }
        }
        public void Edit()
        {
            Console.WriteLine("Que desea modificar?\n1. Nombre\n 2. Telefono");
        }
    }
}