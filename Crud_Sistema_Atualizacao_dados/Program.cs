using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthCareConsole
{
    class Paciente
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? DataNascimento { get; set; }
        public string? CartaoSus { get; set; }
        public string? Cpf { get; set; }
        public string? Telefone { get; set; }
    }

    class Program
    {
        static List<Paciente> listaPacientes = new List<Paciente>();
        static int proximoId = 1;

        static void Main(string[] args)
        {
            listaPacientes.Add(new Paciente
            {
                Id = proximoId++,
                Nome = "Maria da Silva Oliveira",
                DataNascimento = "12/05/1980",
                CartaoSus = "700.1234.5678.9012",
                Cpf = "123.456.789-00",
                Telefone = "(14) 99999-9999"
            });

            bool rodando = true;
            while (rodando)
            {
                Console.Clear();
                Console.WriteLine("======= HEALTHCARE SYSTEM - CONSOLE =======");
                Console.WriteLine("1 - Cadastrar Paciente (Create)");
                Console.WriteLine("2 - Listar Pacientes (Read)");
                Console.WriteLine("3 - Atualizar Dados de Paciente (Update)");
                Console.WriteLine("4 - Remover Paciente (Delete)");
                Console.WriteLine("5 - Sair");
                Console.WriteLine("===========================================");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine()!;

                switch (opcao)
                {
                    case "1":
                        CriarPaciente();
                        break;
                    case "2":
                        LerPacientes();
                        break;
                    case "3":
                        AtualizarPaciente();
                        break;
                    case "4":
                        DeletarPaciente();
                        break;
                    case "5":
                        rodando = false;
                        break;
                    default:
                        Console.WriteLine("\nOpção inválida! Pressione qualquer tecla para tentar novamente.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CriarPaciente()
        {
            Console.Clear();
            Console.WriteLine("--- CADASTRAR NOVO PACIENTE ---");
            Paciente novoPaciente = new Paciente();
            novoPaciente.Id = proximoId++;

            Console.Write("Nome Completo: ");
            novoPaciente.Nome = Console.ReadLine();

            Console.Write("Data de Nascimento (DD/MM/AAAA): ");
            novoPaciente.DataNascimento = Console.ReadLine();

            Console.Write("Cartão SUS: ");
            novoPaciente.CartaoSus = Console.ReadLine();

            Console.Write("CPF: ");
            novoPaciente.Cpf = Console.ReadLine();

            Console.Write("Telefone: ");
            novoPaciente.Telefone = Console.ReadLine();

            listaPacientes.Add(novoPaciente);

            Console.WriteLine("\nPaciente cadastrado com sucesso!");
            Console.WriteLine("Pressione qualquer tecla para retornar.");
            Console.ReadKey();
        }

        static void LerPacientes()
        {
            Console.Clear();
            Console.WriteLine("--- LISTA DE PACIENTES CADASTRADOS ---");

            if (listaPacientes.Count == 0)
            {
                Console.WriteLine("Nenhum registro encontrado.");
            }
            else
            {
                foreach (var p in listaPacientes)
                {
                    Console.WriteLine($"[ID: {p.Id}] Nome: {p.Nome}");
                    Console.WriteLine($"      Nascimento: {p.DataNascimento} | SUS: {p.CartaoSus} | CPF: {p.Cpf} | Tel: {p.Telefone}");
                    Console.WriteLine("-----------------------------------------------------------------");
                }
            }

            Console.WriteLine("\nPressione qualquer tecla para retornar.");
            Console.ReadKey();
        }

        static void AtualizarPaciente()
        {
            Console.Clear();
            Console.WriteLine("--- ATUALIZAÇÃO DE DADOS CADASTRAIS ---");
            Console.Write("Informe o ID do paciente que deseja atualizar: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Paciente paciente = listaPacientes.FirstOrDefault(p => p.Id == id)!;

                if (paciente != null)
                {
                    Console.WriteLine($"\nModificando dados de: {paciente.Nome}");
                    Console.WriteLine("(Pressione ENTER sem digitar nada para manter o valor atual)");

                    Console.Write($"Novo Nome [{paciente.Nome}]: ");
                    string novoNome = Console.ReadLine()!;
                    if (!string.IsNullOrEmpty(novoNome)) paciente.Nome = novoNome;

                    Console.Write($"Nova Data de Nascimento [{paciente.DataNascimento}]: ");
                    string novaData = Console.ReadLine()!;
                    if (!string.IsNullOrEmpty(novaData)) paciente.DataNascimento = novaData;

                    Console.Write($"Novo Cartão SUS [{paciente.CartaoSus}]: ");
                    string novoSus = Console.ReadLine()!;
                    if (!string.IsNullOrEmpty(novoSus)) paciente.CartaoSus = novoSus;

                    Console.Write($"Novo CPF [{paciente.Cpf}]: ");
                    string novoCpf = Console.ReadLine()!;
                    if (!string.IsNullOrEmpty(novoCpf)) paciente.Cpf = novoCpf;

                    Console.Write($"Novo Telefone [{paciente.Telefone}]: ");
                    string novoTel = Console.ReadLine()!;
                    if (!string.IsNullOrEmpty(novoTel)) paciente.Telefone = novoTel;

                    Console.WriteLine("\nCadastro atualizado com sucesso!");
                }
                else
                {
                    Console.WriteLine("\nPaciente não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("\nID inválido.");
            }

            Console.WriteLine("Pressione qualquer tecla para retornar.");
            Console.ReadKey();
        }

        static void DeletarPaciente()
        {
            Console.Clear();
            Console.WriteLine("--- REMOVER PACIENTE ---");
            Console.Write("Informe o ID do paciente que deseja remover: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Paciente paciente = listaPacientes.FirstOrDefault(p => p.Id == id)!;

                if (paciente != null)
                {
                    listaPacientes.Remove(paciente);
                    Console.WriteLine($"\nPaciente {paciente.Nome} removido com sucesso.");
                }
                else
                {
                    Console.WriteLine("\nPaciente não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("\nID inválido.");
            }

            Console.WriteLine("Pressione qualquer tecla para retornar.");
            Console.ReadKey();
        }
    }
}