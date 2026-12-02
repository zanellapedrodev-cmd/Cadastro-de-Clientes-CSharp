using System;
using System.Collections.Generic;

    class Cliente
     {
         public int Codigo;
         public string Nome = "";
         public string Endereco = "";
    
    }
class Program
{
     static void Main()
     {
        List<Cliente> clientes = new List<Cliente>();
        int proximoCodigo = 1;

        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n===CADASTRO DE CLIENTES===");
            Console.WriteLine("1 - Cadastrar cliente");
            Console.WriteLine("2 - Listar clientes");
            Console.WriteLine("3 - Alterar cliente");
            Console.WriteLine("4 - Excluir cliente");
            Console.WriteLine("0 - Sair");

            Console.WriteLine("Escolha: ");
            string opcao = Console.ReadLine() ?? "";
            Console.WriteLine($"Você digitou: [{opcao}] \n");

            switch (opcao)
            {
                case "1":
                {
                    Cliente cliente = new Cliente();

                    cliente.Codigo = proximoCodigo;

                    Console.Write("Nome: ");
                    cliente.Nome = Console.ReadLine() ?? "";

                    Console.Write("Endereço: ");
                    cliente.Endereco = Console.ReadLine() ?? "";

                    clientes.Add(cliente);
                    proximoCodigo++;

                    Console.WriteLine("Cliente cadastrado com sucesso!");
                    break;
                }

                case "2":
                {
                     Console.WriteLine($"Total de clientes: {clientes.Count} \n");
                    foreach (Cliente cliente in clientes)
                    {
                    Console.WriteLine("-------------------------");
                    Console.WriteLine($"Código: {cliente.Codigo}");
                    Console.WriteLine($"Nome: {cliente.Nome}");
                    Console.WriteLine($"Endereço: {cliente.Endereco}");
                    Console.WriteLine("-------------------------");
                    }
                    break;
                }

                case "3":
                {
                    Console.WriteLine("Digite o código do cliente que deseja alterar: ");
                    int codigoBusca = int.Parse(Console.ReadLine()!);
                    bool encontrado = false;
                    foreach (Cliente cliente in clientes)
                    {
                        if (cliente.Codigo == codigoBusca)
                        {
                            encontrado = true;

                        Console.WriteLine("Cliente encontrado! \n");
                        Console.WriteLine($"Nome do cliente: {cliente.Nome}");
                        Console.WriteLine($"Endereço do cliente: {cliente.Endereco} \n");

                        Console.Write("Nome: ");
                        cliente.Nome = Console.ReadLine() ?? "";

                        Console.Write("Endereço: ");
                        cliente.Endereco = Console.ReadLine() ?? "";
                        }
                    }
                    if(encontrado == false)
                    {
                        Console.WriteLine("Cliente não encontrado!");
                    }
                    break;
                }

                case "4":
                {
                Console.WriteLine("Digite o código do cliente que deseja excluir: ");
                int codigoExcluir = int.Parse(Console.ReadLine()!);
                bool encontrado = false;
                Cliente? clienteExcluido = null;

                foreach (Cliente cliente in clientes)
                {
                    if(cliente.Codigo == codigoExcluir)
                    {
                        encontrado = true;
                        clienteExcluido = cliente;

                     Console.WriteLine("Cliente encontrado! \n");
                     Console.WriteLine($"Nome do cliente: {cliente.Nome}");
                     Console.WriteLine($"Endereço do cliente: {cliente.Endereco} \n"); 
                    }
                }

                if (clienteExcluido != null)
                {
                 clientes.Remove(clienteExcluido);
                 Console.WriteLine("Cliente excluído com sucesso!");
                }

                if (encontrado == false)
                {
                     Console.WriteLine("Cliente não encontrado!");
                }
               
                break;
}

                case "0":
                continuar = false;
                break;

                default:
                Console.WriteLine("Opção inválida!");
                break;
        } 
     }
}  
}
