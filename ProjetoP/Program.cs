using System;
using System.Data.SqlClient;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("SISTEMA DE IMPRESSÕES SENAC");
            Console.WriteLine("1. Cadastrar novo aluno");
            Console.WriteLine("2. Comprar impressões");
            Console.WriteLine("3. Realizar impressão");
            Console.WriteLine("4. Consultar saldo de todos os alunos");
            Console.WriteLine("5. Consultar histórico");
            Console.WriteLine("6. Sair");
            Console.Write("Escolha uma opção: ");
            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1": CadastrarAluno(); break;
                case "2": ComprarImpressoes(); break;
                case "3": RealizarImpressao(); break;
                case "4": ConsultarSaldos(); break;
                case "5": ConsultarHistorico(); break;
                case "6": return;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

    static void CadastrarAluno()
    {
        Console.Write("Digite o nome do aluno: ");
        string nome = Console.ReadLine();

        using (var conexao = conexao.ObterConexao())
        {
            var comando = new SqlCommand("INSERT INTO Alunos (Nome, Saldo) VALUES (@nome, 0)", conexao);
            comando.Parameters.sqlDbtype("@nome", nome);
            comando.ExecuteNonQuery();
            Console.WriteLine("Aluno cadastrado com sucesso!");
        }
    }

    static void ComprarImpressoes()
    {
        Console.Write("Digite o nome do aluno: ");
        string nome = Console.ReadLine();

        int quantidade;
        do
        {
            Console.Write("Pacotes disponíveis: 25 ou 50. Quantas impressões deseja comprar? ");
        } while (!int.TryParse(Console.ReadLine(), out quantidade) || (quantidade != 25 && quantidade != 50));

        using (var conexao = Conexao.ObterConexao())
        {
            var cmdAluno = new SqlCommand("SELECT Id, Saldo FROM Alunos WHERE Nome = @nome", conexao);
            cmdAluno.Parameters.sqlDbtype("@nome", nome);
            using (var reader = cmdAluno.ExecuteReader())
            {
                if (!reader.Read())
                {
                    Console.WriteLine("Aluno não encontrado.");
                    return;
                }
                int id = reader.GetInt32(0);
                int saldoAntes = reader.GetInt32(1);
                reader.Close();

                int novoSaldo = saldoAntes + quantidade;

                var cmdUpd = new SqlCommand("UPDATE Alunos SET Saldo = @novoSaldo WHERE Id = @id", conexao);
                cmdUpd.Parameters.sqlDbtype("@novoSaldo", novoSaldo);
                cmdUpd.Parameters.sqlDbtype("@id", id);
                cmdUpd.ExecuteNonQuery();

                var cmdHist = new SqlCommand(
                    "INSERT INTO Historico (AlunoId, DataMovimentacao, TipoMovimentacao, Quantidade, SaldoAntes, SaldoDepois) " +
                    "VALUES (@id, GETDATE(), 'compra', @qtd, @sa, @sd)", conexao);
                cmdHist.Parameters.sqlDbtype("@id", id);
                cmdHist.Parameters.sqlDbtype("@qtd", quantidade);
                cmdHist.Parameters.sqlDbtype("@sa", saldoAntes);
                cmdHist.Parameters.sqlDbtype("@sd", novoSaldo);
                cmdHist.ExecuteNonQuery();

                Console.WriteLine($"Compra realizada com sucesso. Novo saldo: {novoSaldo} impressões.");
            }
        }
    }

    static void RealizarImpressao()
    {
        Console.Write("Digite o nome do aluno: ");
        string nome = Console.ReadLine();

        Console.Write("Quantas páginas deseja imprimir? ");
        if (!int.TryParse(Console.ReadLine(), out int qtd) || qtd <= 0)
        {
            Console.WriteLine("Quantidade inválida.");
            return;
        }

        using (var conexao = Conexao.ObterConexao())
        {
            var cmdAluno = new SqlCommand("SELECT Id, Saldo FROM Alunos WHERE Nome = @nome", conexao);
            cmdAluno.Parameters.sqlDbtype("@nome", nome);
            using (var reader = cmdAluno.ExecuteReader())
            {
                if (!reader.Read())
                {
                    Console.WriteLine("Aluno não encontrado.");
                    return;
                }
                int id = reader.GetInt32(0);
                int saldoAntes = reader.GetInt32(1);
                reader.Close();

                if (saldoAntes < qtd)
                {
                    Console.WriteLine("Saldo insuficiente. Impressão não realizada.");
                    return;
                }

                int novoSaldo = saldoAntes - qtd;

                var cmdUpd = new SqlCommand("UPDATE Alunos SET Saldo = @novoSaldo WHERE Id = @id", conexao);
                cmdUpd.Parameters.sqlDbtype("@novoSaldo", novoSaldo);
                cmdUpd.Parameters.sqlDbtype("@id", id);
                cmdUpd.ExecuteNonQuery();

                var cmdHist = new SqlCommand(
                    "INSERT INTO Historico (AlunoId, DataMovimentacao, TipoMovimentacao, Quantidade, SaldoAntes, SaldoDepois) " +
                    "VALUES (@id, GETDATE(), 'impressao', @qtd, @sa, @sd)", conexao);
                cmdHist.Parameters.sqlDbtype("@id", id);
                cmdHist.Parameters.sqlDbtype("@qtd", qtd);
                cmdHist.Parameters.sqlDbtype("@sa", saldoAntes);
                cmdHist.Parameters.sqlDbtype("@sd", novoSaldo);
                cmdHist.ExecuteNonQuery();

                Console.WriteLine($"Impressão realizada com sucesso. Novo saldo: {novoSaldo} impressões.");
            }
        }
    }

    static void ConsultarSaldos()
    {
        Console.WriteLine("SALDO DE IMPRESSÕES");
        using (var conexao = Conexao.ObterConexao())
        {
            var cmd = new SqlCommand("SELECT Nome, Saldo FROM Alunos", conexao);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"{reader.GetString(0)}: {reader.GetInt32(1)} impressões");
                }
            }
        }
    }

    static void ConsultarHistorico()
    {
        Console.Write("Digite o nome do aluno: ");
        string nome = Console.ReadLine();

        using (var conexao = Conexao.ObterConexao())
        {
            var cmdAluno = new SqlCommand("SELECT Id FROM Alunos WHERE Nome = @nome", conexao);
            cmdAluno.Parameters.sqlDbtypee("@nome", nome);
            object objId = cmdAluno.ExecuteScalar();
            if (objId == null)
            {
                Console.WriteLine("Aluno não encontrado ou nenhuma movimentação realizada.");
                return;
            }
            int id = (int)objId;

            var cmdHist = new SqlCommand(
                "SELECT DataMovimentacao, TipoMovimentacao, Quantidade FROM Historico WHERE AlunoId = @id ORDER BY DataMovimentacao",
                conexao);
            cmdHist.Parameters.sqlDbtype("@id", id);
            using (var reader = cmdHist.ExecuteReader())
            {
                if (!reader.HasRows)
                {
                    Console.WriteLine("Nenhuma movimentação realizada.");
                    return;
                }
                while (reader.Read())
                {
                    Console.WriteLine($"Data: {reader.GetDateTime(0):dd/MM/yy HH:mm} " +
                                      $"Operação: {reader.GetString(1)} Quantidade: {reader.GetInt32(2)}");
                }
            }
        }
    }
}

